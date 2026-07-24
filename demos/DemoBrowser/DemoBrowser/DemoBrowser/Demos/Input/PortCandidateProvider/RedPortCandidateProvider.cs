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
using yWorks.Graph;
using yWorks.Graph.PortLocationModels;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.PortCandidateProvider;

/// <summary>
///   This port candidate provider does not allow edges to start or end at a node.
/// </summary>
/// <remarks>
///   It returns a single invalid candidate at the node center to display the
///   invalid port highlight at that location.
/// </remarks>
public class RedPortCandidateProvider : PortCandidateProviderBase
{
  private readonly INode node;

  public RedPortCandidateProvider(INode node) {
    this.node = node;
  }

  /// <summary>
  ///   Returns a list with a single invalid port candidate at the node center.
  /// </summary>
  /// <remarks>
  ///   The various variants of <c>GetPortCandidates</c> in
  ///   <see cref="PortCandidateProviderBase"/> delegate to this method.
  /// </remarks>
  protected override IEnumerable<IPortCandidate> GetPortCandidates(IInputModeContext context) {
    return new List<IPortCandidate> {
        new PortCandidate(node, FreeNodePortLocationModel.Center, PortCandidateValidity.Invalid)
    };
  }
}
