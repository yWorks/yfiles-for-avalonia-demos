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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalEdgeGrouping;

[Demo("Hierarchical Edge Grouping", "Demos/LayoutFeatures")]
public class HierarchicalEdgeGroupingDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    Toolbar.AddToggleButton("Apply Edge Grouping", async pressed => await ApplyLayout(pressed, true), true);

    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    BuildGraph();

    await ApplyLayout(true, false);
  }

  private async Task ApplyLayout(bool applyEdgeGrouping, bool animated) {
    if (animated) {
      await graphControl.ApplyLayoutAnimated(new HierarchicalLayout(), TimeSpan.FromMilliseconds(500),
          applyEdgeGrouping ? CreateLayoutData() : null);
    }  else {
      graphControl.Graph.ApplyLayout(new HierarchicalLayout(), applyEdgeGrouping ? CreateLayoutData() : null);
      await graphControl.FitGraphBounds();
    }
  }

  private LayoutData<INode, IEdge, ILabel, ILabel> CreateLayoutData() {
    return new HierarchicalLayoutData<INode, IEdge, IModelItem, ILabel, ILabel> {
        // Group edges at their source side if they start from node with tag 0
        SourceGroupIds = { MapperFunction = edge => edge.GetSourceNode()?.Tag is 0 ? "edgesFromNode0" : null },
        // Group edges at their target side if they end at node with tag 5
        TargetGroupIds = { MapperFunction = edge => edge.GetTargetNode()?.Tag is 5 ? "edgesToNode5" : null }
    };
  }

  private void BuildGraph() {
    var nodes = new INode[6];
    for (var i = 0; i < nodes.Length; i++) {
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30), tag: i);
      graph.AddLabel(nodes[i], i.ToString());
    }
    for (int i = 0; i < nodes.Length; i += 5) {
      graph.SetStyle(nodes[i], DemoStyles.CreateDemoNodeStyle(Themes.PaletteBlue));
      graph.SetStyle(nodes[i].Labels.First(), DemoStyles.CreateDemoNodeLabelStyle(Themes.PaletteBlue));
    }

    graph.CreateEdge(nodes[0], nodes[1]);
    graph.CreateEdge(nodes[0], nodes[2]);
    graph.CreateEdge(nodes[0], nodes[3]);
    graph.CreateEdge(nodes[0], nodes[4]);
    graph.CreateEdge(nodes[1], nodes[5]);
    graph.CreateEdge(nodes[2], nodes[5]);
    graph.CreateEdge(nodes[3], nodes[5]);
    graph.CreateEdge(nodes[4], nodes[5]);
  }
}
