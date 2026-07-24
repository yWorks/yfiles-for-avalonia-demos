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
using System.Linq;
using System.Threading.Tasks;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Layout;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalConstraints;

[Demo("Hierarchical Constraints", "Demos/LayoutFeatures")]
public class HierarchicalConstraintsDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    // Toggle button to switch constraints on/off
    Toolbar.AddToggleButton("Apply Constraints", async pressed => await ApplyLayout(pressed, true), true);

    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    BuildGraph();

    await ApplyLayout(true, false);
  }

  private async Task ApplyLayout(bool applyConstraints, bool animated) {
    if (animated) {
      await graphControl.ApplyLayoutAnimated(
          new HierarchicalLayout(),
          TimeSpan.FromMilliseconds(500),
          applyConstraints ? CreateLayoutData() : null);
    } else {
      graphControl.Graph.ApplyLayout( new HierarchicalLayout(), applyConstraints ? CreateLayoutData() : null);
      await graphControl.FitGraphBounds();
    }
  }

  private LayoutData<INode, IEdge, ILabel, ILabel> CreateLayoutData() {
    // Get the nodes for which we want to define constraints
    var node4 = graph.Nodes.First(n => n.Tag is 4);
    var node5 = graph.Nodes.First(n => n.Tag is 5);

    var layoutData = new HierarchicalLayoutData<INode, IEdge, IModelItem, ILabel, ILabel>();

    // Sequence constraint: Node 5 must follow Node 4 in layout order
    layoutData.SequenceConstraints.PlaceInOrder(node4, node5);

    // Layer constraint: Node 4 and Node 5 must be placed in the same layer
    layoutData.LayerConstraints.PlaceInSameLayer(node4, node5);

    return layoutData;
  }

  private void BuildGraph() {
    var nodes = new INode[12];

    // Create nodes with integer tags
    for (var i = 0; i < nodes.Length; i++) {
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30), tag: i);
      graph.AddLabel(nodes[i], i.ToString());
    }

    // Highlight node 5
    graph.SetStyle(nodes[5], DemoStyles.CreateDemoNodeStyle(Themes.PaletteBlue));
    graph.SetStyle(nodes[5].Labels.First(), DemoStyles.CreateDemoNodeLabelStyle(Themes.PaletteBlue));

    // Do not use a tag for node 11
    nodes[11].Tag = null;

    foreach (var (src, tgt) in EdgeData) {
      graph.CreateEdge(nodes[src], nodes[tgt]);
    }
  }

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (0, 1), (0, 2), (0, 3), (1, 4), (1, 6), (0, 4), (4, 5), (2, 7), (2, 8), (3, 9), (8, 10), (4, 11), (6, 10)
  ];
}
