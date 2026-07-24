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
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.LabelEditing;

/// <summary>
///   Custom label edit helper that:
///   - Allows at most two labels per node
///   - Disallows editing the first label (redirects to add a second label)
///   - Uses custom placement and style for the first label
/// </summary>
public sealed class CustomEditLabelHelper : EditLabelHelper
{
  private readonly ILabelStyle firstLabelStyle;
  private readonly ILabelModelParameter firstLabelParam;
  private readonly ILabel? label;
  private readonly ILabelOwner? owner;

  public CustomEditLabelHelper(
      ILabelOwner? owner,
      ILabel? label,
      ILabelModelParameter firstLabelParam,
      ILabelStyle firstLabelStyle) {
    this.owner = owner;
    this.label = label;
    this.firstLabelParam = firstLabelParam;
    this.firstLabelStyle = firstLabelStyle;
  }

  /// <summary>
  ///   Prevents adding more than two labels to an owner.
  /// </summary>
  protected override void OnLabelAdding(IInputModeContext context, LabelEditingEventArgs args) {
    if (owner == null || owner.Labels.Count >= 2) {
      args.Cancel = true;
      return;
    }
    base.OnLabelAdding(context, args);
  }

  /// <summary>
  ///   Returns the special style for the first label; returns the base style for subsequent labels.
  /// </summary>
  protected override ILabelStyle? GetLabelStyle(IInputModeContext context, ILabelOwner owner) {
    if (owner.Labels.Count == 0 || owner.Labels[0].Style != firstLabelStyle) {
      return firstLabelStyle;
    }
    return base.GetLabelStyle(context, owner);
  }

  /// <summary>
  ///   Returns the special label model parameter for the first label; returns the base parameter otherwise.
  /// </summary>
  protected override ILabelModelParameter? GetLabelParameter(IInputModeContext context, ILabelOwner owner) {
    if (owner.Labels.Count == 0 || owner.Labels[0].LayoutParameter != firstLabelParam) {
      return firstLabelParam;
    }
    return base.GetLabelParameter(context, owner);
  }

  /// <summary>
  ///   Prevents editing the first label. For nodes with one label, adds a second label instead.
  ///   For nodes with two labels, edits the second label.
  /// </summary>
  protected override void OnLabelEditing(IInputModeContext context, LabelEditingEventArgs args) {
    if (label != null) {
      if (label.Style == firstLabelStyle) {
        // The first label is never editable
        args.Label = null;
        args.Cancel = true;
        return;
      }
      args.Label = label;
      args.Handled = true;
      return;
    }

    if (owner == null) {
      base.OnLabelEditing(context, args);
      return;
    }
    if (owner.Labels.Count <= 1) {
      // Add a second label instead (since the first one is never edited)
      OnLabelAdding(context, args);
      return;
    }

    // Edit the second label (the non-first-style label)
    args.Label = owner.Labels[0].Style == firstLabelStyle ? owner.Labels[1] : owner.Labels[0];
    args.Handled = true;
  }
}
