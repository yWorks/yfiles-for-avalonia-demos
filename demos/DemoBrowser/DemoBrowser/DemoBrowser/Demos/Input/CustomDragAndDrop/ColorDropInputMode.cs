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

using Avalonia;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomDragAndDrop;

/// <summary>
///   A <see cref="DropInputMode"/> that handles dropping colors (represented as
///   Avalonia <see cref="Color"/> values) onto nodes and edges to recolor them.
/// </summary>
public sealed class ColorDropInputMode : DropInputMode
{
  public static readonly DataFormat ColorDataFormat = DataFormat.CreateStringApplicationFormat("color");

  private INode? dropNode;
  private IEdge? dropEdge;
  private IRenderTreeElement? previewElement;

  public ColorDropInputMode() : base(ColorDataFormat) { }

  /// <summary>
  ///   Gets the color being dragged, extracted from the drop data.
  /// </summary>
  public Color? DraggedColor => DropData is Color c ? c : null;

  /// <summary>
  ///   Gets or sets the node that is currently the drop target (highlighted during drag-over).
  /// </summary>
  private INode? DropNode {
    get => dropNode;
    set {
      if (dropNode == value) return;
      if (dropNode != null) {
        ParentInputModeContext?.Lookup<HighlightIndicatorManager<IModelItem>>()?.Items?.Remove(dropNode);
      }
      dropNode = value;
    }
  }

  /// <summary>
  ///   Gets or sets the edge that is currently the drop target (highlighted during drag-over).
  /// </summary>
  private IEdge? DropEdge {
    get => dropEdge;
    set {
      if (dropEdge == value) return;
      if (dropEdge != null) {
        ParentInputModeContext?.Lookup<HighlightIndicatorManager<IModelItem>>()?.Items?.Remove(dropEdge);
      }
      dropEdge = value;
    }
  }

  protected override void OnDragEntered(InputModeEventArgs eventArgs) {
    base.OnDragEntered(eventArgs);
    // add color preview
    var renderTree = eventArgs.Context.CanvasControl.RenderTree;
    previewElement = renderTree.CreateElement(renderTree.InputModeGroup, DraggedColor, new ColorPreviewRenderer(this));
  }

  protected override void OnDraggedOver(InputModeEventArgs evt) {
    base.OnDraggedOver(CreateInputModeEventArgs());
    UpdateDropTarget(PointerPosition.ToPointD());
    evt.Context.CanvasControl.Invalidate();
  }

  protected override void OnDragLeft(InputModeEventArgs evt) {
    base.OnDragLeft(CreateInputModeEventArgs());
    DropNode = null;
    DropEdge = null;
    RemovePreview();
  }

  protected override void OnDragDropped(InputModeEventArgs evt) {
    base.OnDragDropped(CreateInputModeEventArgs());
    var color = DraggedColor;
    if (color.HasValue) {
      var graph = evt.Context.GetGraph();
      if (DropNode != null) {
        ApplyNodeColor(graph, DropNode, color.Value);
      } else if (DropEdge != null) {
        ApplyEdgeColor(graph, DropEdge, color.Value);
      }
    }
    DropNode = null;
    DropEdge = null;
    RemovePreview();
  }

  protected override void OnCanceled() {
    base.OnCanceled();
    RemovePreview();
  }

  private void RemovePreview() {
    previewElement?.RenderTree.Remove(previewElement);
    ParentInputModeContext?.CanvasControl.Invalidate();
    previewElement = null;
  }

  protected override void AdjustEffect(yWorks.Controls.DragEventArgs evt) {
    base.AdjustEffect(evt);
    bool dropAllowed = evt.Effects != DragDropEffects.None && (DropNode != null || DropEdge != null);
    evt.Effects = dropAllowed ? DragDropEffects.Copy : DragDropEffects.None;

    // Highlight the target item when dropping is allowed
    if (dropAllowed) {
      var highlights = ParentInputModeContext?.Lookup<HighlightIndicatorManager<IModelItem>>()?.Items;
      if (DropNode != null)
        highlights?.Add(DropNode);
      else if (DropEdge != null) highlights?.Add(DropEdge);
    }
  }

  /// <summary>
  ///   Finds the node or edge at the current drag position and updates <see cref="DropNode"/>
  ///   and <see cref="DropEdge"/> accordingly.
  /// </summary>
  private void UpdateDropTarget(PointD dragLocation) {
    var color = DraggedColor;
    if (ParentInputModeContext == null || !color.HasValue) {
      DropNode = null;
      DropEdge = null;
      return;
    }

    var hitTester = ParentInputModeContext.Lookup<IHitTester>();
    if (hitTester == null) {
      DropNode = null;
      DropEdge = null;
      return;
    }

    foreach (var item in hitTester.EnumerateHits(new InputModeContext(ParentInputModeContext, this), dragLocation)) {
      if (item is INode node && Accept(node, color.Value)) {
        DropNode = node;
        DropEdge = null;
        return;
      }
      if (item is IEdge edge && Accept(edge, color.Value)) {
        DropEdge = edge;
        DropNode = null;
        return;
      }
    }

    DropNode = null;
    DropEdge = null;
  }

  /// <summary>
  ///   Returns true if the item's current color differs from the dragged color.
  /// </summary>
  private static bool Accept(INode node, Color color) {
    if (node.Style is ShapeNodeStyle style) {
      switch (style.Brush) {
        case SolidColorBrush solidColorBrush:
          return solidColorBrush.Color != color;
        case ImmutableSolidColorBrush immutableSolidColorBrush:
          return immutableSolidColorBrush.Color != color;
      }
    }
    return false;
  }

  private static bool Accept(IEdge edge, Color color) {
    if (edge.Style is PolylineEdgeStyle style) {
      switch (style.Pen?.Brush) {
        case SolidColorBrush solidColorBrush:
          return solidColorBrush.Color != color;
        case ImmutableSolidColorBrush immutableSolidColorBrush:
          return immutableSolidColorBrush.Color != color;
      }
    }
    return false;
  }

  /// <summary>
  ///   Changes the fill color of a node with undo support.
  /// </summary>
  private static void ApplyNodeColor(IGraph? graph, INode node, Color color) {
    if (node.Style is not ShapeNodeStyle style) return;
    var oldBrush = style.Brush;
    var newBrush = new SolidColorBrush(color);
    graph?.AddUndoUnit("Change Node Color", "Change Node Color", () => style.Brush = oldBrush,
        () => style.Brush = newBrush);
    style.Brush = newBrush;
    graph?.InvalidateDisplays();
  }

  /// <summary>
  ///   Changes the stroke color of an edge with undo support.
  /// </summary>
  private static void ApplyEdgeColor(IGraph? graph, IEdge edge, Color color) {
    if (edge.Style is not PolylineEdgeStyle style) return;
    var oldPen = style.Pen;
    var newPen = new Pen(new SolidColorBrush(color), oldPen?.Thickness ?? 5).ToImmutable();
    graph?.AddUndoUnit("Change Edge Color", "Change Edge Color", () => style.Pen = oldPen, () => style.Pen = newPen);
    style.Pen = newPen;
    graph?.InvalidateDisplays();
  }
}

internal sealed class ColorPreviewRenderer : IObjectRenderer, IVisualCreator
{
  private const double Size = 30;
  private const double HalfSize = 15;

  private readonly DropInputMode dropInputMode;
  private Color? color;

  public ColorPreviewRenderer(DropInputMode dropInputMode) {
    this.dropInputMode = dropInputMode;
  }

  public IVisualCreator GetVisualCreator(object? renderTag) {
    if (renderTag is Color draggedColor) {
      color = draggedColor;
      return this;
    }
    return new VoidVisualCreator();
  }

  public Visual? CreateVisual(IRenderContext context) {
    return Arrange(new Ellipse {
        Fill = new SolidColorBrush(color!.Value), Width = Size, Height = Size, IsHitTestVisible = false
    }, dropInputMode.PointerPosition);
  }

  public Visual? UpdateVisual(IRenderContext context, Visual? oldVisual) {
    if (oldVisual is Ellipse ellipse) {
      return Arrange(ellipse, dropInputMode.PointerPosition);
    }
    return CreateVisual(context);
  }

  public IBoundsProvider GetBoundsProvider(object? renderTag) {
    return BoundsProviders.Empty;
  }

  public IVisibilityTestable GetVisibilityTestable(object? renderTag) {
    return VisibilityTestables.Always;
  }

  public IHitTestable GetHitTestable(object? renderTag) {
    return HitTestables.Never;
  }

  private static Ellipse Arrange(Ellipse ellipse, IPoint center) {
    ellipse.SetCanvasArrangeRect(new Rect(center.X - HalfSize, center.Y - HalfSize, Size, Size));
    return ellipse;
  }
}
