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
using System.Collections.Generic;
using yWorks.Geometry;
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.NodeSelectionResizing;

/// <summary>
///   An IRectangle that encompasses a set of node layouts. Can be invalidated to recompute
///   the tight bounds from the current node layouts, or explicitly reshaped.
/// </summary>
public sealed class EncompassingRectangle : IRectangle
{
  private readonly List<INode> nodes;
  private bool invalid = true;
  private RectD tightRectangle;
  private RectD marginRectangle;

  public IEnumerable<INode> Nodes => nodes;

  public InsetsD Margins { get; }

  public EncompassingRectangle(List<INode> nodes, InsetsD margins) {
    this.nodes = nodes;
    Margins = margins;
  }

  public void Invalidate() {
    invalid = true;
  }

  public void Reshape(IRectangle newRectangle) {
    tightRectangle = newRectangle.ToRectD();
    marginRectangle = tightRectangle.GetEnlarged(Margins);
    invalid = false;
  }

  private void Update() {
    if (!invalid) {
      return;
    }
    if (nodes.Count == 0) {
      Reshape(new RectD(0, 0, 0, 0));
    }

    double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
    foreach (var node in nodes) {
      var l = node.Layout;
      minX = Math.Min(minX, l.X);
      minY = Math.Min(minY, l.Y);
      maxX = Math.Max(maxX, l.X + l.Width);
      maxY = Math.Max(maxY, l.Y + l.Height);
    }
    Reshape(new RectD(minX, minY, maxX - minX, maxY - minY));
  }

  public double X {
    get {
      Update();
      return marginRectangle.X;
    }
  }

  public double Y {
    get {
      Update();
      return marginRectangle.Y;
    }
  }

  public double Width {
    get {
      Update();
      return marginRectangle.Width;
    }
  }

  public double Height {
    get {
      Update();
      return marginRectangle.Height;
    }
  }

  public RectD TightRectangle {
    get {
      Update();
      return tightRectangle;
    }
  }
}
