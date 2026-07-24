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

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using yWorks.Controls;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Layout;
using yWorks.Layout.Partial;
using yWorks.Layout.Router;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.InteractiveGraphRestructuring;

/// <summary>
///   Performs the layout and animation while relocating a subtree.
/// </summary>
public sealed class RelocateSubtreeLayoutHelper
{
  private readonly GraphControl graphControl;
  private readonly Subtree subtree;
  private readonly DictionaryMapper<INode, object> components = new();

  private LayoutExecutor executor = null!;
  private GivenCoordinatesLayoutData<INode, IEdge, ILabel, ILabel> resetToOriginalGraphStageData = null!;
  private GivenCoordinatesLayoutData<INode, IEdge, ILabel, ILabel> resetToWorkingGraphStageData = null!;
  private IRenderTreeElement? renderTreeElementEdge;

  private bool layoutIsRunning;
  private bool layoutPending;
  private bool stopped;
  private bool canceled;
  private bool initializing;

  public RelocateSubtreeLayoutHelper(GraphControl graphControl, Subtree subtree) {
    this.graphControl = graphControl;
    this.subtree = subtree;
  }

  public void InitializeLayout() {
    initializing = true;
    RunLayout();
  }

  public void RunLayout() {
    if (layoutIsRunning) {
      layoutPending = true;
      return;
    }
    _ = RunLayoutCore();
  }

  private async Task RunLayoutCore() {
    do {
      layoutIsRunning = true;
      layoutPending = false;
      OnLayoutStarting();
      await executor.Start();
      OnLayoutFinished();
      layoutIsRunning = false;
    } while (layoutPending);
  }

  public void CancelLayout() {
    executor?.Stop();
    canceled = true;
    RunLayout();
  }

  public void StopLayout() {
    executor?.Stop();
    stopped = true;
    RunLayout();
  }

  private void OnLayoutStarting() {
    if (initializing) {
      resetToOriginalGraphStageData = CreateGivenCoordinatesLayoutData(_ => true, _ => true);
      executor = CreateInitializingLayoutExecutor();

      if (subtree.Parent != null) {
        renderTreeElementEdge = subtree.ParentToRootEdge != null
            ? graphControl.GraphModelManager.GetRenderTreeElement(subtree.ParentToRootEdge)
            : null;
        if (renderTreeElementEdge != null) {
          renderTreeElementEdge.Visible = false;
        }

        subtree.NewParent = subtree.Parent;
        UpdateComponents();
        graphControl.Highlights.Add(subtree.NewParent);
      }
    } else if (stopped) {
      ApplyNewParent();
      executor = CreateFinishedLayoutExecutor();

      if (subtree.NewParent != null) {
        graphControl.Highlights.Remove(subtree.NewParent);
      }
      if (subtree.Parent == subtree.NewParent && renderTreeElementEdge != null) {
        renderTreeElementEdge.Visible = true;
      }
    } else if (canceled) {
      if (renderTreeElementEdge != null) renderTreeElementEdge.Visible = true;
      if (subtree.NewParent != null) {
        graphControl.Highlights.Remove(subtree.NewParent);
      }
      executor = CreateCanceledLayoutExecutor();
    }
  }

  private void OnLayoutFinished() {
    if (initializing) {
      resetToWorkingGraphStageData = CreateGivenCoordinatesLayoutData(
          n => !subtree.Nodes.Contains(n), e => !subtree.Edges.Contains(e));
      executor = CreateDraggingLayoutExecutor();
      initializing = false;
    } else if (!stopped && !canceled) {
      UpdateNewParent();
    }
  }

  private void UpdateNewParent() {
    var candidate = GetParentCandidate();
    if (candidate != subtree.NewParent) {
      if (subtree.NewParent != null) graphControl.Highlights.Remove(subtree.NewParent);
      if (candidate != null) graphControl.Highlights.Add(candidate);
      subtree.NewParent = candidate;
      UpdateComponents();
    }
  }

  private void UpdateComponents() {
    var graph = graphControl.Graph;
    components.Clear();
    if (subtree.NewParent != null) {
      foreach (var edge in graph.OutEdgesAt(subtree.NewParent)) {
        var siblingSubtree = new Subtree(graph, edge.GetTargetNode());
        foreach (var node in siblingSubtree.Nodes) {
          components[node] = siblingSubtree;
        }
      }
    }
  }

  private INode? GetParentCandidate() {
    var graph = graphControl.Graph;
    var rootY = subtree.Root.Layout.Y;
    double maxY = double.NegativeInfinity;
    var nodesOnTop = new List<INode>();

    foreach (var node in graph.Nodes) {
      var nodeMaxY = node.Layout.Y + node.Layout.Height;
      if (!subtree.Nodes.Contains(node) && nodeMaxY < rootY) {
        maxY = Math.Max(maxY, nodeMaxY);
        nodesOnTop.Add(node);
      }
    }

    INode? result = null;
    double minDist = double.PositiveInfinity;
    var rootCenter = subtree.Root.Layout.GetCenter();

    foreach (var node in nodesOnTop) {
      if (node.Layout.Y + node.Layout.Height > maxY - 30) {
        var nodeCenter = node.Layout.GetCenter();
        var dx = rootCenter.X - nodeCenter.X;
        var dy = rootCenter.Y - nodeCenter.Y;
        var dist = Math.Sqrt(dx * dx + dy * dy);
        if (dist < minDist) {
          minDist = dist;
          result = node;
        }
      }
    }
    return result;
  }

  private void ApplyNewParent() {
    var graph = graphControl.Graph;
    if (subtree.Parent != subtree.NewParent) {
      if (subtree.Parent != null && subtree.ParentToRootEdge != null) {
        graph.Remove(subtree.ParentToRootEdge);
      }
      if (subtree.NewParent != null) {
        graph.CreateEdge(subtree.NewParent, subtree.Root);
      }
      subtree.SetParent(subtree.NewParent);
    }
  }

  private GivenCoordinatesLayoutData<INode, IEdge, ILabel, ILabel> CreateGivenCoordinatesLayoutData(
      Func<INode, bool> nodePredicate,
      Func<IEdge, bool> edgePredicate) {
    var layoutData = new GivenCoordinatesLayoutData<INode, IEdge, ILabel, ILabel>();
    var graph = graphControl.Graph;

    foreach (var node in graph.Nodes) {
      if (nodePredicate(node)) {
        layoutData.NodeLocations.Mapper[node] = new PointD(node.Layout.X, node.Layout.Y);
        layoutData.NodeSizes.Mapper[node] = new SizeD(node.Layout.Width, node.Layout.Height);
      }
    }

    foreach (var edge in graph.Edges) {
      if (edgePredicate(edge)) {
        var points = new List<IPoint>();
        points.Add(edge.SourcePort.GetLocation());
        foreach (var bend in edge.Bends) {
          points.Add(bend.Location.ToPointD());
        }
        points.Add(edge.TargetPort.GetLocation());
        layoutData.EdgePaths.Mapper[edge] = points;
      }
    }

    return layoutData;
  }

  private LayoutExecutor CreateInitializingLayoutExecutor() {
    var filteredGraph = new FilteredGraphWrapper(graphControl.Graph, n => !subtree.Nodes.Contains(n), _ => true);

    return new LayoutExecutor(graphControl, filteredGraph,
        new FillAreaLayout {
            Area = subtree.Bounds, LayoutOrientation = PartialLayoutOrientation.TopToBottom, Spacing = 50
        }) {
        LayoutData = new FillAreaLayoutData<INode, IEdge, ILabel, ILabel> { ComponentIds = { Mapper = components } },
        AnimateViewport = false,
        AnimationDuration = TimeSpan.FromMilliseconds(150)
    };
  }

  private LayoutExecutor CreateDraggingLayoutExecutor() {
    return new DraggingLayoutExecutor(graphControl, CreateClearAreaLayout(dragging : true), subtree.Nodes) {
        LayoutData = CreateClearAreaLayoutData(), AnimationDuration = TimeSpan.FromMilliseconds(150)
    };
  }

  private LayoutExecutor CreateFinishedLayoutExecutor() {
    return new LayoutExecutor(graphControl, CreateClearAreaLayout(dragging : false)) {
        LayoutData = CreateClearAreaLayoutData(),
        AnimateViewport = false,
        AnimationDuration = TimeSpan.FromMilliseconds(150)
    };
  }

  private LayoutExecutor CreateCanceledLayoutExecutor() {
    return new LayoutExecutor(graphControl, new GivenCoordinatesLayout()) {
        LayoutData = resetToOriginalGraphStageData, AnimationDuration = TimeSpan.FromMilliseconds(150)
    };
  }

  private static ILayoutAlgorithm CreateClearAreaLayout(bool dragging) {
    var clearArea = new ClearAreaLayout {
        ClearAreaStrategy = ClearAreaStrategy.PreserveShapes, LayoutOrientation = PartialLayoutOrientation.TopToBottom
    };
    if (dragging) {
      clearArea.EdgeRouter = new StraightLineEdgeRouter();
    }
    return new GivenCoordinatesLayout(clearArea);
  }

  private CompositeLayoutData<INode, IEdge, ILabel, ILabel> CreateClearAreaLayoutData() {
    var clearAreaData = new ClearAreaLayoutData<INode, IEdge, ILabel, ILabel> {
        AreaNodes = { Predicate = node => subtree.Nodes.Contains(node) }, ComponentIds = { Mapper = components }
    };
    clearAreaData.Ports.SourcePortCandidates.MapperFunction = _ =>
        new EdgePortCandidates().AddFixedCandidate(PortSides.Bottom, PointD.Origin);
    clearAreaData.Ports.TargetPortCandidates.MapperFunction = _ =>
        new EdgePortCandidates().AddFixedCandidate(PortSides.Top, PointD.Origin);

    return new CompositeLayoutData<INode, IEdge, ILabel, ILabel>(resetToWorkingGraphStageData, clearAreaData);
  }
}

/// <summary>
///   A LayoutExecutor that animates only the non-subtree elements.
/// </summary>
internal class DraggingLayoutExecutor : LayoutExecutor
{
  private readonly FilteredGraphWrapper filteredGraph;

  public DraggingLayoutExecutor(GraphControl graphControl, ILayoutAlgorithm layout, HashSet<INode> subtreeNodes) : base(
      graphControl, layout) {
    AnimateViewport = false;
    filteredGraph = new FilteredGraphWrapper(graphControl.Graph, n => !subtreeNodes.Contains(n), _ => true);
  }

  protected override IAnimation CreateLayoutAnimation() {
    return filteredGraph.CreateLayoutAnimation(Adapter!, AnimationDuration);
  }
}
