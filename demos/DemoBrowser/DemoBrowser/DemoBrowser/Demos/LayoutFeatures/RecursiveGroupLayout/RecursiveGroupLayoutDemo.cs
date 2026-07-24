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
using yWorks.Layout;
using yWorks.Layout.Grouping;
using yWorks.Layout.Hierarchical;
using yWorks.Layout.Organic;
using yWorks.Layout.Radial;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.RecursiveGroupLayout;

[Demo("Recursive Group Layout", "Demos/LayoutFeatures")]
public class RecursiveGroupLayoutDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();
    await graphControl.FitContent();

    var recursiveGroupLayout = new Layout.Grouping.RecursiveGroupLayout {
        // Use hierarchical layout for the top-level hierarchy
        CoreLayout = new HierarchicalLayout()
    };

    var recursiveGroupLayoutData = new RecursiveGroupLayoutData<INode, IEdge, ILabel, ILabel> {
        // Assign a different layout algorithm to each group
        GroupNodeLayouts = {
            MapperFunction = groupNode => (string?) groupNode.Tag switch {
                "Group 1" => new HierarchicalLayout(),
                "Group 2" => new OrganicLayout { DefaultMinimumNodeDistance = 75 },
                "Group 3" => new RadialLayout(),
                "Group 4" => Layout.Grouping.RecursiveGroupLayout.FixContentLayout,
                _ => Layout.Grouping.RecursiveGroupLayout.NonRecursiveLayout
            }
        }
    };

    await graphControl.ApplyLayoutAnimated(recursiveGroupLayout, TimeSpan.FromMilliseconds(500), recursiveGroupLayoutData);
  }

  private void BuildGraph() {
    var nodes = new INode[36];

    // Top-level node
    nodes[0] = graph.CreateNode(new RectD(0, 0, 30, 30));

    // Group 1 (HierarchicalLayout) with 9 children
    var group1 = graph.CreateGroupNode(tag : "Group 1");
    graph.AddLabel(group1, "Group 1");
    nodes[1] = group1;
    for (var i = 2; i <= 10; i++) nodes[i] = graph.CreateNode(group1, new RectD(0, 0, 30, 30));

    // Group 11 (OrganicLayout) with 6 children
    var group2 = graph.CreateGroupNode(tag : "Group 2");
    graph.AddLabel(group2, "Group 2");
    nodes[11] = group2;
    for (var i = 12; i <= 17; i++) nodes[i] = graph.CreateNode(group2, new RectD(0, 0, 30, 30));

    // Group 18 (RadialLayout) with 12 children
    var group3 = graph.CreateGroupNode(tag : "Group 3");
    graph.AddLabel(group3, "Group 3");
    nodes[18] = group3;
    for (var i = 19; i <= 30; i++) nodes[i] = graph.CreateNode(group3, new RectD(0, 0, 30, 30));

    // Group 31 (FixContentLayout) with 4 children having predefined positions
    var group4 = graph.CreateGroupNode(tag : "Group 4");
    graph.AddLabel(group4, "Group 4");
    nodes[31] = group4;
    nodes[32] = graph.CreateNode(group4, new RectD(200, 200, 30, 30));
    nodes[33] = graph.CreateNode(group4, new RectD(300, 200, 30, 30));
    nodes[34] = graph.CreateNode(group4, new RectD(250, 250, 30, 30));
    nodes[35] = graph.CreateNode(group4, new RectD(300, 300, 30, 30));

    foreach (var (src, tgt) in EdgeData) graph.CreateEdge(nodes[src], nodes[tgt]);
  }

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (0, 2), (2, 3), (2, 4), (3, 5), (12, 14), (19, 20), (19, 21), (12, 13), (12, 15), (12, 16), (4, 6), (6, 7),
      (6, 8), (12, 17), (13, 17), (14, 15), (16, 14), (8, 9), (7, 10), (19, 23), (19, 26), (19, 24), (19, 27), (19, 29),
      (19, 22), (19, 30), (19, 25), (19, 28), (10, 27), (9, 16), (17, 16), (0, 32), (32, 33), (33, 35), (35, 34)
  ];
}
