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
using Avalonia.Media;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.Layout;
using yWorks.Layout.Router;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.EdgeRouterFeature;

[Demo("Edge Router", "Demos/LayoutFeatures")]
public class EdgeRouterFeatureDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    // Initialize the Edge Router algorithm
    var edgeRouter = new EdgeRouter {
        DefaultEdgeDescriptor = {
            MinimumEdgeDistance = 5, MinimumFirstSegmentLength = 15, MinimumLastSegmentLength = 15
        },
        MinimumNodeToEdgeDistance = 5,
        // Make the router aware of fixed labels
        EdgeLabelPlacement = EdgeRouterEdgeLabelPlacement.ConsiderUnaffectedEdgeLabels,
        // Edge routes on a grid with spacing of 10 pixels
        GridSpacing = 10,
        StopDuration = TimeSpan.FromSeconds(5)
    };

    // Configure default (orthogonal) routing style
    var defaultDescriptor = edgeRouter.DefaultEdgeDescriptor;
    defaultDescriptor.RoutingStyle = RoutingStyle.Orthogonal;

    // Configure octilinear routing style as a copy of the default
    var octilinearDescriptor = defaultDescriptor.CreateCopy();
    octilinearDescriptor.RoutingStyle = RoutingStyle.Octilinear;

    // Create the layout data for the edge routing algorithm
    var edgeRouterData = new EdgeRouterData<INode, IEdge, ILabel, ILabel>();

    // Do not route edges with "skipEdgeRouting" tag
    edgeRouterData.Scope.Edges.Predicate = edge => (string?) edge.Tag != "skipEdgeRouting";

    // Use octilinear routing for edges tagged 'octilinear', and default for the rest
    edgeRouterData.EdgeDescriptors.MapperFunction = edge =>
        (string?) edge.Tag == "octilinear" ? octilinearDescriptor : defaultDescriptor;

    // Group edges tagged 'groupAtTarget' by giving them the same target group ID
    edgeRouterData.TargetGroupIds.MapperFunction = edge => (string?) edge.Tag == "groupAtTarget" ? "goldenGroup" : null;

    // Define port candidates for edges at nodes 5 and 7 (left or right side only)
    edgeRouterData.Ports.SourcePortCandidates.MapperFunction = edge => {
      var srcTag = edge.GetSourceNode()?.Tag is int t ? t : -1;
      return (srcTag == 5 || srcTag == 7)
          ? new EdgePortCandidates().AddFreeCandidate(PortSides.Right).AddFreeCandidate(PortSides.Left)
          : null;
    };
    edgeRouterData.Ports.TargetPortCandidates.MapperFunction = edge => {
      var tgtTag = edge.GetTargetNode()?.Tag is int t ? t : -1;
      return (tgtTag == 5 || tgtTag == 7)
          ? new EdgePortCandidates().AddFreeCandidate(PortSides.Right).AddFreeCandidate(PortSides.Left)
          : null;
    };

    await graphControl.ApplyLayoutAnimated(edgeRouter, TimeSpan.Zero, edgeRouterData);

    await graphControl.FitGraphBounds();
  }

  private void BuildGraph() {
    var nodes = new INode[19];
    foreach (var (tag, x, y, w, h, label) in NodeData) {
      nodes[tag] = graph.CreateNode(new RectD(x, y, w, h), null, tag);
      graph.AddLabel(nodes[tag], label);
    }

    foreach (var (src, tgt, tag, cssClass) in EdgeData) {
      var edge = graph.CreateEdge(nodes[src], nodes[tgt], GetEdgeStyle(cssClass), tag);
    }
  }

  private static PolylineEdgeStyle GetEdgeStyle(string? cssClass) =>
      cssClass switch {
          "blue" => new PolylineEdgeStyle { Pen = new Pen(new SolidColorBrush(0xFF41BBFF), 3).ToImmutable() },
          "orange" => new PolylineEdgeStyle { Pen = new Pen(new SolidColorBrush(0xFFE96200), 3).ToImmutable() },
          "pink" => new PolylineEdgeStyle { Pen = new Pen(new SolidColorBrush(0xFFD70CA6), 3).ToImmutable() },
          _ => new PolylineEdgeStyle()
      };

  // Node data: (intTag, x, y, width, height, label)
  private static readonly (int Tag, double X, double Y, double W, double H, string Label)[] NodeData = [
      (0, 101, 256, 30, 30, "0"),
      (1, 320, 339, 30, 80, "1"),
      (2, -94, 510, 50, 30, "Node\nWith\nLarge\nLabel"),
      (3, -92, 334, 50, 60, "3"),
      (4, -324, 189, 50, 70, "4"),
      (5, 179, 110, 70, 30, "5"),
      (6, 42, 256, 30, 30, "6"),
      (7, 308, 160, 60, 30, "7"),
      (8, 497, 160, 60, 30, "8"),
      (9, -346, 329, 80, 80, "9"),
      (10, 180, 257, 33, 30, "10"),
      (11, 2, 113, 30, 60, "Longer Node Label Text"),
      (12, -322, -7, 40, 120, "12"),
      (13, 306, -45, 70, 60, "13"),
      (14, 458.9375, 257.125, 30, 30, "14"),
      (15, 459.5, 311, 30, 30, "15"),
      (16, 460.5, 364, 30, 30, "16"),
      (17, 461.5, 417, 30, 30, "17"),
      (18, 461.75, 471, 30, 30, "18")
  ];

  // Edge data: (source, target, tag, cssClass)
  private static readonly (int Src, int Tgt, string? Tag, string? CssClass)[] EdgeData = [
      (0, 1, "octilinear", "blue"),
      (1, 2, null, null),
      (4, 12, null, null),
      (7, 8, null, null),
      (11, 9, null, null),
      (11, 4, null, null),
      (4, 5, null, null),
      (3, 6, "groupAtTarget", "pink"),
      (9, 13, null, null),
      (9, 2, null, null),
      (4, 6, "groupAtTarget", "pink"),
      (0, 5, "octilinear", "blue"),
      (10, 1, "octilinear", "blue"),
      (8, 12, null, null),
      (5, 7, null, null),
      (1, 14, "skipEdgeRouting", "orange"),
      (1, 15, "skipEdgeRouting", "orange"),
      (1, 16, "skipEdgeRouting", "orange"),
      (1, 17, "skipEdgeRouting", "orange"),
      (1, 18, "skipEdgeRouting", "orange")
  ];
}
