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

using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.SingleSelection;

/// <summary>
///   Helper class that enables or disables single-selection mode for a <see cref="GraphControl"/>.
/// </summary>
public sealed class SingleSelectionHelper
{
  private KeyboardInputModeBinding? customToggleItemSelection;
  private EventRecognizer? previousMultiSelectionRecognizer;

  /// <summary>
  ///   Enables single selection behavior: disables marquee selection, multi-selection by Ctrl-click,
  ///   and Select All, and installs a custom ToggleItemSelection binding that respects single-selection policy.
  /// </summary>
  public void EnableSingleSelection(GraphControl graphControl) {
    var mode = (GraphInputMode) graphControl.InputMode!;

    // Remember the previous recognizer so we can restore it later
    previousMultiSelectionRecognizer = mode.MultiSelectionRecognizer;

    // Disable marquee selection
    mode.MarqueeSelectionInputMode.Enabled = false;

    // Disable multi selection with Ctrl-Click
    mode.MultiSelectionRecognizer = EventRecognizers.Never;

    // Deactivate commands that can lead to multi selection
    mode.AvailableCommands.Remove(GraphCommands.ToggleItemSelection);
    mode.AvailableCommands.Remove(GraphCommands.SelectAll);
    mode.NavigationInputMode.AvailableCommands.Remove(GraphCommands.ExtendSelectionLeft);
    mode.NavigationInputMode.AvailableCommands.Remove(GraphCommands.ExtendSelectionUp);
    mode.NavigationInputMode.AvailableCommands.Remove(GraphCommands.ExtendSelectionDown);
    mode.NavigationInputMode.AvailableCommands.Remove(GraphCommands.ExtendSelectionRight);

    // Add custom binding for toggle item selection that respects single-selection policy
    customToggleItemSelection = mode.KeyboardInputMode.AddCommandBinding(GraphCommands.ToggleItemSelection,
        args => { ToggleItemSelectionExecuted(graphControl, mode, args); }, args => {
          var modelItem = args.Parameter as IModelItem ?? graphControl.CurrentItem;
          args.CanExecute = modelItem != null;
          args.Handled = true;
        });

    // Clear the selection to ensure we start with at most one item selected
    graphControl.Selection.Clear();
  }

  /// <summary>
  ///   Restores the normal multi-selection behavior.
  /// </summary>
  public void DisableSingleSelection(GraphControl graphControl) {
    var mode = (GraphInputMode) graphControl.InputMode!;

    // Restore old settings
    mode.MarqueeSelectionInputMode.Enabled = true;
    if (previousMultiSelectionRecognizer != null) {
      mode.MultiSelectionRecognizer = previousMultiSelectionRecognizer;
    }

    // Re-activate commands
    mode.AvailableCommands.Add(GraphCommands.ToggleItemSelection);
    mode.AvailableCommands.Add(GraphCommands.SelectAll);
    mode.NavigationInputMode.AvailableCommands.Add(GraphCommands.ExtendSelectionLeft);
    mode.NavigationInputMode.AvailableCommands.Add(GraphCommands.ExtendSelectionUp);
    mode.NavigationInputMode.AvailableCommands.Add(GraphCommands.ExtendSelectionDown);
    mode.NavigationInputMode.AvailableCommands.Add(GraphCommands.ExtendSelectionRight);

    // Remove the previously registered custom command binding
    if (customToggleItemSelection != null) {
      customToggleItemSelection.Remove();
      customToggleItemSelection = null;
    }
  }

  private static void ToggleItemSelectionExecuted(
      GraphControl graphControl,
      GraphInputMode mode,
      ExecutedCommandEventArgs args) {
    var modelItem = args.Parameter as IModelItem ?? graphControl.CurrentItem;
    var graph = graphControl.Graph;

    if (modelItem != null && graph.Contains(modelItem) && IsItemSelectable(mode.SelectableItems, modelItem)) {
      if (graphControl.Selection.Contains(modelItem)) {
        // Item is selected — clear the selection
        graphControl.Selection.Clear();
        graphControl.FocusIndicatorManager.UsingKeyboard = true;
      } else {
        // Item is not selected — select it exclusively
        graphControl.Selection.Clear();
        mode.SetSelected(modelItem, true);
        graphControl.FocusIndicatorManager.UsingKeyboard = false;
      }
    }

    args.Handled = true;
  }

  private static bool IsItemSelectable(GraphItemTypes selectableItems, IModelItem item) {
    return item switch {
        INode => (selectableItems & GraphItemTypes.Node) != GraphItemTypes.None,
        IEdge => (selectableItems & GraphItemTypes.Edge) != GraphItemTypes.None,
        ILabel => (selectableItems & GraphItemTypes.Label) != GraphItemTypes.None,
        IPort => (selectableItems & GraphItemTypes.Port) != GraphItemTypes.None,
        IBend => (selectableItems & GraphItemTypes.Bend) != GraphItemTypes.None,
        _ => false
    };
  }
}
