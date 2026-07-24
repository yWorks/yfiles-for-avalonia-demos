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
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReparentHandler;

/// <summary>
///   A custom <see cref="ReparentNodeHandler"/> that restricts reparenting based on node tag colors.
/// </summary>
public class ConstraintReparentNodeHandler : ReparentNodeHandler
{
  /// <summary>
  ///   Returns true if the base implementation returns true, or if the node tag is "green"
  ///   (green nodes always trigger a reparent gesture).
  /// </summary>
  public override bool IsReparentGesture(IInputModeContext context, INode node) =>
      base.IsReparentGesture(context, node) || node.Tag is "green";

  /// <summary>
  ///   Returns false for red nodes (they cannot be reparented), true otherwise.
  /// </summary>
  public override bool ShouldReparent(IInputModeContext context, INode node) => node.Tag is not "red";

  /// <summary>
  ///   Allows reparenting only if the node and its new parent share the same tag color.
  ///   Nodes without a tag can be reparented freely.
  /// </summary>
  public override bool IsValidParent(IInputModeContext context, INode node, INode? newParent) {
    if (node.Tag is not string nodeTag) {
      return true;
    }

    if (newParent?.Tag is string parentTag) {
      return nodeTag == parentTag;
    }

    return newParent == null;
  }
}
