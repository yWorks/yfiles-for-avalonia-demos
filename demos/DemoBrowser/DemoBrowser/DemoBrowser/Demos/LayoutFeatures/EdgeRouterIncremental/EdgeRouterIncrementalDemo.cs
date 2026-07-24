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

using System;
using System.Threading.Tasks;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Layout.Router;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.EdgeRouterIncremental;

[Demo("Edge Router Incremental", "Demos/LayoutFeatures")]
public class EdgeRouterIncrementalDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    // Add a button to run the incremental edge routing
    Toolbar.AddButton("Route Edges", async () => await ApplyIncrementalEdgeRouting());

    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    BuildGraph();

    await graphControl.FitGraphBounds();
  }

  /// <summary>
  /// Routes only the edges tagged "incremental", leaving others unchanged.
  /// </summary>
  private async Task ApplyIncrementalEdgeRouting() {
    var edgeRouterData = new EdgeRouterData<INode, IEdge, ILabel, ILabel>();
    // Configure edge router to only route edges with the 'incremental' tag
    edgeRouterData.Scope.Edges.Predicate = edge => (string?) edge.Tag == "incremental";

    await graphControl.ApplyLayoutAnimated(new EdgeRouter(), TimeSpan.FromMilliseconds(250), edgeRouterData);
  }

  private void BuildGraph() {
    var nodes = new INode[7];
    nodes[0] = graph.CreateNode(new RectD(-270, 30, 40, 40));
    nodes[1] = graph.CreateNode(new RectD(-120, 30, 40, 40));
    nodes[2] = graph.CreateNode(new RectD(-120, 180, 40, 40));
    nodes[3] = graph.CreateNode(new RectD(-220, 180, 40, 40));
    nodes[4] = graph.CreateNode(new RectD(90, 40, 120, 120));
    nodes[5] = graph.CreateNode(new RectD(330, -20, 40, 40));
    nodes[6] = graph.CreateNode(new RectD(330, 180, 40, 40));

    // Edge with existing bends (should remain unchanged by incremental routing)
    var e0 = graph.CreateEdge(nodes[4], nodes[0]);
    graph.AddBend(e0, new PointD(150, -100));
    graph.AddBend(e0, new PointD(-250, -100));

    graph.CreateEdge(nodes[5], nodes[4]);
    graph.CreateEdge(nodes[6], nodes[4]);

    // Highlighted edges that will be re-routed incrementally
    var highlightStyle = DemoStyles.CreateDemoEdgeStyle(Themes.PaletteLightblue.Fill, 3);
    graph.CreateEdge(nodes[4], nodes[1], highlightStyle, "incremental");
    graph.CreateEdge(nodes[4], nodes[3], highlightStyle, "incremental");
    graph.CreateEdge(nodes[4], nodes[2], highlightStyle, "incremental");
  }
}
