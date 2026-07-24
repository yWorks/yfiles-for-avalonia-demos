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
using yWorks.Layout.Organic;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrganicSubstructures;

[Demo("Organic Substructures", "Demos/LayoutFeatures")]
public class OrganicSubstructuresDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();
    await graphControl.FitContent();

    // Configure the organic layout with specific substructure styles
    var layout = new OrganicLayout {
        // Arrange cycles in a circular layout
        CycleSubstructureStyle = CycleSubstructureStyle.Circular,
        // Arrange star centers with spokes radiating outward
        StarSubstructureStyle = StarSubstructureStyle.Radial,
        // Arrange chains in a rectangular (grid-like) pattern
        ChainSubstructureStyle = ChainSubstructureStyle.Rectangular
    };

    await graphControl.ApplyLayoutAnimated(layout, TimeSpan.FromMilliseconds(500),
        new OrganicLayoutData<INode, IEdge, ILabel, ILabel>());
  }

  private void BuildGraph() {
    var nodes = new INode[37];
    for (var i = 0; i < 37; i++) nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30));

    // Cycle substructure: nodes 0-9 form a 10-node cycle
    // Path: 3→4→5→6→7→0→8→1→9→2→3
    graph.CreateEdge(nodes[3], nodes[4]);
    graph.CreateEdge(nodes[4], nodes[5]);
    graph.CreateEdge(nodes[5], nodes[6]);
    graph.CreateEdge(nodes[6], nodes[7]);
    graph.CreateEdge(nodes[7], nodes[0]);
    graph.CreateEdge(nodes[0], nodes[8]);
    graph.CreateEdge(nodes[8], nodes[1]);
    graph.CreateEdge(nodes[1], nodes[9]);
    graph.CreateEdge(nodes[9], nodes[2]);
    graph.CreateEdge(nodes[2], nodes[3]);

    // Star substructure: node 20 as hub with many spokes
    for (var i = 10; i <= 29; i++)
      if (i != 20)
        graph.CreateEdge(nodes[20], nodes[i]);

    // Chain substructure: 30→31→32→33→34→35→36
    graph.CreateEdge(nodes[30], nodes[31]);
    graph.CreateEdge(nodes[31], nodes[32]);
    graph.CreateEdge(nodes[32], nodes[33]);
    graph.CreateEdge(nodes[33], nodes[34]);
    graph.CreateEdge(nodes[34], nodes[35]);
    graph.CreateEdge(nodes[35], nodes[36]);

    // Connections linking substructures
    graph.CreateEdge(nodes[30], nodes[3]);
    graph.CreateEdge(nodes[30], nodes[27]);
  }
}
