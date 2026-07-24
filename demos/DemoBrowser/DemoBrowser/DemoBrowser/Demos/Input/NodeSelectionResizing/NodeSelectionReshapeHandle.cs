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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.NodeSelectionResizing;

/// <summary>
///   An IHandle wrapping a ReshapeHandlerHandle that places itself outside the
///   EncompassingRectangle's margins.
/// </summary>
public sealed class NodeSelectionReshapeHandle : IHandle
{
  private readonly ReshapeHandlerHandle _reshapeHandlerHandle;
  private IPoint? _location;

  public IInputModeContext Context { get; }

  public InsetsD Margins { get; }

  public NodeSelectionReshapeHandle(
      IInputModeContext context,
      HandlePositions position,
      IReshapeHandler reshapeHandler,
      InsetsD margins) {
    Context = context;
    Margins = margins;
    _reshapeHandlerHandle = new ReshapeHandlerHandle(position, reshapeHandler);

    if ((position & HandlePositions.Vertical) != 0) {
      _reshapeHandlerHandle.ReshapePolicy = ReshapePolicy.Vertical;
    } else if ((position & HandlePositions.Horizontal) != 0) {
      _reshapeHandlerHandle.ReshapePolicy = ReshapePolicy.Horizontal;
    } else {
      _reshapeHandlerHandle.ReshapePolicy = ReshapePolicy.Projection;
    }

    // Use the directional constraint recognizer from the GEIM's handle input mode for ratio resizing
    if (context.InputMode is GraphEditorInputMode geim) {
      _reshapeHandlerHandle.RatioReshapeRecognizer = geim.HandleInputMode.DirectionalConstraintRecognizer;
    }
  }

  public IPoint Location => _location ??= new HandleLocation(this);

  public IReshapeHandler ReshapeHandler => _reshapeHandlerHandle.ReshapeHandler;

  public HandlePositions Position => _reshapeHandlerHandle.Position;

  public ReshapePolicy ReshapePolicy => _reshapeHandlerHandle.ReshapePolicy;

  public SizeD MinimumSize {
    get => _reshapeHandlerHandle.MinimumSize.ToSizeD();
    set => _reshapeHandlerHandle.MinimumSize = value;
  }

  public SizeD MaximumSize {
    get => _reshapeHandlerHandle.MaximumSize.ToSizeD();
    set => _reshapeHandlerHandle.MaximumSize = value;
  }

  public bool CenterReshapeRecognizer(object src, EventArgs evt) =>
      _reshapeHandlerHandle.CenterReshapeRecognizer(src, evt);

  public bool RatioReshapeRecognizer(object src, EventArgs evt) =>
      _reshapeHandlerHandle.RatioReshapeRecognizer?.Invoke(src, evt) ?? false;

  public void InitializeDrag(IInputModeContext context) => _reshapeHandlerHandle.InitializeDrag(context);

  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) =>
      _reshapeHandlerHandle.HandleMove(context, originalLocation, newLocation);

  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) =>
      _reshapeHandlerHandle.DragFinished(context, originalLocation, newLocation);

  public void CancelDrag(IInputModeContext context, PointD originalLocation) =>
      _reshapeHandlerHandle.CancelDrag(context, originalLocation);

  public void HandleClick(ClickEventArgs eventArgs) { }

  public Cursor Cursor => _reshapeHandlerHandle.Cursor;

  public HandleType Type => _reshapeHandlerHandle.Type;

  public object? Tag => null;
}

/// <summary>
///   An IPoint that computes the handle's screen position based on the reshape handler bounds
///   and the encompassing rectangle's margins and zoom.
/// </summary>
internal class HandleLocation : IPoint
{
  private const double Offset = 5;
  private readonly NodeSelectionReshapeHandle _handle;

  public HandleLocation(NodeSelectionReshapeHandle handle) {
    _handle = handle;
  }

  public double X {
    get {
      var bounds = _handle.ReshapeHandler.Bounds;
      var pos = _handle.Position;
      var zoom = _handle.Context.CanvasControl?.Zoom ?? 1.0;
      if ((pos & (HandlePositions.TopLeft | HandlePositions.Left | HandlePositions.BottomLeft)) != 0) {
        return bounds.X - (_handle.Margins.Left + Offset / zoom);
      } else if ((pos & (HandlePositions.TopRight | HandlePositions.Right | HandlePositions.BottomRight)) != 0) {
        return bounds.GetMaxX() + (_handle.Margins.Right + Offset / zoom);
      } else {
        return bounds.GetCenterX();
      }
    }
  }

  public double Y {
    get {
      var bounds = _handle.ReshapeHandler.Bounds;
      var pos = _handle.Position;
      var zoom = _handle.Context.CanvasControl?.Zoom ?? 1.0;
      if ((pos & (HandlePositions.TopLeft | HandlePositions.Top | HandlePositions.TopRight)) != 0) {
        return bounds.Y - (_handle.Margins.Top + Offset / zoom);
      } else if ((pos & (HandlePositions.BottomLeft | HandlePositions.Bottom | HandlePositions.BottomRight)) != 0) {
        return bounds.GetMaxY() + (_handle.Margins.Top + Offset / zoom);
      } else {
        return bounds.GetCenterY();
      }
    }
  }
}
