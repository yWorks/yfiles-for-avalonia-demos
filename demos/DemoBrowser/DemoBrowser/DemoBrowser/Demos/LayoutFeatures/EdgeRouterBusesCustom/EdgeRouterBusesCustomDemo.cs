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
using System.Collections.Generic;
using System.Threading.Tasks;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Layout.Router;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.EdgeRouterBusesCustom;

[Demo("Edge Router Buses Custom", "Demos/LayoutFeatures")]
public class EdgeRouterBusesCustomDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    // Initialize layout data for the edge router algorithm
    var edgeRouterData = new EdgeRouterData<INode, IEdge, ILabel, ILabel>();

    // Prepare the bus descriptor for custom backbone points
    var customBusDescriptor = new BusDescriptor();

    // Add the bus to layout data, assign all edges to it
    var bus = edgeRouterData.Buses.Add(customBusDescriptor);
    bus.Source = graph.Edges;

    // Create a custom backbone path for the bus
    var backbonePoints = CreateBackbonePath();

    // Assign backbone points to the bus descriptor
    customBusDescriptor.BusPoints = backbonePoints.ToArray();

    // Apply the configured edge router layout
    await graphControl.ApplyLayoutAnimated(new EdgeRouter(), TimeSpan.Zero, edgeRouterData);

    await graphControl.FitGraphBounds();
  }

  /// <summary>
  /// Creates a custom backbone path for the bus based on the bounding box of all nodes.
  /// </summary>
  private List<PointD> CreateBackbonePath() {
    // Calculate bounding box of all graph nodes
    var bounds = GetBoundingBox();

    // Constants for the backbone layout
    const double inset = 100;
    const double rowHeight = 50;
    const double nodeRowDistance = 70;
    var backboneLeftX = bounds.GetTopLeft().X - inset;

    var backbone = new List<PointD>();

    // Start left, go down to where the first backbone row should start
    backbone.Add(new PointD(backboneLeftX, bounds.GetTopLeft().Y - inset));
    var backboneFirstRowY = bounds.GetTopLeft().Y + rowHeight + nodeRowDistance * 0.5;
    backbone.Add(new PointD(backboneLeftX, backboneFirstRowY));

    // Go right and back again, creating the first row
    backbone.Add(new PointD(bounds.GetTopRight().X + inset, backboneFirstRowY));
    backbone.Add(new PointD(backboneLeftX, backboneFirstRowY));

    // Go down to the second row
    var backboneSecondRowY = backboneFirstRowY + nodeRowDistance + rowHeight;
    backbone.Add(new PointD(backboneLeftX, backboneSecondRowY));

    // Go right and back again, creating the second backbone row
    backbone.Add(new PointD(bounds.GetTopRight().X + inset, backboneSecondRowY));
    backbone.Add(new PointD(backboneLeftX, backboneSecondRowY));

    // Go down, prolonging the left vertical backbone a bit
    backbone.Add(new PointD(backboneLeftX, bounds.GetBottomLeft().Y + inset));

    return backbone;
  }

  /// <summary>
  /// Returns the bounding box encompassing all nodes.
  /// </summary>
  private RectD GetBoundingBox() {
    var nodeBounds = RectD.Empty;
    foreach (var node in graph.Nodes) nodeBounds = RectD.Add(nodeBounds, node.Layout.ToRectD());
    return nodeBounds;
  }

  private void BuildGraph() {
    var nodes = new INode[12];
    foreach (var (id, x, y, w, h) in NodeData) nodes[id] = graph.CreateNode(new RectD(x, y, w, h));

    foreach (var (src, tgt) in EdgeData) graph.CreateEdge(nodes[src], nodes[tgt]);
  }

  private static readonly (int Id, double X, double Y, double W, double H)[] NodeData = [
      (0, -290.6125, 200, 50, 50), (1, 226.95, 200, 50, 50), (2, 142.375, 80, 50, 50), (3, -37.075, 80, 50, 50),
      (4, -375.125, 80, 50, 50), (5, -206.1, 80, 50, 50), (6, -124.25, 320, 50, 50), (7, 20, 320, 50, 50),
      (8, -52.125, 320, 50, 50), (9, 142.375, 320, 50, 50), (10, -196.85, 200, 326.7, 50), (11, 142.375, 200, 50, 50)
  ];

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (0, 1), (0, 2), (0, 3), (0, 4), (0, 5), (0, 6), (0, 7), (0, 8), (0, 8), (0, 9), (0, 10), (0, 11)
  ];
}
