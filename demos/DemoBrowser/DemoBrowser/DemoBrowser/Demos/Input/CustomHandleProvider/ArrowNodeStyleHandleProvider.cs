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
using yWorks.Controls.Input;
using yWorks.Graph;
using yWorks.Graph.Styles;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomHandleProvider;

/// <summary>
///   An <see cref="IHandleProvider"/> for nodes using an <see cref="ArrowNodeStyle"/> that provides
///   an <see cref="ArrowNodeStyleAngleHandle"/>, an <see cref="ArrowNodeStyleShaftRatioHandle"/>,
///   and further handles provided by a delegating provider.
/// </summary>
public class ArrowNodeStyleHandleProvider : IHandleProvider
{
  private readonly IHandleProvider? delegateProvider;
  private readonly Action stylePropertyChanged;
  private readonly INode node;

  public ArrowNodeStyleHandleProvider(
      INode node,
      Action stylePropertyChanged,
      IHandleProvider? delegateProvider = null) {
    this.node = node;
    this.stylePropertyChanged = stylePropertyChanged;
    this.delegateProvider = delegateProvider;
  }

  /// <inheritdoc/>
  public IEnumerable<IHandle> GetHandles(IInputModeContext context) {
    var handles = new List<IHandle>();

    if (delegateProvider != null) {
      handles.AddRange(delegateProvider.GetHandles(context));
    }

    if (node.Style is ArrowNodeStyle arrowStyle) {
      handles.Add(new ArrowNodeStyleAngleHandle(node, stylePropertyChanged));
      if (HasShaft(arrowStyle)) {
        handles.Add(new ArrowNodeStyleShaftRatioHandle(node, stylePropertyChanged));
      }
    }

    return handles;
  }

  private static bool HasShaft(ArrowNodeStyle style) {
    return style.Shape == ArrowStyleShape.Arrow || style.Shape == ArrowStyleShape.DoubleArrow ||
        style.Shape == ArrowStyleShape.NotchedArrow;
  }
}
