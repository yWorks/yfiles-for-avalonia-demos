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

using System.Collections.Generic;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.InteractiveGraphRestructuring;

/// <summary>
///   An <see cref="IPositionHandler"/> that moves the bends of an edge.
/// </summary>
public sealed class EdgePositionHandler : IPositionHandler
{
  private readonly IEdge edge;
  private readonly List<(IHandle Handle, PointD OriginalLocation)> handles = [];
  private readonly MutablePoint location = new();

  public EdgePositionHandler(IEdge edge) {
    this.edge = edge;
  }

  public IPoint Location => location;

  public void InitializeDrag(IInputModeContext context) {
    handles.Clear();
    foreach (var bend in edge.Bends) {
      var handle = bend.Lookup<IHandle>();
      if (handle != null) {
        handles.Add((handle, handle.Location.ToPointD()));
      }
    }
  }

  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    var delta = newLocation - originalLocation;
    foreach (var (handle, origLoc) in handles) {
      handle.HandleMove(context, origLoc, origLoc + delta);
    }
  }

  public void CancelDrag(IInputModeContext context, PointD originalLocation) {
    foreach (var (handle, origLoc) in handles) {
      handle.CancelDrag(context, origLoc);
    }
  }

  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    var delta = newLocation - originalLocation;
    foreach (var (handle, origLoc) in handles) {
      handle.DragFinished(context, origLoc, origLoc + delta);
    }
  }
}
