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
using Avalonia.Media;
using yWorks.Annotations;
using yWorks.Controls;
using yWorks.Graph;
using yWorks.Graph.Styles;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.Sankey;

/// <summary>
///   Renders a path between Sankey nodes.
/// </summary>
/// <remarks>
///   Incorporates the thickness which has been saved into the node tag.
/// </remarks>
public sealed class DemoEdgeStyle : DelegatingEdgeStyle
{
  private readonly BezierEdgeStyle style = new();
  private readonly IGraphSelection selection;
  private readonly bool highlight;

  public DemoEdgeStyle(IGraphSelection selection, bool highlight) {
    this.selection = selection;
    this.highlight = highlight;
  }

  protected override IEdgeStyle GetStyle([NotNull] IEdge edge) {
    var tag = (CustomTag?) edge.Tag;
    if (tag == null) {
      style.Pen = Pens.Black;
      return style;
    }
    var thickness = tag.thickness;
    var selected = selection.Contains(edge);
    tag.brush.Opacity = selected ? 0.5 : 0.8;

    style.Pen = new Pen(tag.brush, highlight ? Math.Max(thickness + 2, 2) : thickness);

    return style;
  }
}
