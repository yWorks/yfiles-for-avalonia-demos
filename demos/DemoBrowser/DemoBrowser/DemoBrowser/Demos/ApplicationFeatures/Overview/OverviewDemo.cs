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
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.Overview;

[Demo("Overview Component", "Demos/ApplicationFeatures")]
public class OverviewDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;
    graphControl.InputMode = new GraphEditorInputMode();

    DemoStyles.InitDemoStyles(graph);
    graph.NodeDefaults.Size = new SizeD(40, 40);

    // Build sample graph
    BuildSampleGraph(graph);

    graph.ApplyLayout(new HierarchicalLayout { MinimumLayerDistance = 35 });
    await graphControl.FitGraphBounds();

    // Add corner nodes outside the visible area (to demonstrate the viewport indicator)
    graph.CreateNode(new PointD(-1000, -1000));
    graph.CreateNode(new PointD(1000, -1000));
    graph.CreateNode(new PointD(-1000, 1000));
    graph.CreateNode(new PointD(1000, 1000));
    graphControl.UpdateContentBounds();

    graph.SetUndoEngineEnabled(true);

    // Add the overview control to the sidebar
    InitializeUI();
  }

  private static void BuildSampleGraph(IGraph graph) {
    var n0 = graph.CreateNode();
    graph.AddLabel(n0, "Node 1");
    var n1 = graph.CreateNode();
    graph.AddLabel(n1, "Node 2");
    var n2 = graph.CreateNode();
    graph.AddLabel(n2, "Node 3");
    var n3 = graph.CreateNode();
    graph.AddLabel(n3, "Node 4");
    var n4 = graph.CreateNode();
    graph.AddLabel(n4, "Node 5");
    var n5 = graph.CreateNode();
    graph.AddLabel(n5, "Node 6");
    var n6 = graph.CreateNode();
    graph.AddLabel(n6, "Node 7");
    var n7 = graph.CreateNode();
    graph.AddLabel(n7, "Node 8");

    graph.CreateEdge(n0, n1);
    graph.CreateEdge(n1, n2);
    graph.CreateEdge(n2, n3);
    graph.CreateEdge(n3, n4);
    graph.CreateEdge(n4, n5);
    graph.CreateEdge(n0, n5);
    graph.CreateEdge(n1, n4);
    graph.CreateEdge(n2, n6);
    graph.CreateEdge(n3, n7);
    graph.CreateEdge(n6, n7);
  }

  private void InitializeUI() {
    if (Sidebar.Container is not Panel sidebarPanel) return;

    var header = new TextBlock {
        Text = "Graph Overview", FontWeight = FontWeight.Bold, Margin = new Thickness(8, 8, 8, 4)
    };
    sidebarPanel.Children.Add(header);

    // Add the GraphOverviewControl that shows the whole graph with a viewport indicator
    var overviewControl = new GraphOverviewControl {
        GraphControl = graphControl, Height = 200, Margin = new Thickness(8)
    };
    sidebarPanel.Children.Add(overviewControl);
  }
}
