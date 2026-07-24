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

using System.Linq;
using Avalonia.Input;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.DragAndDrop;

/// <summary>
///   An edge drop input mode to manage the edge preview and dropping onto the canvas.
///   Should be added to a GraphEditorInputMode using GraphEditorInputMode.Add.
/// </summary>
public sealed class EdgeDropInputMode : ItemDropInputMode<IEdge>
{
  public static readonly DataFormat EdgeDataFormat = DataFormat.CreateStringApplicationFormat("IEdge");

  private readonly PointD previewNodeOffset = new PointD(20, 10);
  private readonly PointD previewBendOffset = new PointD(0, 10);

  public EdgeDropInputMode() : base(EdgeDataFormat) { }

  public override void Install(IInputModeContext context, ConcurrencyController controller) {
    base.Install(context, controller);

    IEdgeStyle? originalEdgeDefaultStyle = null;

    ItemCreator = (ctx, graph, draggedItem, dropTarget, dropLocation) => {
      if (draggedItem == null) {
        return null;
      }
      var style = draggedItem.Style;

      if (dropTarget is IEdge edge) {
        // Apply the dropped edge style to the edge at the drop location
        graph.SetStyle(edge, style);
      } else {
        // Find or create a node at the drop location
        var node = dropTarget as INode ?? graph.CreateNode(dropLocation);
        var candidateLocation = graph.NodeDefaults.Ports.GetLocationParameterInstance(node);
        var candidate = new PortCandidate(node, candidateLocation);

        var graphEditorInputMode = (GraphEditorInputMode) ctx.CanvasControl.InputMode!;
        var createEdgeInputMode = graphEditorInputMode.CreateEdgeInputMode;

        // Store and temporarily override the edge default style
        originalEdgeDefaultStyle = createEdgeInputMode.EdgeDefaults.Style;
        createEdgeInputMode.EdgeDefaults.Style = style;
        createEdgeInputMode.PreviewGraph.SetStyle(createEdgeInputMode.PreviewEdge, style);

        _ = createEdgeInputMode.StartEdgeCreation(candidate);
      }
      ctx.CanvasControl.Focus();
      return null;
    };

    var parentEditorMode = (GraphEditorInputMode) context.InputMode!;
    var parentCreateEdgeMode = parentEditorMode.CreateEdgeInputMode;

    parentCreateEdgeMode.GestureFinished += (_, _) => {
      if (originalEdgeDefaultStyle != null) {
        parentCreateEdgeMode.EdgeDefaults.Style = originalEdgeDefaultStyle;
        originalEdgeDefaultStyle = null;
      }
    };
    parentCreateEdgeMode.GestureCanceled += (_, _) => {
      if (originalEdgeDefaultStyle != null) {
        parentCreateEdgeMode.EdgeDefaults.Style = originalEdgeDefaultStyle;
        originalEdgeDefaultStyle = null;
      }
    };
  }

  protected override IModelItem? GetDropTarget(PointD dragLocation) {
    if (ParentInputModeContext?.InputMode is GraphEditorInputMode parentInputMode) {
      var hitItems = parentInputMode.FindItems(dragLocation, [GraphItemTypes.Node, GraphItemTypes.Edge]);
      return hitItems.FirstOrDefault();
    }
    return null;
  }

  protected override void InitializePreview() {
    if (DropData is not IModelItem) {
      // When the data is not an IModelItem (e.g. native drag), skip the preview graph
      return;
    }
    base.InitializePreview();
  }

  protected override void PopulatePreviewGraph(IGraph previewGraph) {
    previewGraph.NodeDefaults.Style = VoidNodeStyle.Instance;
    var sourceNode = previewGraph.CreateNode(new RectD(10, 10, 0, 0));
    var targetNode = previewGraph.CreateNode(new RectD(50, 30, 0, 0));
    var previewEdge = previewGraph.CreateEdge(sourceNode, targetNode, DraggedItem?.Style);
    previewGraph.AddBend(previewEdge, new PointD(30, 10));
    previewGraph.AddBend(previewEdge, new PointD(30, 30));
  }

  protected override void UpdatePreview(IGraph previewGraph, PointD dragLocation) {
    var edge = previewGraph.Edges.FirstOrDefault();
    if (edge != null) {
      previewGraph.SetNodeCenter(edge.GetSourceNode()!, dragLocation - previewNodeOffset);
      previewGraph.SetNodeCenter(edge.GetTargetNode()!, dragLocation + previewNodeOffset);
      previewGraph.SetBendLocation(edge.Bends.ElementAt(0), dragLocation - previewBendOffset);
      previewGraph.SetBendLocation(edge.Bends.ElementAt(1), dragLocation + previewBendOffset);
      ParentInputModeContext?.CanvasControl.Invalidate();
    }
  }
}
