/****************************************************************************
 ** 
 ** This demo file is part of yFiles for Avalonia 1.0.
 ** Copyright (c) 2000-2026 by yWorks GmbH, Vor dem Kreuzberg 28,
 ** 72070 Tuebingen, Germany. All rights reserved.
 ** 
 ** yFiles demo files exhibit yFiles for Avalonia functionalities. Any redistribution
 ** of demo files in source code or binary form, with or without
 ** modification, is not permitted.
 ** 
 ** Owners of a valid software license for a yFiles for Avalonia version that this
 ** demo is shipped with are allowed to use the demo source code as basis
 ** for their own yFiles for Avalonia powered applications. Use of such programs is
 ** governed by the rights and conditions as set out in the yFiles for Avalonia
 ** license agreement.
 ** 
 ** THIS SOFTWARE IS PROVIDED ''AS IS'' AND ANY EXPRESS OR IMPLIED
 ** WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF
 ** MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN
 ** NO EVENT SHALL yWorks BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
 ** SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED
 ** TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR
 ** PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF
 ** LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING
 ** NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
 ** SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
 ** 
 ***************************************************************************/

using System.Collections.Generic;
using System.Linq;
using Avalonia.Input;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.GraphDragAndDrop;

/// <summary>
///   An ItemDropInputMode specialized to drag and drop entire IGraph instances.
///   It visualizes a preview of the dragged graph during the drag, and creates the
///   dragged graph in the target graph on drop.
/// </summary>
public sealed class GraphDropInputMode : ItemDropInputMode<IGraph>
{
  public static readonly DataFormat GraphDataFormat = DataFormat.CreateStringApplicationFormat("graph");

  /// <summary>
  ///   Whether dragged graphs can be dropped on collapsed folder nodes.
  /// </summary>
  public bool AllowFolderNodeAsParent { get; set; }

  private PointD center;

  public GraphDropInputMode() : base(GraphDataFormat) {
    AllowFolderNodeAsParent = false;
    center = PointD.Origin;
    ItemCreator = CreateGraph;
  }

  private IGraph? CreateGraph(
      IInputModeContext context,
      IGraph graph,
      IGraph? draggedGraph,
      IModelItem? dropTarget,
      PointD dropLocation) {
    if (draggedGraph == null) {
      return null;
    }

    // Move the dragged graph to the drop location
    var delta = dropLocation - GetCenter(draggedGraph);
    MoveGraph(draggedGraph, delta);

    // Determine the target graph and parent node
    IGraph targetGraph = graph;
    INode? parent = null;
    if (dropTarget is INode targetNode) {
      if (graph.IsGroupNode(targetNode)) {
        parent = targetNode;
      } else if (graph.GetFoldingView() is { } foldingView) {
        targetGraph = foldingView.Manager.MasterGraph;
        parent = foldingView.GetMasterItem(targetNode);
      }
    }

    // Copy the dragged graph into the target graph
    var droppedNodes = new HashSet<INode>();
    var copier = new GraphCopier();
    copier.Copy(draggedGraph, targetGraph, targetRootNode : parent, itemCopiedCallback : (original, copy) => {
      if (copy is INode node) {
        droppedNodes.Add(node);
      }
    });

    if (parent != null) {
      targetGraph.GetGroupingSupport().EnlargeGroupNode(context, parent, true);
    }

    context.CanvasControl?.Focus();
    return new FilteredGraphWrapper(targetGraph, node => droppedNodes.Contains(node));
  }

  protected override void PopulatePreviewGraph(IGraph previewGraph) {
    var draggedGraph = DraggedItem;
    if (draggedGraph == null) {
      return;
    }
    new GraphCopier().Copy(draggedGraph, previewGraph);
    center = GetCenter(previewGraph);
  }

  protected override void UpdatePreview(IGraph previewGraph, PointD dragLocation) {
    var delta = dragLocation - center;
    MoveGraph(previewGraph, delta);
    center = dragLocation;
    ParentInputModeContext?.CanvasControl?.Invalidate();
  }

  protected override IModelItem? GetDropTarget(PointD dragLocation) {
    if (DraggedItem == null) {
      return null;
    }

    var context = ParentInputModeContext;
    var graph = context?.GetGraph();
    if (graph == null) {
      return null;
    }

    var hitTester = context!.Lookup<IHitTester>();
    return hitTester?.EnumerateHits(CreateInputModeContext(), dragLocation, GraphItemTypes.Node)
        .FirstOrDefault(item => item is INode node && IsValidDropTargetParentNode(graph, node));
  }

  private bool IsValidDropTargetParentNode(IGraph graph, INode node) {
    return graph.Contains(node) && (graph.IsGroupNode(node) || (AllowFolderNodeAsParent && IsFolderNode(graph, node)));
  }

  private static bool IsFolderNode(IGraph graph, INode node) {
    if (graph.GetFoldingView() == null) {
      return false;
    }
    var isGroupInView = graph.IsGroupNode(node);
    var masterNode = graph.GetFoldingView()!.GetMasterItem(node);
    var isGroupInMaster = masterNode != null && graph.GetFoldingView()!.Manager.MasterGraph.IsGroupNode(masterNode);
    return !isGroupInView && isGroupInMaster;
  }

  protected override void CollectSnapResults(object source, CollectSnapResultsEventArgs args) {
    if (PreviewGraph != null && DraggedItem != null) {
      foreach (var node in PreviewGraph.Nodes) {
        var suggestedLayout = this.GetNodeLayoutAt(node, args.NewLocation);
        var provider = node.Lookup<INodeSnapResultProvider>() ?? NodeSnapResultProvider.Instance;
        provider.CollectSnapResults((GraphSnapContext) source, args, suggestedLayout, node);
      }
    }
  }

  private RectD GetNodeLayoutAt(INode node, PointD location) {
    var delta = location - this.center;
    return node.Layout.ToRectD().GetTranslated(delta);
  }

  private static PointD GetCenter(IGraph graph) {
    var bounds = RectD.Empty;
    foreach (var node in graph.Nodes) {
      bounds = RectD.Add(bounds, node.Layout.ToRectD());
    }
    return bounds.GetCenter();
  }

  private static void MoveGraph(IGraph graph, PointD delta) {
    foreach (var node in graph.Nodes) {
      graph.SetNodeLayout(node, node.Layout.ToRectD().GetTranslated(delta));
    }
    foreach (var edge in graph.Edges) {
      foreach (var bend in edge.Bends) {
        graph.SetBendLocation(bend, bend.Location.ToPointD() + delta);
      }
    }
  }
}
