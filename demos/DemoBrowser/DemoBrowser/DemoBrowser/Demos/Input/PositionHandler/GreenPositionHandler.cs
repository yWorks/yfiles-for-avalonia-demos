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
using yWorks.Controls.Input;
using yWorks.Geometry;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.PositionHandler;

/// <summary>
///   A position handler that constrains node movement to one axis per gesture
///   (horizontal or vertical, determined by the dominant direction of the drag).
/// </summary>
public sealed class GreenPositionHandler : IPositionHandler
{
  private readonly IPositionHandler handler;
  private PointD lastLocation;

  public GreenPositionHandler(IPositionHandler handler) {
    this.handler = handler;
  }

  public IPoint Location => handler.Location;

  public void InitializeDrag(IInputModeContext context) {
    handler.InitializeDrag(context);
    lastLocation = new PointD(handler.Location.X, handler.Location.Y);
  }

  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    var dx = newLocation.X - originalLocation.X;
    var dy = newLocation.Y - originalLocation.Y;
    var isHorizontal = Math.Abs(dx) > Math.Abs(dy);

    var constrained = isHorizontal
        ? new PointD(newLocation.X, originalLocation.Y)
        : new PointD(originalLocation.X, newLocation.Y);

    if (constrained == lastLocation) return;

    handler.HandleMove(context, originalLocation, constrained);
    lastLocation = constrained;
  }

  public void CancelDrag(IInputModeContext context, PointD originalLocation) {
    handler.CancelDrag(context, originalLocation);
  }

  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    handler.DragFinished(context, originalLocation, lastLocation);
  }
}
