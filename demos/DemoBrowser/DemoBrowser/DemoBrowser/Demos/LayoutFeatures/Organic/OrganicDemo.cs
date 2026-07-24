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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.Organic;

[Demo("Organic Layout", "Demos/LayoutFeatures")]
public class OrganicDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    var layout = new OrganicLayout {
        // Produce the same result on each run
        Deterministic = true,
        // Increase the preferred lengths of edges
        DefaultPreferredEdgeLength = 100,
        // Control node spacing (range: 0 - 1)
        CompactnessFactor = 0.9,
        // Determine how node clusters are formed
        ClusteringPolicy = ClusteringPolicy.EdgeBetweenness,
        // Disallow nodes from overlapping
        AllowNodeOverlaps = false,
        // Set the minimum distance between nodes
        DefaultMinimumNodeDistance = 10,
        // Prevent nodes and edges from overlapping
        AvoidNodeEdgeOverlap = true,
        // Constrain the result to be wider than tall (aspect ratio 10:1)
        ShapeConstraint = ShapeConstraint.CreateAspectRatioConstraint(10)
    };

    await graphControl.ApplyLayoutAnimated(layout, TimeSpan.Zero);
  }

  private void BuildGraph() {
    // Create a graph with four star-shaped clusters interconnected
    var nodes = new INode[40];
    for (var i = 0; i < 40; i++) nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30));

    // Cluster 1: hub = 0, spokes = 1-9
    for (var i = 1; i <= 9; i++) graph.CreateEdge(nodes[0], nodes[i]);

    // Cluster 2: hub = 10, spokes = 11-19
    for (var i = 11; i <= 19; i++) graph.CreateEdge(nodes[10], nodes[i]);

    // Cluster 3: hub = 20, spokes = 21-29
    for (var i = 21; i <= 29; i++) graph.CreateEdge(nodes[20], nodes[i]);

    // Cluster 4: hub = 30, spokes = 31-39
    for (var i = 31; i <= 39; i++) graph.CreateEdge(nodes[30], nodes[i]);

    // Inter-cluster connections
    graph.CreateEdge(nodes[0], nodes[10]);
    graph.CreateEdge(nodes[10], nodes[20]);
    graph.CreateEdge(nodes[20], nodes[30]);
    graph.CreateEdge(nodes[0], nodes[30]);
    graph.CreateEdge(nodes[5], nodes[15]);
    graph.CreateEdge(nodes[15], nodes[25]);
    graph.CreateEdge(nodes[25], nodes[35]);
  }
}
