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
using yWorks.Annotations;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.Sankey;

class HorizontallyConstrainedPositionHandler : ConstrainedPositionHandler
{
  private readonly List<(IBend bend, PointD originalLocation)> movingBends = new();
  private readonly INode node;

  public HorizontallyConstrainedPositionHandler(INode node, IPositionHandler wrappedHandler) : base(wrappedHandler) {
    this.node = node;
  }

  protected override PointD ConstrainNewLocation(
      IInputModeContext context,
      PointD originalLocation,
      PointD newLocation) {
    return new PointD(originalLocation.X, newLocation.Y);
  }

  protected override void OnInitialized([NotNull] IInputModeContext context, PointD originalLocation) {
    var graph = context.GetGraph();
    if (graph != null) {
      foreach (var edge in graph.InEdgesAt(node)) {
        if (edge.Bends.Count >= 2) {
          var bend = edge.Bends[edge.Bends.Count - 1];
          movingBends.Add((bend, bend.Location.ToPointD()));
        }
      }
      foreach (var edge in graph.OutEdgesAt(node)) {
        if (edge.Bends.Count >= 2) {
          var bend = edge.Bends[0];
          movingBends.Add((bend, bend.Location.ToPointD()));
        }
      }
    }
  }

  protected override void OnMoved([NotNull] IInputModeContext context, PointD originalLocation, PointD newLocation) {
    var delta = newLocation - originalLocation;
    var graph = context.GetGraph()!;
    // Also move directly adjacent bends, which looks nicer
    foreach (var (bend, originalBendLocation) in movingBends) {
      graph.SetBendLocation(bend, originalBendLocation + delta);
    }
  }

  protected override void OnCanceled([NotNull] IInputModeContext context, PointD originalLocation) {
    var graph = context.GetGraph()!;
    foreach (var (bend, originalBendLocation) in movingBends) {
      graph.SetBendLocation(bend, originalBendLocation);
    }
  }
}
