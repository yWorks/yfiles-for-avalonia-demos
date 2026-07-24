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
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.NodeSelectionResizing;

/// <summary>
///   Base IReshapeHandler for the two node-selection resize modes.
///   Handles undo/redo, snapping, and orthogonal edge editing.
/// </summary>
public abstract class ReshapeHandlerBase : IReshapeHandler
{
  protected readonly Dictionary<INode, RectD> OriginalNodeLayouts = new();
  private readonly Dictionary<INode, IReshapeHandler> _reshapeHandlers = new();
  private readonly Dictionary<INode, INodeReshapeSnapResultProvider> _snapResultProviders = new();
  private readonly Dictionary<INode, OrthogonalEdgeDragHandler> _orthogonalDragHandlers = new();
  private ICompoundEdit? _compoundEdit;
  private RectD _originalBounds;

  protected readonly EncompassingRectangle Rectangle;

  public IRectangle Bounds => Rectangle.TightRectangle;

  protected RectD OriginalBounds => _originalBounds;

  protected IEnumerable<INode> ReshapeNodes => Rectangle.Nodes;

  public NodeSelectionReshapeHandle? Handle { get; set; }

  protected ReshapeHandlerBase(EncompassingRectangle rectangle) {
    Rectangle = rectangle;
  }

  public void InitializeReshape(IInputModeContext context) {
    _originalBounds = Rectangle.TightRectangle;

    // Register snap results callback
    var snapContext = context.Lookup<GraphSnapContext>();
    if (snapContext != null) {
      snapContext.CollectSnapResults += CollectSnapResults;
    }

    // Store original layouts and get handlers/providers for each node
    foreach (var node in ReshapeNodes) {
      OriginalNodeLayouts[node] = node.Layout.ToRectD();

      var reshapeHandler = node.Lookup<IReshapeHandler>();
      if (reshapeHandler != null) {
        reshapeHandler.InitializeReshape(context);
        _reshapeHandlers[node] = reshapeHandler;
      }

      var snapResultProvider = node.Lookup<INodeReshapeSnapResultProvider>();
      if (snapContext != null && snapResultProvider != null) {
        _snapResultProviders[node] = snapResultProvider;
      }

      var dragHandler = OrthogonalEdgeEditingContext.CreateOrthogonalEdgeDragHandler(context, node, false);
      if (dragHandler != null) {
        _orthogonalDragHandlers[node] = dragHandler;
      }
    }

    Handle!.MinimumSize = CalculateMinimumSize();
    Handle!.MaximumSize = CalculateMaximumSize();

    _compoundEdit = context.GetGraph()?.BeginEdit("Undo Group Resize", "Redo Group Resize");
  }

  private void CollectSnapResults(object? sender, CollectSnapResultsEventArgs evt) {
    var snapContext = (GraphSnapContext) sender!;
    var lastEvent = Handle!.Context.CanvasControl.LastPointerEvent;
    var fixedAspectRatio = Handle.RatioReshapeRecognizer(this, lastEvent);
    var centered = Handle.CenterReshapeRecognizer(this, lastEvent);

    var reshapePolicy = fixedAspectRatio ? Handle.ReshapePolicy : ReshapePolicy.None;
    var ratio = _originalBounds.Width / _originalBounds.Height;

    var minScaleX = Handle.MinimumSize.Width / _originalBounds.Width;
    var minScaleY = Handle.MinimumSize.Height / _originalBounds.Height;
    var maxScaleX = Handle.MaximumSize.Width / _originalBounds.Width;
    var maxScaleY = Handle.MaximumSize.Height / _originalBounds.Height;

    foreach (var (node, handler) in _snapResultProviders) {
      var layout = OriginalNodeLayouts[node];
      var topLeftFactor = FixZero(GetFactor(layout.X, layout.Y, layout, centered, Handle.Position));
      var bottomRightFactor = FixZero(GetFactor(layout.X + layout.Width, layout.Y + layout.Height, layout, centered,
          Handle.Position));
      var pointDiffFactor = FixZero(
          new PointD(bottomRightFactor.X - topLeftFactor.X, bottomRightFactor.Y - topLeftFactor.Y));
      var sizeChangeFactor = new SizeD(pointDiffFactor.X, pointDiffFactor.Y);

      var reshapeRectangleContext = new ReshapeRectangleContext(layout,
          new SizeD(layout.Width * minScaleX, layout.Height * minScaleY),
          new SizeD(layout.Width * maxScaleX, layout.Height * maxScaleY), RectD.Empty, RectD.Infinite, Handle.Position,
          topLeftFactor, bottomRightFactor, sizeChangeFactor, reshapePolicy, ratio);

      handler.CollectSnapResults(snapContext, evt, node, reshapeRectangleContext);
    }
  }

  protected virtual SizeD CalculateMinimumSize() => SizeD.Empty;

  protected virtual SizeD CalculateMaximumSize() => SizeD.Empty;

  protected virtual PointD GetFactor(
      double x,
      double y,
      RectD originalNodeLayout,
      bool centered,
      HandlePositions position) =>
      PointD.Origin;

  private PointD GetOrthogonalFactor(double x, double y, RectD layout, bool centered) {
    var ratio = _originalBounds.Width / _originalBounds.Height;
    if (Handle!.ReshapePolicy == ReshapePolicy.Horizontal) {
      var x2y = 1.0 / (ratio * (centered ? 1 : 2));
      var orthoPos = Handle.Position == HandlePositions.Right ? HandlePositions.Bottom : HandlePositions.Top;
      var ortho = GetFactor(x, y, layout, true, orthoPos);
      return new PointD(ortho.Y * x2y, 0);
    } else if (Handle.ReshapePolicy == ReshapePolicy.Vertical) {
      var x2y = ratio / (centered ? 1 : 2);
      var orthoPos = Handle.Position == HandlePositions.Bottom ? HandlePositions.Right : HandlePositions.Left;
      var ortho = GetFactor(x, y, layout, true, orthoPos);
      return new PointD(0, ortho.X * x2y);
    }
    return PointD.Origin;
  }

  public virtual void HandleReshape(IInputModeContext context, RectD originalBounds, RectD newBounds) {
    Rectangle.Reshape(newBounds);
    UpdateNodeLayouts(context, originalBounds, newBounds);
  }

  private void UpdateNodeLayouts(IInputModeContext context, RectD originalBounds, RectD newBounds) {
    var dMinX = newBounds.X - originalBounds.X;
    var dMinY = newBounds.Y - originalBounds.Y;
    var dMaxX = (newBounds.X + newBounds.Width) - (originalBounds.X + originalBounds.Width);
    var dMaxY = (newBounds.Y + newBounds.Height) - (originalBounds.Y + originalBounds.Height);

    double dx = 0, dy = 0;
    if (IsAnyLeft(Handle!.Position))
      dx = dMinX;
    else if (IsAnyRight(Handle.Position)) dx = dMaxX;
    if (IsAnyTop(Handle.Position))
      dy = dMinY;
    else if (IsAnyBottom(Handle.Position)) dy = dMaxY;

    var lastEvent = context.CanvasControl.LastPointerEvent;
    var centerResize = Handle.CenterReshapeRecognizer(this, lastEvent);
    var ratioResize = Handle.RatioReshapeRecognizer(this, lastEvent);
    var useOrthoFactors = ratioResize && (Handle.ReshapePolicy == ReshapePolicy.Horizontal ||
        Handle.ReshapePolicy == ReshapePolicy.Vertical);

    foreach (var (node, reshapeHandler) in _reshapeHandlers) {
      var origLayout = OriginalNodeLayouts[node];
      var maxOrigX = origLayout.X + origLayout.Width;
      var maxOrigY = origLayout.Y + origLayout.Height;

      var tlFactor = GetFactor(origLayout.X, origLayout.Y, origLayout, centerResize, Handle.Position);
      var brFactor = GetFactor(maxOrigX, maxOrigY, origLayout, centerResize, Handle.Position);

      var orthoTlFactor = PointD.Origin;
      var orthoBrFactor = PointD.Origin;
      if (useOrthoFactors) {
        orthoTlFactor = GetOrthogonalFactor(origLayout.X, origLayout.Y, origLayout, centerResize);
        orthoBrFactor = GetOrthogonalFactor(maxOrigX, maxOrigY, origLayout, centerResize);
      }

      var newX = origLayout.X + dx * tlFactor.X + dy * orthoTlFactor.Y;
      var newY = origLayout.Y + dy * tlFactor.Y + dx * orthoTlFactor.X;
      var newMaxX = maxOrigX + dx * brFactor.X + dy * orthoBrFactor.Y;
      var newMaxY = maxOrigY + dy * brFactor.Y + dx * orthoBrFactor.X;
      var newLayout = new RectD(newX, newY, newMaxX - newX, newMaxY - newY);

      reshapeHandler.HandleReshape(context, origLayout, newLayout);
    }

    foreach (var dragHandler in _orthogonalDragHandlers.Values) {
      dragHandler.HandleMove();
    }
  }

  public void CancelReshape(IInputModeContext context, RectD originalBounds) {
    Rectangle.Reshape(originalBounds);
    foreach (var (node, handler) in _reshapeHandlers) {
      handler.CancelReshape(context, OriginalNodeLayouts[node]);
    }
    foreach (var handler in _orthogonalDragHandlers.Values) {
      handler.CancelDrag();
    }
    _compoundEdit?.Cancel();
    Clear(context);
  }

  public void ReshapeFinished(IInputModeContext context, RectD originalBounds, RectD newBounds) {
    foreach (var (node, handler) in _reshapeHandlers) {
      var bounds = new RectD(handler.Bounds.X, handler.Bounds.Y, handler.Bounds.Width, handler.Bounds.Height);
      handler.ReshapeFinished(context, OriginalNodeLayouts[node], bounds);
    }
    foreach (var handler in _orthogonalDragHandlers.Values) {
      handler.FinishDrag();
    }
    _compoundEdit?.Commit();
    Clear(context);
  }

  protected virtual void Clear(IInputModeContext context) {
    var snapContext = context.Lookup<GraphSnapContext>();
    if (snapContext != null) {
      snapContext.CollectSnapResults -= CollectSnapResults;
    }
    _snapResultProviders.Clear();
    OriginalNodeLayouts.Clear();
    _reshapeHandlers.Clear();
    _orthogonalDragHandlers.Clear();
    _compoundEdit = null;
  }

  private static PointD FixZero(PointD p) {
    var x = Math.Abs(p.X) < 0.0001 ? 0 : p.X;
    var y = Math.Abs(p.Y) < 0.0001 ? 0 : p.Y;
    return new PointD(x, y);
  }

  protected static bool IsAnyTop(HandlePositions pos) =>
      (pos & (HandlePositions.TopLeft | HandlePositions.Top | HandlePositions.TopRight)) != 0;

  protected static bool IsAnyBottom(HandlePositions pos) =>
      (pos & (HandlePositions.BottomLeft | HandlePositions.Bottom | HandlePositions.BottomRight)) != 0;

  protected static bool IsAnyLeft(HandlePositions pos) =>
      (pos & (HandlePositions.TopLeft | HandlePositions.Left | HandlePositions.BottomLeft)) != 0;

  protected static bool IsAnyRight(HandlePositions pos) =>
      (pos & (HandlePositions.TopRight | HandlePositions.Right | HandlePositions.BottomRight)) != 0;
}

/// <summary>
///   Reshape handler for "Scale Locations" mode: scales node positions without changing node sizes.
/// </summary>
public class ScalingReshapeHandler : ReshapeHandlerBase
{
  public ScalingReshapeHandler(EncompassingRectangle rectangle) : base(rectangle) { }

  protected override SizeD CalculateMinimumSize() {
    double minW = 0, minH = 0;
    foreach (var node in ReshapeNodes) {
      minW = Math.Max(minW, node.Layout.Width);
      minH = Math.Max(minH, node.Layout.Height);
    }
    return new SizeD(minW, minH);
  }

  protected override SizeD CalculateMaximumSize() => SizeD.Infinite;

  protected override PointD GetFactor(double x, double y, RectD layout, bool centered, HandlePositions position) {
    double fx = 0;
    if ((position & HandlePositions.Vertical) == 0) {
      var boundsWidth = OriginalBounds.Width - layout.Width;
      if (boundsWidth <= 0) {
        fx = centered ? 0 : 0.5;
      } else {
        var xRatio = centered
            ? 2 * (layout.GetCenterX() - OriginalBounds.GetCenterX()) / boundsWidth
            : (layout.X - OriginalBounds.X) / boundsWidth;
        if (IsAnyLeft(position))
          fx = centered ? -xRatio : 1 - xRatio;
        else if (IsAnyRight(position)) fx = xRatio;
      }
    }
    double fy = 0;
    if ((position & HandlePositions.Horizontal) == 0) {
      var boundsHeight = OriginalBounds.Height - layout.Height;
      if (boundsHeight <= 0) {
        fy = centered ? 0 : 0.5;
      } else {
        var yRatio = centered
            ? 2 * (layout.GetCenterY() - OriginalBounds.GetCenterY()) / boundsHeight
            : (layout.Y - OriginalBounds.Y) / boundsHeight;
        if (IsAnyTop(position))
          fy = centered ? -yRatio : 1 - yRatio;
        else if (IsAnyBottom(position)) fy = yRatio;
      }
    }
    return new PointD(fx, fy);
  }

  public override void HandleReshape(IInputModeContext context, RectD originalBounds, RectD newBounds) {
    base.HandleReshape(context, originalBounds, newBounds);
    var graph = context.GetGraph();
    if (graph == null) return;
    foreach (var node in ReshapeNodes) {
      if (graph.IsGroupNode(node)) {
        graph.GetGroupingSupport().EnlargeGroupNode(context, node, true);
      }
    }
  }
}

/// <summary>
///   Reshape handler for "Resize Nodes" mode: scales both node sizes and positions uniformly.
/// </summary>
public class ResizingReshapeHandler : ReshapeHandlerBase
{
  public ResizingReshapeHandler(EncompassingRectangle rectangle) : base(rectangle) { }

  protected override SizeD CalculateMinimumSize() {
    double minScaleX = 0, minScaleY = 0;
    foreach (var node in ReshapeNodes) {
      var cp = node.Lookup<INodeSizeConstraintProvider>();
      if (cp != null) {
        var minSize = cp.GetMinimumSize();
        if (minSize != SizeD.Empty) {
          var origLayout = OriginalNodeLayouts[node];
          minScaleX = Math.Max(minScaleX, minSize.Width / origLayout.Width);
          minScaleY = Math.Max(minScaleY, minSize.Height / origLayout.Height);
        }
      }
    }
    return new SizeD(OriginalBounds.Width * minScaleX, OriginalBounds.Height * minScaleY);
  }

  protected override SizeD CalculateMaximumSize() {
    double maxScaleX = double.PositiveInfinity, maxScaleY = double.PositiveInfinity;
    foreach (var node in ReshapeNodes) {
      var cp = node.Lookup<INodeSizeConstraintProvider>();
      if (cp != null) {
        var maxSize = cp.GetMaximumSize();
        if (maxSize != SizeD.Infinite) {
          var origLayout = OriginalNodeLayouts[node];
          maxScaleX = Math.Min(maxScaleX, maxSize.Width / origLayout.Width);
          maxScaleY = Math.Min(maxScaleY, maxSize.Height / origLayout.Height);
        }
      }
    }
    var w = double.IsPositiveInfinity(maxScaleX) ? double.PositiveInfinity : OriginalBounds.Width * maxScaleX;
    var h = double.IsPositiveInfinity(maxScaleY) ? double.PositiveInfinity : OriginalBounds.Height * maxScaleY;
    return new SizeD(w, h);
  }

  protected override PointD GetFactor(double x, double y, RectD layout, bool centered, HandlePositions position) {
    var xRatio = centered
        ? 2 * (x - OriginalBounds.GetCenterX()) / OriginalBounds.Width
        : (x - OriginalBounds.X) / OriginalBounds.Width;
    var yRatio = centered
        ? 2 * (y - OriginalBounds.GetCenterY()) / OriginalBounds.Height
        : (y - OriginalBounds.Y) / OriginalBounds.Height;

    double fx = 0;
    if (IsAnyLeft(position))
      fx = centered ? -xRatio : 1 - xRatio;
    else if (IsAnyRight(position)) fx = xRatio;

    double fy = 0;
    if (IsAnyTop(position))
      fy = centered ? -yRatio : 1 - yRatio;
    else if (IsAnyBottom(position)) fy = yRatio;

    return new PointD(fx, fy);
  }
}
