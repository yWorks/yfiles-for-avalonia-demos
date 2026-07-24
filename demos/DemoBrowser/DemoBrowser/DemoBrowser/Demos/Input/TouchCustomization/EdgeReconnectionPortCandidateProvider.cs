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
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.TouchCustomization;

/// <summary>
///   An IEdgeReconnectionPortCandidateProvider that allows moving ports to any
///   other port candidate that another node provides.
/// </summary>
public sealed class EdgeReconnectionPortCandidateProvider : IEdgeReconnectionPortCandidateProvider
{
  private readonly IEdge edge;

  public EdgeReconnectionPortCandidateProvider(IEdge edge) {
    this.edge = edge;
  }

  public IEnumerable<IPortCandidate> GetSourcePortCandidates(IInputModeContext context) =>
      GetPortCandidates(context, source : true);

  public IEnumerable<IPortCandidate> GetTargetPortCandidates(IInputModeContext context) =>
      GetPortCandidates(context, source : false);

  private IEnumerable<IPortCandidate> GetPortCandidates(IInputModeContext context, bool source) {
    var result = new List<IPortCandidate>();

    // Add the current port as default
    var port = source ? edge.SourcePort : edge.TargetPort;
    if (port != null) {
      result.Add(new PortCandidate(port));
    }

    var graph = context.GetGraph();
    if (graph == null) {
      return result;
    }

    foreach (var node in graph.Nodes) {
      var provider = node.Lookup<IPortCandidateProvider>();
      if (provider != null) {
        var candidates = source ? provider.GetSourcePortCandidates(context) : provider.GetTargetPortCandidates(context);
        result.AddRange(candidates);
      } else {
        result.Add(new PortCandidate(node, FreeNodePortLocationModel.Center));
      }
    }
    return result;
  }
}
