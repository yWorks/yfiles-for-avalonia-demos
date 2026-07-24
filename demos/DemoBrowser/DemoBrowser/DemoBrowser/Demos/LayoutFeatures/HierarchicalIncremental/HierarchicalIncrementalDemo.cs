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
using Avalonia.Media;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalIncremental;

[Demo("Hierarchical Incremental", "Demos/LayoutFeatures")]
public class HierarchicalIncrementalDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    await graphControl.FitGraphBounds();

    // Button to run incremental hierarchical layout
    Toolbar.AddButton("Run Incremental Layout", async () => { await ApplyIncrementalHierarchicalLayout(); });
    Toolbar.AddButton("Reset Graph", () => { graph.Clear(); BuildGraph(); });
  }

  private async Task ApplyIncrementalHierarchicalLayout() {
    // Only include nodes with the 'includeInLayout' tag
    var layoutData = new HierarchicalLayoutData<INode, IEdge, IModelItem, ILabel, ILabel> {
        IncrementalNodes = { Predicate = node => (string?) node.Tag == "includeInLayout" }
    };

    // Enable fromSketchMode to preserve positions of non-incremental nodes
    var layout = new HierarchicalLayout { FromSketchMode = true };

    await graphControl.ApplyLayoutAnimated(layout, TimeSpan.FromMilliseconds(500), layoutData);
  }

  private void BuildGraph() {
    var nodes = new INode[10];

    // Nodes 0-5: static (no tag), pre-positioned
    nodes[0] = graph.CreateNode(new RectD(100, 0, 30, 30));
    nodes[1] = graph.CreateNode(new RectD(40, 75, 30, 30));
    nodes[2] = graph.CreateNode(new RectD(100, 75, 30, 30));
    nodes[3] = graph.CreateNode(new RectD(70, 150, 30, 30));
    nodes[4] = graph.CreateNode(new RectD(10, 150, 30, 30));
    nodes[5] = graph.CreateNode(new RectD(100, 225, 30, 30));

    // Nodes 6-9: incremental (tagged), pre-positioned in a cluster to the right
    var highlightStyle = new ShapeNodeStyle {
        Brush = Themes.PaletteBlue.Fill, Pen = new Pen(Themes.PaletteBlue.Stroke).ToImmutable()
    };
    nodes[6] = graph.CreateNode(new RectD(207, 68.5, 30, 30), highlightStyle, "includeInLayout");
    nodes[7] = graph.CreateNode(new RectD(245, 156.5, 30, 30), highlightStyle, "includeInLayout");
    nodes[8] = graph.CreateNode(new RectD(289, 126.5, 30, 30), highlightStyle, "includeInLayout");
    nodes[9] = graph.CreateNode(new RectD(278, 61.5, 30, 30), highlightStyle, "includeInLayout");

    // Static subgraph edges (with pre-existing bends)
    var e0 = graph.CreateEdge(nodes[0], nodes[1]);
    graph.AddBend(e0, new PointD(105, 40));
    graph.AddBend(e0, new PointD(55, 60));

    graph.CreateEdge(nodes[0], nodes[2]);

    var e2 = graph.CreateEdge(nodes[1], nodes[4]);
    graph.AddBend(e2, new PointD(47.5, 115));
    graph.AddBend(e2, new PointD(25, 135));

    var e3 = graph.CreateEdge(nodes[1], nodes[3]);
    graph.AddBend(e3, new PointD(62.5, 115));
    graph.AddBend(e3, new PointD(85, 135));

    graph.CreateEdge(nodes[2], nodes[5]);

    var e5 = graph.CreateEdge(nodes[0], nodes[5]);
    graph.AddBend(e5, new PointD(125, 40));
    graph.AddBend(e5, new PointD(145, 75));
    graph.AddBend(e5, new PointD(145, 165));
    graph.AddBend(e5, new PointD(125, 210));

    var e6 = graph.CreateEdge(nodes[3], nodes[5]);
    graph.AddBend(e6, new PointD(85, 190));
    graph.AddBend(e6, new PointD(105, 210));

    // Incremental cluster edges + cross-connections
    graph.CreateEdge(nodes[8], nodes[6]);
    graph.CreateEdge(nodes[7], nodes[9]);
    graph.CreateEdge(nodes[6], nodes[3]);
    graph.CreateEdge(nodes[6], nodes[5]);
    graph.CreateEdge(nodes[2], nodes[7]);
    graph.CreateEdge(nodes[2], nodes[8]);
    graph.CreateEdge(nodes[9], nodes[5]);
  }
}
