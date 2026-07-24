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
using yWorks.Layout.Tree;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.TreeNodePlacers;

[Demo("Tree Node Placers", "Demos/LayoutFeatures")]
public class TreeNodePlacersDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();
    await graphControl.FitContent();

    var treeLayoutData = new TreeLayoutData<INode, IEdge, ILabel, ILabel> {
        // Assign a subtree placer depending on the number stored in the node's tag
        SubtreePlacers = {
            MapperFunction = node => (int?) node.Tag switch {
                1 =>
                    // Place child nodes with the same depth in the tree in the same horizontal layer
                    new LevelAlignedSubtreePlacer(),
                2 =>
                    // Place child nodes left and right of a single vertical bus
                    new LeftRightSubtreePlacer(),
                6 =>
                    // Places child nodes in two horizontal lines
                    new DoubleLayerSubtreePlacer(),
                _ => null
            }
        }
    };

    await graphControl.ApplyLayoutAnimated(new TreeLayout(), TimeSpan.FromMilliseconds(500), treeLayoutData);
  }

  private void BuildGraph() {
    var highlightNodeStyle = DemoStyles.CreateDemoNodeStyle(Themes.PaletteBlue);
    var highlightLabelStyle = DemoStyles.CreateDemoNodeLabelStyle(Themes.PaletteBlue);

    var nodes = new INode[24];

    // Node 0: root
    nodes[0] = graph.CreateNode(new RectD(0, 0, 30, 30), tag : 0);
    graph.AddLabel(nodes[0], "0");

    // Node 1: LevelAlignedSubtreePlacer (highlighted)
    nodes[1] = graph.CreateNode(new RectD(0, 0, 30, 30), tag : 1, style: highlightNodeStyle);
    graph.AddLabel(nodes[1], "1", style: highlightLabelStyle);

    // Node 2: LeftRightSubtreePlacer (highlighted)
    nodes[2] = graph.CreateNode(new RectD(0, 0, 30, 30), tag : 2, style: highlightNodeStyle);
    graph.AddLabel(nodes[2], "2", style: highlightLabelStyle);

    // Nodes 3-5: children of node 1
    for (var i = 3; i <= 5; i++) {
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30), tag : i);
      graph.AddLabel(nodes[i], i.ToString());
    }

    // Node 6: DoubleLayerSubtreePlacer (highlighted, child of node 1)
    nodes[6] = graph.CreateNode(new RectD(0, 0, 30, 30), tag : 6, style: highlightNodeStyle);
    graph.AddLabel(nodes[6], "6", style: highlightLabelStyle);

    // Nodes 7-9: more children of node 1
    for (var i = 7; i <= 9; i++) {
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30), tag : i);
      graph.AddLabel(nodes[i], i.ToString());
    }

    // Nodes 10-16: children of node 6
    for (var i = 10; i <= 16; i++) {
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30), tag : i);
      graph.AddLabel(nodes[i], i.ToString());
    }

    // Nodes 17-23: children of node 2
    // Nodes 19, 20 have tag=14 per the sample data
    for (var i = 17; i <= 23; i++) {
      var tag = (i == 19 || i == 20) ? 14 : i;
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30), tag : tag);
      graph.AddLabel(nodes[i], i.ToString());
    }

    foreach (var (src, tgt) in EdgeData) graph.CreateEdge(nodes[src], nodes[tgt]);
  }

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (0, 1), (0, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7), (1, 8), (1, 9), (6, 10), (6, 11), (6, 12), (6, 13),
      (6, 14), (6, 15), (6, 16), (2, 17), (2, 18), (2, 19), (2, 20), (2, 21), (2, 22), (2, 23)
  ];
}
