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

using Avalonia;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.TouchCustomization;

/// <summary>
///   Renders port candidates as colored circles.
/// </summary>
public sealed class TouchPortCandidateRenderer : ObjectRendererBase<PortCandidateRenderTag, CircleVisual>
{
  private const double Radius = 8;

  private static readonly IBrush ValidFocusedFill = Brushes.LightGreen;
  private static readonly IPen ValidFocusedStroke = Pens.White;
  private static readonly IBrush ValidNonFocusedFill = Brushes.DarkGreen;
  private static readonly IPen ValidNonFocusedStroke = Pens.Gray;

  /// <summary>
  ///   Renders the port candidate of the given render tag as a colored circle.
  /// </summary>
  /// <param name="context">The context that describes where the renderer is used.</param>
  /// <param name="renderTag">The object that provides all the data required for rendering a port candidate.</param>
  /// <returns>The visual that renders the port candidate.</returns>
  protected override CircleVisual CreateVisual(IRenderContext context, PortCandidateRenderTag renderTag) {
    return UpdateVisual(context, new CircleVisual(), renderTag);
  }

  /// <summary>
  ///   Renders the port candidate of the given render tag as a colored circle.
  /// </summary>
  /// <param name="context">The render context.</param>
  /// <param name="oldVisual">The visual that has been created in the call to <see cref="CreateVisual"/>.</param>
  /// <param name="renderTag">The object that provides all the data required for rendering a port candidate.</param>
  /// <returns>The visual that renders the port candidate.</returns>
  protected override CircleVisual UpdateVisual(
      IRenderContext context,
      CircleVisual oldVisual,
      PortCandidateRenderTag renderTag) {
    var portCandidate = renderTag.PortCandidate;
    var current = renderTag.IsCurrentCandidate;

    var location = context.WorldToViewCoordinates(
        new SimplePort(portCandidate.Owner, portCandidate.LocationParameter).GetLocation());

    oldVisual.Rect = new Rect(location.X - Radius, location.Y - Radius, 2 * Radius, 2 * Radius);
    oldVisual.Fill = current ? ValidFocusedFill : ValidNonFocusedFill;
    oldVisual.Pen = current ? ValidFocusedStroke : ValidNonFocusedStroke;
    oldVisual.RenderTransform = context.ViewTransform;
    return oldVisual;
  }
}
