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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.GraphCopy;

[Demo("Graph Copy", "Demos/ApplicationFeatures")]
public class GraphCopyDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;
    graphControl.InputMode = new GraphEditorInputMode();

    DemoStyles.InitDemoStyles(graph);
    graph.NodeDefaults.Size = new SizeD(40, 40);
    graph.NodeDefaults.Labels.LayoutParameter =
        new ExteriorNodeLabelModel { Margins = new InsetsD(5) }.CreateParameter(ExteriorNodeLabelModel.Position.Bottom);
    graph.EdgeDefaults.Labels.LayoutParameter =
        new EdgePathLabelModel { Distance = 5, AutoRotation = true }.CreateRatioParameter(0.5, EdgeSides.BelowEdge);

    BuildSampleGraph(graph);

    graph.ApplyLayout(new HierarchicalLayout { MinimumLayerDistance = 35 });
    await graphControl.FitGraphBounds();

    graph.SetUndoEngineEnabled(true);

    InitializeUI();
  }

  private static void BuildSampleGraph(IGraph graph) {
    var group = graph.CreateGroupNode();
    graph.AddLabel(group, "Group");
    var n1 = graph.CreateNode();
    graph.SetParent(n1, group);
    graph.AddLabel(n1, "Node 1");
    var n2 = graph.CreateNode();
    graph.SetParent(n2, group);
    graph.AddLabel(n2, "Node 2");
    var n3 = graph.CreateNode();
    graph.AddLabel(n3, "Node 3");
    var n4 = graph.CreateNode();
    graph.AddLabel(n4, "Node 4");
    var n5 = graph.CreateNode();
    graph.AddLabel(n5, "Node 5");
    graph.CreateEdge(n1, n2);
    graph.CreateEdge(n1, n3);
    graph.CreateEdge(n2, n4);
    graph.CreateEdge(n3, n5);
    graph.CreateEdge(n4, n5);
  }

  private void InitializeUI() {
    if (Sidebar.Container is not Panel sidebarPanel) {
      return;
    }

    // Create a second GraphControl in the sidebar to display the copied subgraph
    var copyGraphControl = new GraphControl {
        Height = 500,
        HorizontalScrollBarPolicy = ScrollBarVisibility.Hidden,
        VerticalScrollBarPolicy = ScrollBarVisibility.Hidden,
        InputMode = new GraphViewerInputMode(),
    };

    DemoStyles.InitDemoStyles(copyGraphControl.Graph);

    var header = new TextBlock {
        Text = "Copy Target (select nodes in main view, then click Copy):",
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(4)
    };
    sidebarPanel.Children.Add(header);
    sidebarPanel.Children.Add(copyGraphControl);

    // Button to copy currently selected items into the copy target graph
    Toolbar.AddButton("Copy Selection", () => {
      if (copyGraphControl == null) {
        return;
      }
      copyGraphControl.Graph.Clear();
      var copier = new GraphCopier();
      copier.Copy(graphControl.Graph, copyGraphControl.Graph, item => {
        var sel = graphControl.Selection;
        if (item is INode n) {
          return sel.Contains(n);
        }
        if (item is IEdge e) {
          return sel.Contains(e);
        }
        if (item is ILabel l) {
          return (l.Owner is INode sn && sel.Contains(sn)) || (l.Owner is IEdge se && sel.Contains(se));
        }
        if (item is IPort p) {
          return p.Owner is INode pn && sel.Contains(pn);
        }
        return false;
      });
      _ = copyGraphControl.FitGraphBounds();
    });

    // Button to clear the copy target graph
    Toolbar.AddButton("Clear Copy", () => { copyGraphControl?.Graph.Clear(); });
  }
}
