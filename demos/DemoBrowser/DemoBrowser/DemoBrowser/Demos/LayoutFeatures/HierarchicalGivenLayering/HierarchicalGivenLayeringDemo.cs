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
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalGivenLayering;

[Demo("Hierarchical Given Layering", "Demos/LayoutFeatures")]
public class HierarchicalGivenLayeringDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    await ApplyHierarchicalLayoutWithLayering();

    Toolbar.AddToggleButton("Custom Layering", async pressed => {
      if (pressed)
        await ApplyHierarchicalLayoutWithLayering();
      else
        await graphControl.ApplyLayoutAnimated(new HierarchicalLayout(), TimeSpan.FromMilliseconds(500));
    }, true);
  }

  private async Task ApplyHierarchicalLayoutWithLayering() {
    var layoutData = new HierarchicalLayoutData<INode, IEdge, IModelItem, ILabel, ILabel> {
        // Use node tag as the layer index
        GivenLayersIndices = { MapperFunction = node => node.Tag is int layerIdx ? layerIdx : 0 }
    };

    var layout = new HierarchicalLayout {
        // Apply the user-defined layering strategy
        FromScratchLayeringStrategy = LayeringStrategy.UserDefined
    };

    await graphControl.ApplyLayoutAnimated(layout, TimeSpan.FromMilliseconds(500), layoutData);
  }

  private void BuildGraph() {
    // Node data: (layerIndex, label)
    var nodeData =
        new (int Layer, string Label)[] { (0, "0"), (1, "1"), (2, "2"), (1, "1"), (2, "2"), (3, "3"), (2, "2") };

    var nodes = new INode[7];
    for (var i = 0; i < 7; i++) {
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30), null, nodeData[i].Layer);
      graph.AddLabel(nodes[i], nodeData[i].Label);
    }

    graph.CreateEdge(nodes[0], nodes[1]);
    graph.CreateEdge(nodes[0], nodes[2]);
    graph.CreateEdge(nodes[3], nodes[0]);
    graph.CreateEdge(nodes[1], nodes[4]);
    graph.CreateEdge(nodes[5], nodes[1]);
    graph.CreateEdge(nodes[0], nodes[4]);
    graph.CreateEdge(nodes[4], nodes[6]);
  }
}
