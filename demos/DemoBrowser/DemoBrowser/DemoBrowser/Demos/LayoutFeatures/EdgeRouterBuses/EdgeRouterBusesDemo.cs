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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.EdgeRouterBuses;

[Demo("Edge Router Buses", "Demos/LayoutFeatures")]
public class EdgeRouterBusesDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    // Initialize layout data and configure a bus with all edges
    var edgeRouterData = new EdgeRouterData<INode, IEdge, ILabel, ILabel>();

    // Configure a bus with automatic backbone computation, assign all edges to it
    var bus = edgeRouterData.Buses.Add(new BusDescriptor());
    bus.Source = graph.Edges;

    // Apply the configured edge routing
    await graphControl.ApplyLayoutAnimated(new EdgeRouter(), TimeSpan.Zero, edgeRouterData);

    await graphControl.FitGraphBounds();
  }

  private void BuildGraph() {
    var nodes = new INode[9];
    foreach (var (id, x, y, w, h) in NodeData) nodes[id] = graph.CreateNode(new RectD(x, y, w, h));

    foreach (var (src, tgt) in EdgeData) graph.CreateEdge(nodes[src], nodes[tgt]);
  }

  private static readonly (int Id, double X, double Y, double W, double H)[] NodeData = [
      (0, -125, -143.93, 50, 50), (1, -264.77, -243.45, 50, 50), (2, -238.77, -337.45, 50, 50),
      (3, -320.77, -405.45, 50, 50), (4, 110.23, -449.45, 50, 50), (5, 323.23, -449.45, 50, 50),
      (6, 110.23, -243.45, 50, 50), (7, 212.23, -346.45, 50, 50), (8, 323.23, -243.45, 50, 50)
  ];

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (0, 4), (0, 5), (0, 6), (0, 7), (0, 8), (0, 1), (0, 2), (0, 3)
  ];
}
