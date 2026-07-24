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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.PortCandidateProvider;

/// <summary>
///   This port candidate provider only allows connections from other green nodes.
///   It returns different candidates for source and target ports:
///   <list type="bullet">
///     <item>As a source, it offers the node's existing ports (or shape-geometry fallback).</item>
///     <item>As a target, it only accepts connections whose source port belongs to a green node.</item>
///   </list>
/// </summary>
public class GreenPortCandidateProvider : PortCandidateProviderBase
{
  private readonly INode node;

  public GreenPortCandidateProvider(INode node) {
    this.node = node;
  }

  /// <summary>
  ///   Returns a central port candidate only when the source node is green;
  ///   returns an empty list otherwise.
  /// </summary>
  public override IEnumerable<IPortCandidate> GetTargetPortCandidates(
      IInputModeContext context,
      IPortCandidate source) {
    if (source?.Owner?.Tag as string == "green") {
      return PortCandidateProviders.FromNodeCenter(node).GetTargetPortCandidates(context, source);
    }
    return new List<IPortCandidate>();
  }

  /// <summary>
  ///   Returns candidates for each existing port on the node, marking occupied ports as invalid.
  /// </summary>
  /// <remarks>
  ///   Falls back to shape-geometry candidates if no valid port exists.
  ///   This method is used for source ports (the target override handles target ports).
  /// </remarks>
  protected override IEnumerable<IPortCandidate> GetPortCandidates(IInputModeContext context) {
    var candidates = new List<IPortCandidate>();
    var graph = context.GetGraph();
    var hasValid = false;

    if (graph != null) {
      foreach (var port in node.Ports) {
        var valid = graph.Degree(port) == 0;
        hasValid = hasValid || valid;
        candidates.Add(new PortCandidate(port) {
            Validity = valid ? PortCandidateValidity.Valid : PortCandidateValidity.Invalid
        });
      }
    }

    // If no valid candidate exists, fall back to the mid-point of each side of the node
    if (!hasValid) {
      foreach (var c in PortCandidateProviders.FromShapeGeometry(node, 0.5).GetSourcePortCandidates(context)) {
        candidates.Add(c);
      }
    }

    return candidates;
  }
}
