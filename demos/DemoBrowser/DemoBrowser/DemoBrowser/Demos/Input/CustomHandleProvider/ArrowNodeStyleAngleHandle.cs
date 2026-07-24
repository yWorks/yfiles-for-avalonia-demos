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
using Avalonia.Input;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomHandleProvider;

/// <summary>
///   An <see cref="IHandle"/> for nodes with an <see cref="ArrowNodeStyle"/> that allows
///   interactively changing the <see cref="ArrowNodeStyle.Angle"/>.
/// </summary>
public class ArrowNodeStyleAngleHandle : IHandle, IPoint
{
  private readonly Action angleChanged;
  private readonly INode node;
  private readonly ArrowNodeStyle style;
  private const double HandleOffset = 15.0;

  private double xFactor;
  private double yFactor;
  private double arrowSideWidth;
  private double initialAngle;
  private double initialHandleOffset;
  private double handleOffsetToHeadLengthForPositiveAngles;
  private double handleOffsetToHeadLengthForNegativeAngles;
  private double handleOffsetForMinAngle;
  private double handleOffsetForMaxAngle;

  public ArrowNodeStyleAngleHandle(INode node, Action angleChanged) {
    this.node = node;
    this.angleChanged = angleChanged;
    this.style = (ArrowNodeStyle) node.Style;
  }

  /// <inheritdoc/>
  public IPoint Location => this;

  /// <inheritdoc/>
  public void InitializeDrag(IInputModeContext context) {
    var nodeLayout = node.Layout;
    var isParallelogram = style.Shape == ArrowStyleShape.Parallelogram;
    var isTrapezoid = style.Shape == ArrowStyleShape.Trapezoid;
    var negativeAngleAllowed = style.ShaftRatio >= 1 || isTrapezoid || isParallelogram;

    arrowSideWidth = GetArrowSideWidth(nodeLayout, style);

    handleOffsetToHeadLengthForPositiveAngles = arrowSideWidth / (HandleOffset + arrowSideWidth);
    handleOffsetToHeadLengthForNegativeAngles = arrowSideWidth / HandleOffset;

    initialAngle = GetClampedAngle(style);
    initialHandleOffset = GetArrowHeadLength(nodeLayout, style) / (initialAngle < 0
        ? -handleOffsetToHeadLengthForNegativeAngles
        : handleOffsetToHeadLengthForPositiveAngles);

    var maxHeadLength = GetMaxArrowHeadLength(nodeLayout, style);
    handleOffsetForMaxAngle = maxHeadLength / handleOffsetToHeadLengthForPositiveAngles;
    handleOffsetForMinAngle = negativeAngleAllowed ? -maxHeadLength / handleOffsetToHeadLengthForNegativeAngles : 0;

    var direction = style.Direction;
    xFactor = direction == ArrowNodeDirection.Left ? 1 : direction == ArrowNodeDirection.Right ? -1 : 0;
    yFactor = direction == ArrowNodeDirection.Up ? 1 : direction == ArrowNodeDirection.Down ? -1 : 0;
    if (isParallelogram) {
      xFactor *= -1;
      yFactor *= -1;
    }
  }

  /// <inheritdoc/>
  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    var handleDelta = xFactor * (newLocation.X - originalLocation.X) + yFactor * (newLocation.Y - originalLocation.Y);
    var handleOff = Math.Max(handleOffsetForMinAngle,
        Math.Min(initialHandleOffset + handleDelta, handleOffsetForMaxAngle));
    var newHeadLength = handleOff < 0
        ? handleOff * handleOffsetToHeadLengthForNegativeAngles
        : handleOff * handleOffsetToHeadLengthForPositiveAngles;
    style.Angle = Math.Atan(newHeadLength / arrowSideWidth);
    angleChanged();
  }

  /// <inheritdoc/>
  public void CancelDrag(IInputModeContext context, PointD originalLocation) {
    style.Angle = initialAngle;
  }

  /// <inheritdoc/>
  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    HandleMove(context, originalLocation, newLocation);
  }

  /// <inheritdoc/>
  public HandleType Type => HandleType.Custom3;

  /// <inheritdoc/>
  public object? Tag => null;

  /// <inheritdoc/>
  public Cursor Cursor {
    get {
      var horizontal = style.Direction is ArrowNodeDirection.Right or ArrowNodeDirection.Left;
      return new Cursor(horizontal ? StandardCursorType.SizeWestEast : StandardCursorType.SizeNorthSouth);
    }
  }

  /// <inheritdoc/>
  public void HandleClick(ClickEventArgs evt) { }

  // --- IPoint ---

  public double X {
    get {
      var nl = node.Layout;
      switch (style.Direction) {
        case ArrowNodeDirection.Right: {
          var offset = CalculateHandleInDirectionOffset();
          return style.Shape == ArrowStyleShape.Parallelogram ? nl.X + offset : nl.X + nl.Width - offset;
        }
        case ArrowNodeDirection.Up:
          return nl.X - HandleOffset;
        case ArrowNodeDirection.Left: {
          var offset = CalculateHandleInDirectionOffset();
          return style.Shape == ArrowStyleShape.Parallelogram ? nl.X + nl.Width - offset : nl.X + offset;
        }
        case ArrowNodeDirection.Down:
          return style.Shape == ArrowStyleShape.Trapezoid ? nl.X + nl.Width + HandleOffset : nl.X - HandleOffset;
      }
      return 0;
    }
  }

  public double Y {
    get {
      var nl = node.Layout;
      switch (style.Direction) {
        case ArrowNodeDirection.Right:
          return nl.Y - HandleOffset;
        case ArrowNodeDirection.Up: {
          var offset = CalculateHandleInDirectionOffset();
          return style.Shape == ArrowStyleShape.Parallelogram ? nl.Y + nl.Height - offset : nl.Y + offset;
        }
        case ArrowNodeDirection.Left:
          return style.Shape == ArrowStyleShape.Trapezoid ? nl.Y + nl.Height + HandleOffset : nl.Y - HandleOffset;
        case ArrowNodeDirection.Down: {
          var offset = CalculateHandleInDirectionOffset();
          return style.Shape == ArrowStyleShape.Parallelogram ? nl.Y + offset : nl.Y + nl.Height - offset;
        }
      }
      return 0;
    }
  }

  private double CalculateHandleInDirectionOffset() {
    var headLength = GetArrowHeadLength(node.Layout, style);
    var sideWidth = GetArrowSideWidth(node.Layout, style);
    var scaledHeadLength = headLength * (HandleOffset + sideWidth) / sideWidth;
    var angle = GetClampedAngle(style);
    return angle >= 0 ? scaledHeadLength : headLength - scaledHeadLength;
  }

  public static double GetClampedAngle(ArrowNodeStyle style) {
    var angle = Math.Min(Math.PI * 0.5, style.Angle);
    if (angle < 0) {
      if (style.ShaftRatio >= 1 || style.Shape == ArrowStyleShape.Parallelogram ||
          style.Shape == ArrowStyleShape.Trapezoid) {
        angle = Math.Max(-Math.PI * 0.5, angle);
      } else {
        angle = 0;
      }
    }
    return angle;
  }

  private static double GetArrowSideWidth(IRectangle nodeLayout, ArrowNodeStyle style) {
    var isParallelogram = style.Shape == ArrowStyleShape.Parallelogram;
    var isTrapezoid = style.Shape == ArrowStyleShape.Trapezoid;
    var againstDirectionSize = style.Direction == ArrowNodeDirection.Up || style.Direction == ArrowNodeDirection.Down
        ? nodeLayout.Width
        : nodeLayout.Height;
    return againstDirectionSize * (isParallelogram || isTrapezoid ? 1 : 0.5);
  }

  private static double GetMaxArrowHeadLength(IRectangle nodeLayout, ArrowNodeStyle style) {
    var isTrapezoid = style.Shape == ArrowStyleShape.Trapezoid;
    var isDoubleArrow = style.Shape == ArrowStyleShape.DoubleArrow;
    var inDirectionSize = style.Direction == ArrowNodeDirection.Up || style.Direction == ArrowNodeDirection.Down
        ? nodeLayout.Height
        : nodeLayout.Width;
    return inDirectionSize * (isDoubleArrow || isTrapezoid ? 0.5 : 1);
  }

  public static double GetArrowHeadLength(IRectangle nodeLayout, ArrowNodeStyle style) {
    var maxArrowLength = GetMaxArrowHeadLength(nodeLayout, style);
    var sideWidth = GetArrowSideWidth(nodeLayout, style);
    var angle = GetClampedAngle(style);
    var maxHeadLength = sideWidth * Math.Tan(Math.Abs(angle));
    return Math.Min(maxHeadLength, maxArrowLength);
  }
}
