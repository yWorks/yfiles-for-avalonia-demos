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

using Avalonia.Input;
using yWorks.Controls.Input;
using yWorks.Geometry;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.TouchCustomization;

/// <summary>
///   A handle implementation that wraps another handle and overrides the handle type and cursor.
///   This makes it possible to use a different handle appearance for touch-friendly handles.
/// </summary>
public class WrappingHandle : IHandle
{
  private readonly IHandle wrappedHandle;
  private readonly HandleType? handleType;
  private readonly Cursor? handleCursor;

  public WrappingHandle(IHandle wrappedHandle, HandleType? handleType, Cursor? handleCursor) {
    this.wrappedHandle = wrappedHandle;
    this.handleType = handleType;
    this.handleCursor = handleCursor;
  }

  public HandleType Type => handleType ?? wrappedHandle.Type;

  public Cursor Cursor => handleCursor ?? wrappedHandle.Cursor;

  public IPoint Location => wrappedHandle.Location;

  public object? Tag => null;

  public void InitializeDrag(IInputModeContext context) => wrappedHandle.InitializeDrag(context);

  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) =>
      wrappedHandle.HandleMove(context, originalLocation, newLocation);

  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) =>
      wrappedHandle.DragFinished(context, originalLocation, newLocation);

  public void CancelDrag(IInputModeContext context, PointD originalLocation) =>
      wrappedHandle.CancelDrag(context, originalLocation);

  public void HandleClick(ClickEventArgs evt) => wrappedHandle.HandleClick(evt);
}
