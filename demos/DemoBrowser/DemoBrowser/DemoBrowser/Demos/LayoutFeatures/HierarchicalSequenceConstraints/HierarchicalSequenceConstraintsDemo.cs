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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalSequenceConstraints;

[Demo("Hierarchical Sequence Constraints", "Demos/LayoutFeatures")]
public class HierarchicalSequenceConstraintsDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    Toolbar.AddToggleButton("Apply Sequence Constraints", async pressed => await ApplyLayout(pressed, true), true);

    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    BuildGraph();

    await ApplyLayout(true, false);
  }

  private async Task ApplyLayout(bool applySequenceConstraints, bool animated) {
    if (animated) {
      await graphControl.ApplyLayoutAnimated(
          new HierarchicalLayout(),
          TimeSpan.FromMilliseconds(500),
          applySequenceConstraints ? CreateLayoutData() : null);
    } else {
      graphControl.Graph.ApplyLayout(new HierarchicalLayout(), applySequenceConstraints ? CreateLayoutData() : null);
      await graphControl.FitGraphBounds();
    }
  }

  private LayoutData<INode, IEdge, ILabel, ILabel> CreateLayoutData() {
    var layoutData = new HierarchicalLayoutData<INode, IEdge, IModelItem, ILabel, ILabel>();

    // Place nodes tagged "leading" at the head (leftmost position) of their layer
    foreach (var node in graph.Nodes) {
      if ("leading".Equals(node.Tag)) layoutData.SequenceConstraints.PlaceAtHead(node);
    }

    return layoutData;
  }

  private void BuildGraph() {
    var nodes = new INode[12];
    for (var i = 0; i < nodes.Length; i++) {
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30), tag: i);
      graph.AddLabel(nodes[i], i.ToString());
    }
    foreach (var i in new[] {2, 6, 11}) {
      nodes[i].Tag = "leading";
      graph.SetStyle(nodes[i], DemoStyles.CreateDemoNodeStyle(Themes.PaletteBlue));
      graph.SetStyle(nodes[i].Labels.First(), DemoStyles.CreateDemoNodeLabelStyle(Themes.PaletteBlue));
    }

    foreach (var (src, tgt) in EdgeData) {
      graph.CreateEdge(nodes[src], nodes[tgt]);
    }
  }

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (0, 1), (0, 2), (0, 3), (1, 4), (1, 6), (0, 4), (4, 5), (2, 7), (2, 8), (3, 9), (8, 10), (4, 11), (6, 10)
  ];
}
