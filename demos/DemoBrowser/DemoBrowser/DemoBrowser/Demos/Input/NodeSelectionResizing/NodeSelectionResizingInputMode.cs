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
using System.Linq;
using Avalonia;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.NodeSelectionResizing;

/// <summary>
///   An IInputMode that shows a single set of reshape handles around all selected nodes
///   when multiple nodes are selected. Supports "resize" (scale sizes) and "scale" (scale locations) modes.
/// </summary>
public sealed class NodeSelectionResizingInputMode : InputModeBase
{
  private string mode;
  private HandleInputMode? handleInputMode;
  private EncompassingRectangle? rectangle;
  private IRenderTreeElement? rectRenderTreeElement;
  private bool ignoreSingleSelectionEvents;
  private readonly OrthogonalEdgeEditingHelper orthogonalHelper = new();

  public InsetsD Margins { get; set; }

  public string Mode {
    get => mode;
    set {
      mode = value;
      if (handleInputMode != null) {
        UpdateHandles();
      }
    }
  }

  public NodeSelectionResizingInputMode(string mode = "scale", InsetsD margins = default) {
    this.mode = mode;
    Margins = margins == default ? InsetsD.Empty : margins;
  }

  public override void Install(IInputModeContext context, ConcurrencyController controller) {
    base.Install(context, controller);

    var geim = context.InputMode as GraphEditorInputMode ??
        throw new InvalidOperationException(
            "NodeSelectionResizingInputMode must be installed as child of GraphEditorInputMode");

    handleInputMode = new HandleInputMode { Priority = 1, Enabled = false };

    // Register snap results for reshaped nodes
    handleInputMode.DragStarted += RegisterReshapedNodes;

    // Orthogonal edge editing integration
    handleInputMode.DragStarting += orthogonalHelper.Starting;
    handleInputMode.DragStarted += orthogonalHelper.Started;
    handleInputMode.DragFinished += orthogonalHelper.Finished;
    handleInputMode.DragCanceled += orthogonalHelper.Canceled;

    handleInputMode.Install(context, controller);

    geim.MultiSelectionStarted += MultiSelectionStarted;
    geim.MultiSelectionFinished += MultiSelectionFinished;
    ((GraphControl) context.CanvasControl).Selection.ItemAdded += ItemSelectionChanged;
    ((GraphControl) context.CanvasControl).Selection.ItemRemoved += ItemSelectionChanged;
    context.GetGraph()!.NodeLayoutChanged += NodeLayoutChanged;
  }

  public override void Uninstall(IInputModeContext context) {
    context.GetGraph()!.NodeLayoutChanged -= NodeLayoutChanged;

    var geim = context.InputMode as GraphEditorInputMode;
    if (geim != null) {
      geim.MultiSelectionStarted -= MultiSelectionStarted;
      geim.MultiSelectionFinished -= MultiSelectionFinished;
    }
    ((GraphControl) context.CanvasControl).Selection.ItemAdded -= ItemSelectionChanged;
    ((GraphControl) context.CanvasControl).Selection.ItemRemoved -= ItemSelectionChanged;

    handleInputMode!.DragStarted -= RegisterReshapedNodes;
    handleInputMode.DragStarting -= orthogonalHelper.Starting;
    handleInputMode.DragStarted -= orthogonalHelper.Started;
    handleInputMode.DragFinished -= orthogonalHelper.Finished;
    handleInputMode.DragCanceled -= orthogonalHelper.Canceled;

    RemoveRectangleVisualization();

    handleInputMode.Uninstall(context);
    handleInputMode = null;
    rectangle = null;

    base.Uninstall(context);
  }

  public override bool TryStop() {
    RemoveRectangleVisualization();
    return handleInputMode!.TryStop();
  }

  public override void Cancel() {
    RemoveRectangleVisualization();
    handleInputMode!.Cancel();
  }

  private void RegisterReshapedNodes(object? sender, InputModeEventArgs e) {
    var snapContext = e.Context.Lookup<GraphSnapContext>();
    if (snapContext != null && snapContext.Enabled) {
      foreach (var node in rectangle!.Nodes) {
        snapContext.AddItemToBeReshaped(node);
      }
    }
  }

  private void NodeLayoutChanged(object? sender, INode node, RectD oldLayout) {
    if (rectangle != null && !handleInputMode!.IsDragging) {
      rectangle.Invalidate();
    }
  }

  private void MultiSelectionStarted(object? sender, SelectionEventArgs<IModelItem> e) {
    ignoreSingleSelectionEvents = true;
  }

  private void MultiSelectionFinished(object? sender, SelectionEventArgs<IModelItem> e) {
    ignoreSingleSelectionEvents = false;
    UpdateHandles();
  }

  private void ItemSelectionChanged(object? sender, ItemEventArgs<IModelItem> e) {
    if (!ignoreSingleSelectionEvents) {
      UpdateHandles();
    }
  }

  private void UpdateHandles() {
    if (ignoreSingleSelectionEvents) {
      return;
    }
    ClearHandles();

    var geim = ParentInputModeContext!.InputMode as GraphEditorInputMode;
    var graphControl = ParentInputModeContext.CanvasControl as GraphControl;
    var selectedCount = graphControl?.Selection.Nodes.Count ?? 0;

    // Use default per-node handles when only 0 or 1 nodes selected
    if (geim != null) geim.HandleInputMode.Enabled = selectedCount <= 1;

    if (selectedCount >= 2) {
      ShowHandles();
    }
  }

  private void ClearHandles() {
    if (!handleInputMode!.TryStop()) {
      handleInputMode.Cancel();
    }
    handleInputMode.Enabled = false;
    RemoveRectangleVisualization();
  }

  private void ShowHandles() {
    var graphControl = ParentInputModeContext!.CanvasControl as GraphControl;
    if (graphControl == null) return;

    var reshapeNodes = CollectReshapeNodes(graphControl.Graph, graphControl.Selection);
    rectangle = new EncompassingRectangle(reshapeNodes, Margins);

    var renderTree = graphControl.RenderTree;
    rectRenderTreeElement = renderTree.CreateElement(renderTree.InputModeGroup, rectangle, new RectangleRenderer(Margins));
    rectRenderTreeElement.ToBack();

    Func<ReshapeHandlerBase> factory = mode == "scale"
        ? () => new ScalingReshapeHandler(rectangle)
        : () => new ResizingReshapeHandler(rectangle);

    handleInputMode!.Handles = new ObservableCollection<IHandle> {
        CreateHandle(HandlePositions.Top, factory),
        CreateHandle(HandlePositions.TopLeft, factory),
        CreateHandle(HandlePositions.Left, factory),
        CreateHandle(HandlePositions.BottomLeft, factory),
        CreateHandle(HandlePositions.Bottom, factory),
        CreateHandle(HandlePositions.BottomRight, factory),
        CreateHandle(HandlePositions.Right, factory),
        CreateHandle(HandlePositions.TopRight, factory)
    };
    handleInputMode.Enabled = true;
  }

  private List<INode> CollectReshapeNodes(IGraph graph, IGraphSelection selection) {
    var nodes = new HashSet<INode>();
    foreach (var node in selection.Nodes) {
      if (nodes.Add(node) && graph.IsGroupNode(node)) {
        foreach (var descendant in graph.GetGroupingSupport().GetDescendants(node)) {
          nodes.Add(descendant);
        }
      }
    }
    return nodes.ToList();
  }

  private IHandle CreateHandle(HandlePositions position, Func<ReshapeHandlerBase> factory) {
    var reshapeHandler = factory();
    var handle = new NodeSelectionReshapeHandle(ParentInputModeContext!, position, reshapeHandler, Margins);
    reshapeHandler.Handle = handle;
    return handle;
  }

  private void RemoveRectangleVisualization() {
    if (rectRenderTreeElement != null) {
      ParentInputModeContext?.CanvasControl?.RenderTree.Remove(rectRenderTreeElement);
      rectRenderTreeElement = null;
    }
    rectangle = null;
  }

  private sealed class RectangleRenderer : ObjectRendererBase<EncompassingRectangle, VisualGroup>
  {
    private readonly InsetsD margins;

    internal RectangleRenderer(InsetsD margins) {
      this.margins = margins;
    }

    protected override VisualGroup CreateVisual(IRenderContext context, EncompassingRectangle renderTag) {
      var visual = new Rectangle { Stroke = Brushes.Black, StrokeThickness = 1 };
      visual.SetCanvasArrangeRect(ToIntermediateRect(context, renderTag));
      var container = new VisualGroup { Transform = context.IntermediateTransform };
      container.Add(visual);
      return container;
    }

    protected override VisualGroup UpdateVisual(IRenderContext context, VisualGroup oldVisual, EncompassingRectangle renderTag) {
      if (oldVisual.Children.Count == 1 && oldVisual.Children[0] is Rectangle visual) {
        visual.SetCanvasArrangeRect(ToIntermediateRect(context, renderTag));
        oldVisual.Transform = context.IntermediateTransform;
        return oldVisual;
      }
      return CreateVisual(context, renderTag);
    }

    private Rect ToIntermediateRect(IRenderContext context, EncompassingRectangle worldRectangle) {
      var intermediateMin = context.WorldToIntermediateCoordinates(worldRectangle.GetTopLeft());
      var intermediateMax = context.WorldToIntermediateCoordinates(worldRectangle.GetBottomRight());

      var newMinX = intermediateMin.X - margins.Left;
      var newMinY = intermediateMin.Y - margins.Top;
      var newMaxX = intermediateMax.X + margins.Right;
      var newMaxY = intermediateMax.Y + margins.Bottom;
      return new Rect(newMinX, newMinY, newMaxX - newMinX, newMaxY - newMinY);
    }
  }
}

/// <summary>
///   Helper that forwards HandleInputMode drag lifecycle events to OrthogonalEdgeEditingContext.
/// </summary>
internal sealed class OrthogonalEdgeEditingHelper
{
  private OrthogonalEdgeEditingContext? editingContext;

  public void Starting(object? sender, InputModeEventArgs e) {
    var ctx = e.Context.Lookup<OrthogonalEdgeEditingContext>();
    if (ctx != null && !ctx.IsInitializing && !ctx.IsInitialized) {
      editingContext = ctx;
      editingContext.InitializeDrag(e.Context);
    } else {
      editingContext = null;
    }
  }

  public void Started(object? sender, InputModeEventArgs e) {
    editingContext?.DragInitialized();
  }

  public void Finished(object? sender, InputModeEventArgs e) {
    if (editingContext != null) {
      editingContext.DragFinished();
      editingContext = null;
    }
  }

  public void Canceled(object? sender, InputModeEventArgs e) {
    if (editingContext != null) {
      editingContext.CancelDrag();
      editingContext = null;
    }
  }
}
