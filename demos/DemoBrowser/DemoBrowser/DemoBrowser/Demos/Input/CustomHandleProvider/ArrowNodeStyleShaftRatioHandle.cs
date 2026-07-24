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
///   interactively changing the <see cref="ArrowNodeStyle.ShaftRatio"/>.
/// </summary>
public class ArrowNodeStyleShaftRatioHandle : IHandle, IPoint
{
  private readonly Action shaftRatioChanged;
  private readonly INode node;
  private readonly ArrowNodeStyle style;

  private double xFactor;
  private double yFactor;
  private double initialShaftRatio;

  public ArrowNodeStyleShaftRatioHandle(INode node, Action shaftRatioChanged) {
    this.node = node;
    this.shaftRatioChanged = shaftRatioChanged;
    this.style = (ArrowNodeStyle) node.Style;
  }

  /// <inheritdoc/>
  public IPoint Location => this;

  /// <inheritdoc/>
  public void InitializeDrag(IInputModeContext context) {
    switch (style.Direction) {
      case ArrowNodeDirection.Right:
      case ArrowNodeDirection.Left:
        xFactor = 0;
        yFactor = -2.0 / node.Layout.Height;
        break;
      case ArrowNodeDirection.Up:
      case ArrowNodeDirection.Down:
        xFactor = -2.0 / node.Layout.Width;
        yFactor = 0;
        break;
    }
    initialShaftRatio = style.ShaftRatio;
  }

  /// <inheritdoc/>
  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    var delta = xFactor * (newLocation.X - originalLocation.X) + yFactor * (newLocation.Y - originalLocation.Y);
    style.ShaftRatio = Math.Max(0, Math.Min(initialShaftRatio + delta, 1));
    shaftRatioChanged();
  }

  /// <inheritdoc/>
  public void CancelDrag(IInputModeContext context, PointD originalLocation) {
    style.ShaftRatio = initialShaftRatio;
  }

  /// <inheritdoc/>
  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    HandleMove(context, originalLocation, newLocation);
  }

  /// <inheritdoc/>
  public HandleType Type => HandleType.Custom4;

  /// <inheritdoc/>
  public object? Tag => null;

  /// <inheritdoc/>
  public Cursor Cursor {
    get {
      var horizontal = style.Direction is ArrowNodeDirection.Right or ArrowNodeDirection.Left;
      return new Cursor(horizontal ? StandardCursorType.SizeNorthSouth : StandardCursorType.SizeWestEast);
    }
  }

  /// <inheritdoc/>
  public void HandleClick(ClickEventArgs evt) { }

  // --- IPoint ---

  public double X {
    get {
      var nl = node.Layout;
      if (style.Direction == ArrowNodeDirection.Up || style.Direction == ArrowNodeDirection.Down) {
        return nl.X + nl.Width * (1 - style.ShaftRatio) / 2;
      }
      if (style.Shape == ArrowStyleShape.DoubleArrow) {
        return nl.X + nl.Width / 2;
      }
      var headLength = ArrowNodeStyleAngleHandle.GetArrowHeadLength(nl, style);
      if (style.Direction == ArrowNodeDirection.Right) {
        return nl.X + (nl.Width - headLength) / 2;
      }
      return nl.X + headLength + (nl.Width - headLength) / 2;
    }
  }

  public double Y {
    get {
      var nl = node.Layout;
      if (style.Direction == ArrowNodeDirection.Left || style.Direction == ArrowNodeDirection.Right) {
        return nl.Y + nl.Height * (1 - style.ShaftRatio) / 2;
      }
      if (style.Shape == ArrowStyleShape.DoubleArrow) {
        return nl.Y + nl.Height / 2;
      }
      var headLength = ArrowNodeStyleAngleHandle.GetArrowHeadLength(nl, style);
      if (style.Direction == ArrowNodeDirection.Down) {
        return nl.Y + (nl.Height - headLength) / 2;
      }
      return nl.Y + headLength + (nl.Height - headLength) / 2;
    }
  }
}
