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

using System.Threading.Tasks;
using Avalonia.Controls;
using yWorks.Controls.Input;
using yWorks.Graph;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ContextMenu;

[Demo("Context Menu", "Demos/Input")]
public class ContextMenuDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graphControl.Graph);

    var inputMode = new GraphEditorInputMode();
    graphControl.InputMode = inputMode;

    // Populate context menu based on the selection state
    inputMode.PopulateItemContextMenu += (sender, args) => {
      if (args.Handled) {
        return;
      }

      var menu = args.Menu;

      if (graphControl.Selection.Nodes.Count > 0) {
        // Node context menu
        var cutItem = new MenuItem { Header = "Cut" };
        cutItem.Click += (_, _) => inputMode.Cut();
        menu.Items.Add(cutItem);

        var copyItem = new MenuItem { Header = "Copy" };
        copyItem.Click += (_, _) => inputMode.Copy();
        menu.Items.Add(copyItem);

        var deleteItem = new MenuItem { Header = "Delete" };
        deleteItem.Click += (_, _) => inputMode.DeleteSelection();
        menu.Items.Add(deleteItem);
      } else {
        // Background context menu
        var selectAllItem = new MenuItem { Header = "Select All" };
        selectAllItem.Click += (_, _) => inputMode.SelectAll();
        menu.Items.Add(selectAllItem);

        var pasteItem = new MenuItem { Header = "Paste", IsEnabled = !graphControl.Clipboard.IsEmpty };
        pasteItem.Click += (_, _) => inputMode.PasteAtLocation(args.QueryLocation);
        menu.Items.Add(pasteItem);
      }

      args.ShowMenu = true;
      args.Handled = true;
    };

    // Build a small sample graph
    BuildGraph(graphControl.Graph);

    await graphControl.ApplyLayoutAnimated(new HierarchicalLayout());
  }

  private static void BuildGraph(IGraph graph) {
    var n0 = graph.CreateNode();
    graph.AddLabel(n0, "Node 0");
    var n1 = graph.CreateNode();
    graph.AddLabel(n1, "Node 1");
    var n2 = graph.CreateNode();
    graph.AddLabel(n2, "Node 2");

    graph.CreateEdge(n0, n1);
    graph.CreateEdge(n0, n2);
    graph.CreateEdge(n1, n2);
    graph.CreateEdge(n2, n1);
  }
}
