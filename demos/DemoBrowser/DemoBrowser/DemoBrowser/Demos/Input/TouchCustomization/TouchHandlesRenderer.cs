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
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.TouchCustomization;

/// <summary>
///   Renders handles for resize and move as large circles.
/// </summary>
public sealed class TouchHandlesRenderer : ObjectRendererBase<HandlesRenderTag, VisualGroup>
{
  private const double HandleRadius = 15;

  private static readonly IBrush ResizeHandleFill = Brushes.DarkRed;
  private static readonly IBrush MoveHandleFill = Brushes.RoyalBlue;

  private readonly HandleType[] resizeHandles = [
      HandleType.Resize,
      HandleType.ResizeBottom,
      HandleType.ResizeBottomLeft,
      HandleType.ResizeBottomRight,
      HandleType.ResizeTop,
      HandleType.ResizeTopLeft,
      HandleType.ResizeTopRight,
      HandleType.ResizeLeft,
      HandleType.ResizeRight
  ];

  private readonly HandleType[] moveHandles = [HandleType.Move, HandleType.Move2, HandleType.Move3];

  /// <summary>
  ///   Renders the handles from the given render tag.
  /// </summary>
  /// <param name="context">The context that describes where the renderer is used.</param>
  /// <param name="renderTag">The object that provides all the data required for rendering handles.</param>
  /// <returns>The visualizations for the given render tag's handles.</returns>
  protected override VisualGroup CreateVisual(IRenderContext context, HandlesRenderTag renderTag) {
    return UpdateVisual(context, new VisualGroup(), renderTag);
  }

  /// <summary>
  ///   Renders the handles from the given render tag.
  /// </summary>
  /// <param name="context">The context that describes where the renderer is used.</param>
  /// <param name="oldVisual">The visual that has been created in the call to <see cref="CreateVisual"/>.</param>
  /// <param name="renderTag">The object that provides all the data required for rendering handles.</param>
  /// <returns>The visualizations for the given render tag's handles.</returns>
  protected override VisualGroup UpdateVisual(
      IRenderContext context,
      VisualGroup oldVisual,
      HandlesRenderTag renderTag) {
    // Show the handles with zoom independent size
    var radius = HandleRadius / context.CanvasControl.Zoom;

    var numberOldChildren = oldVisual.Children.Count;

    var index = 0;
    foreach (var handle in renderTag.Handles) {
      var type = handle.Type;
      var isResizeHandle = resizeHandles.Contains(type);
      var isMoveHandle = moveHandles.Contains(type);

      if (!isResizeHandle && !isMoveHandle) {
        continue;
      }

      CircleVisual circle;
      if (index >= numberOldChildren) {
        circle = new CircleVisual();
        oldVisual.Children.Add(circle);
      } else {
        circle = (CircleVisual) oldVisual.Children[index]!;
      }

      // place the reshape handles on the selection rectangle of the node by considering the handle offset
      var handleOffset = renderTag.InputMode.GetHandleOffset(handle) * (1 / context.Zoom);
      var handleLocation = handle.Location.ToPointD() + handleOffset;

      circle.Fill = isResizeHandle ? ResizeHandleFill : MoveHandleFill;
      circle.Rect = new Rect(handleLocation.X - radius, handleLocation.Y - radius, 2 * radius, 2 * radius);

      index++;
    }

    // Remove child elements that are not used anymore.
    for (; index < numberOldChildren; index++) {
      oldVisual.Children.RemoveAt(oldVisual.Children.Count - 1);
    }

    return oldVisual;
  }
}
