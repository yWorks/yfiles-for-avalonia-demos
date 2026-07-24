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
///   This port candidate provider offers candidates for each existing port on a node.
///   Ports that already have a connected edge are marked as invalid.
///   If the node has no ports, a single invalid candidate at the center is returned as fallback.
/// </summary>
public class BluePortCandidateProvider : PortCandidateProviderBase
{
  private readonly INode node;

  public BluePortCandidateProvider(INode node) {
    this.node = node;
  }

  /// <summary>
  ///   Returns one candidate per port.
  /// </summary>
  /// <remarks>
  ///   Occupied ports are marked invalid.
  ///   Falls back to a center invalid candidate when no ports exist.
  /// </remarks>
  protected override IEnumerable<IPortCandidate> GetPortCandidates(IInputModeContext context) {
    var candidates = new List<IPortCandidate>();
    var graph = context.GetGraph();

    if (graph != null) {
      foreach (var port in node.Ports) {
        candidates.Add(new PortCandidate(port) {
            Validity = graph.Degree(port) == 0 ? PortCandidateValidity.Valid : PortCandidateValidity.Invalid
        });
      }
    }

    if (candidates.Count == 0) {
      candidates.Add(new PortCandidate(node, FreeNodePortLocationModel.Center) {
          Validity = PortCandidateValidity.Invalid
      });
    }

    return candidates;
  }
}
