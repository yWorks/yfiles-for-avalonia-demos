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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CircleSnapping;

public sealed class EqualAngleObjectRenderer : ObjectRendererBase<SnapResult, EqualAngleVisual>
{
  protected override EqualAngleVisual? CreateVisual(IRenderContext context, SnapResult snapResult) {
    // determine the pen to render with
    var pen = context.CanvasControl.TryFindResource(SnapReference.SnapReferencePenKey, out var result) ? result as IPen : null ?? Pens.Gray;
    return snapResult.Reference is EqualAngleSnapLine ? new EqualAngleVisual(context, snapResult, pen) : null;
  }
}

public sealed class EqualAngleVisual : VisualGroup
{
  public EqualAngleVisual(IRenderContext context, SnapResult snapResult, IPen? pen) {
    if (snapResult.Reference is not EqualAngleSnapLine snapReference || snapResult.Item is not INode node) {
      return;
    }
    // render the lines and arcs in view coordinates
    RenderTransform = context.IntermediateTransform;
    this.SetCanvasArrangeRect(new());

    // convert the utility points for the lines and arcs to view coordinates
    var p = ToView(context, snapReference.Parent.Layout.GetCenter());
    var s1 = ToView(context, snapReference.FirstSibling.Layout.GetCenter());
    var s2 = ToView(context, snapReference.SecondSibling.Layout.GetCenter());
    var c = ToView(context, snapReference.CenteredPoint);
    var snappedLocation = ToView(context, node.Layout.GetCenter());

    // add the three lines from the parent through the siblings and the moved node
    var line1 = new Line() { StartPoint = p, EndPoint = s1 };
    line1.SetPen(pen);
    Add(line1);

    var line2 = new Line() { StartPoint = p, EndPoint = s2 };
    line2.SetPen(pen);
    Add(line2);

    var line3 = new Line() { StartPoint = p, EndPoint = c };
    line3.SetPen(pen);
    Add(line3);

    // to indicate the same angle between the three lines, we add double arcs
    // the first arcs shall be placed at half the distance to the closest node (from the parent)
    var toStart = (Vector) s1 - (Vector) p;
    var toEnd = (Vector) s2 - (Vector) p;
    var toSnapped = (Vector) snappedLocation - (Vector) p;
    var shortestDistance = Math.Min(Math.Min(toStart.Length, toEnd.Length), toSnapped.Length);
    var indicatorRadius = shortestDistance * 0.5;
    // the second arc uses a radius increased by 5
    var equalAngleIndicatorRadius = indicatorRadius + 5;

    // to use an ArcSegment we need to determine whether the arc is large (> Math.PI) and rendered clockwise
    // we consider the line orthogonal to the line from p to snappedLocation:
    // if the snappedLocation and s1 are on different sides of this line, we need a large arc
    var isLargeArc = IsLeft(0, 0, toSnapped.Y, -toSnapped.X, toSnapped.X, toSnapped.Y) !=
        IsLeft(0, 0, toSnapped.Y, -toSnapped.X, toStart.X, toStart.Y);

    // if s1 is left of the snapped location, we sweep clockwise, otherwise counter-clockwise
    var clockwise = IsLeft(0, 0, toSnapped.X, toSnapped.Y, toStart.X, toStart.Y);
    var sweepDirection = clockwise ? SweepDirection.Clockwise : SweepDirection.CounterClockwise;

    toStart = toStart.Normalize();
    toEnd = toEnd.Normalize();
    AddArc(pen, p, indicatorRadius, toStart, toEnd, isLargeArc, sweepDirection);
    AddArc(pen, p, equalAngleIndicatorRadius, toStart, toEnd, isLargeArc, sweepDirection);
  }

  private void AddArc(
      IPen? pen,
      Point center,
      double radius,
      Vector toStart,
      Vector toEnd,
      bool isLargeArc,
      SweepDirection sweepDirection) {
    // calculate the start and end location of the arc considering the given radius
    var start = center + (toStart * radius);
    var end = center + (toEnd * radius);
    var arc = new Path {
      Data = new PathGeometry {
        Figures = new PathFigures() {
                  new PathFigure() {
                    StartPoint = start,
                    Segments = new PathSegments() {
                        new ArcSegment() {
                          Point = end,
                          Size = new Size(radius, radius),
                          RotationAngle = 0,
                          IsLargeArc = isLargeArc,
                          SweepDirection = sweepDirection,
                          IsStroked = true
                        }
                      },
                    IsClosed = false
                  }
          }
      }
    };
    arc.SetCanvasArrangeRect(new Rect(default, new Size(radius, radius)));
    arc.SetPen(pen);
    Add(arc);
  }

  public bool IsLeft(double fromX, double fromY, double toX, double toY, double pX, double pY) {
    return (toX - fromX) * (-pY + fromY) - (-toY + fromY) * (pX - fromX) > 0;
  }

  internal static Point ToView(IRenderContext context, PointD worldPoint) {
    return context.WorldToIntermediateCoordinates(worldPoint).ToPoint();
  }
}
