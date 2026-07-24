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
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReshapeHandleProvider;

/// <summary>
///   A custom <see cref="IHandle"/> that allows resizing a port's visualization by modifying the
///   <see cref="ShapePortStyle.RenderSize"/> of its style.
///   It also implements <see cref="IPoint"/> to provide a dynamic handle location.
/// </summary>
public class PortReshapeHandle : IHandle, IPoint
{
  private readonly IInputModeContext _context;
  private readonly IPort _port;
  private readonly ShapePortStyle _portStyle;
  private readonly HandlePositions _position;
  private readonly SizeD _minimumSize;
  private const int Margins = 4;

  private SizeD _initialRenderSize;

  public PortReshapeHandle(
      IInputModeContext context,
      IPort port,
      ShapePortStyle portStyle,
      HandlePositions position,
      SizeD minimumSize) {
    _context = context;
    _port = port;
    _portStyle = portStyle;
    _position = position;
    _minimumSize = minimumSize;
  }

  public IPoint Location => this;

  public HandleType Type => HandleType.Resize;

  public object? Tag => null;

  public Cursor Cursor =>
      _position switch {
          HandlePositions.Top => new Cursor(StandardCursorType.TopSide),
          HandlePositions.Bottom => new Cursor(StandardCursorType.BottomSide),
          HandlePositions.Right => new Cursor(StandardCursorType.RightSide),
          HandlePositions.Left => new Cursor(StandardCursorType.LeftSide),
          HandlePositions.TopLeft => new Cursor(StandardCursorType.TopLeftCorner),
          HandlePositions.TopRight => new Cursor(StandardCursorType.TopRightCorner),
          HandlePositions.BottomLeft => new Cursor(StandardCursorType.BottomLeftCorner),
          HandlePositions.BottomRight => new Cursor(StandardCursorType.BottomRightCorner),
          HandlePositions.Center => new Cursor(StandardCursorType.SizeAll),
          _ => new Cursor(StandardCursorType.Arrow)
      };

  public void HandleClick(ClickEventArgs evt) { }

  public void InitializeDrag(IInputModeContext context) {
    _initialRenderSize = _portStyle.RenderSize;
  }

  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    _portStyle.RenderSize = CalculateNewSize(CalculateDelta(originalLocation, newLocation));
  }

  public void CancelDrag(IInputModeContext context, PointD originalLocation) {
    _portStyle.RenderSize = _initialRenderSize;
  }

  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    _portStyle.RenderSize = CalculateNewSize(CalculateDelta(originalLocation, newLocation));
  }

  // IPoint implementation — provides the live handle location
  double IPoint.X => CalculateX();

  double IPoint.Y => CalculateY();

  private double CalculateX() {
    var x = _port.GetLocation().X;
    var zoom = _context.Lookup<ICanvasContext>()?.Zoom ?? 1.0;
    var margin = Margins / zoom;
    var halfW = _portStyle.RenderSize.Width / 2;
    if (_position is HandlePositions.TopLeft or HandlePositions.Left or HandlePositions.BottomLeft)
      return x - halfW - margin;
    if (_position is HandlePositions.TopRight or HandlePositions.Right or HandlePositions.BottomRight)
      return x + halfW + margin;
    return x;
  }

  private double CalculateY() {
    var y = _port.GetLocation().Y;
    var zoom = _context.Lookup<ICanvasContext>()?.Zoom ?? 1.0;
    var margin = Margins / zoom;
    var halfH = _portStyle.RenderSize.Height / 2;
    if (_position is HandlePositions.TopLeft or HandlePositions.Top or HandlePositions.TopRight)
      return y - halfH - margin;
    if (_position is HandlePositions.BottomLeft or HandlePositions.Bottom or HandlePositions.BottomRight)
      return y + halfH + margin;
    return y;
  }

  private SizeD CalculateDelta(PointD originalLocation, PointD newLocation) {
    double dx = newLocation.X - originalLocation.X;
    double dy = newLocation.Y - originalLocation.Y;
    return _position switch {
        HandlePositions.TopLeft => new SizeD(-2 * dx, -2 * dy),
        HandlePositions.Top => new SizeD(0, -2 * dy),
        HandlePositions.TopRight => new SizeD(2 * dx, -2 * dy),
        HandlePositions.Left => new SizeD(-2 * dx, 0),
        HandlePositions.Right => new SizeD(2 * dx, 0),
        HandlePositions.BottomLeft => new SizeD(-2 * dx, 2 * dy),
        HandlePositions.Bottom => new SizeD(0, 2 * dy),
        HandlePositions.BottomRight => new SizeD(2 * dx, 2 * dy),
        _ => new SizeD()
    };
  }

  private SizeD CalculateNewSize(SizeD delta) {
    var newW = Math.Max(_minimumSize.Width, _initialRenderSize.Width + delta.Width);
    var newH = Math.Max(_minimumSize.Height, _initialRenderSize.Height + delta.Height);
    return new SizeD(newW, newH);
  }
}
