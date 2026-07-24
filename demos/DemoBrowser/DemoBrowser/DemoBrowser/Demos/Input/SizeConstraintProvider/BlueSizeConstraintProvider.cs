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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.SizeConstraintProvider;

/// <summary>
///   An <see cref="INodeSizeConstraintProvider"/> that prevents shrinking of nodes.
///   Additionally, neither side of the node can become larger than three times its initial
///   size in each resizing operation.
/// </summary>
public sealed class BlueSizeConstraintProvider : INodeSizeConstraintProvider
{
  private readonly INode node;

  public BlueSizeConstraintProvider(INode node) {
    this.node = node;
  }

  /// <summary>
  ///   Returns the current node size to prevent the shrinking of nodes.
  /// </summary>
  public SizeD GetMinimumSize() {
    return node.Layout.GetSize();
  }

  /// <summary>
  ///   Returns three times the current node size.
  /// </summary>
  public SizeD GetMaximumSize() {
    return new SizeD(node.Layout.Width * 3, node.Layout.Height * 3);
  }

  /// <summary>
  ///   Returns an empty rectangle since this area is not constrained.
  /// </summary>
  public RectD GetMinimumEnclosedArea() {
    return RectD.Empty;
  }
}
