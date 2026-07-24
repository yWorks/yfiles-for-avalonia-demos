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

using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.PositionHandler;

/// <summary>
///   A position handler that limits the movement of a node to within a boundary rectangle,
///   delegating other behavior to the wrapped handler.
/// </summary>
public sealed class OrangePositionHandler : IPositionHandler
{
  private readonly IPositionHandler handler;
  private readonly INode node;
  private readonly RectD boundaryRectangle;
  private RectD positionBounds;

  public OrangePositionHandler(RectD boundary, INode node, IPositionHandler handler) {
    boundaryRectangle = boundary;
    this.node = node;
    this.handler = handler;
  }

  public IPoint Location => handler.Location;

  public void InitializeDrag(IInputModeContext context) {
    handler.InitializeDrag(context);
    // Shrink the boundary by the node size to get the valid range for the upper-left corner
    positionBounds = new RectD(boundaryRectangle.X, boundaryRectangle.Y,
        boundaryRectangle.Width - node.Layout.Width, boundaryRectangle.Height - node.Layout.Height);
  }

  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    handler.HandleMove(context, originalLocation, newLocation.GetConstrained(positionBounds));
  }

  public void CancelDrag(IInputModeContext context, PointD originalLocation) {
    handler.CancelDrag(context, originalLocation);
  }

  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    handler.DragFinished(context, originalLocation, newLocation.GetConstrained(positionBounds));
  }
}
