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
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.Layout;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalFeature;

[Demo("Hierarchical Layout", "Demos/LayoutFeatures")]
public class HierarchicalFeatureDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    // Initialize the Hierarchical Layout algorithm
    var layout = new HierarchicalLayout {
        DefaultEdgeDescriptor = {
            // Reduce first segment length to reduce overall diagram height
            MinimumFirstSegmentLength = 5,
            // Increase last segment length to prevent bends within target arrowheads
            MinimumLastSegmentLength = 20
        },
        DefaultNodeDescriptor = {
            // Vertically align nodes within a layer (useful for varying node heights)
            // Due to layout orientation BottomToTop below, the value 0 results in bottom-aligned nodes
            LayerAlignment = 0
        },
        LayoutOrientation = LayoutOrientation.BottomToTop,
        StopDuration = TimeSpan.FromSeconds(5),
        MinimumLayerDistance = 30,
        NodeToEdgeDistance = 50,
        NodeDistance = 10,
        CoordinateAssigner = {
            SymmetryOptimizationStrategy = SymmetryOptimizationStrategy.None, StraightenEdges = true
        }
    };

    // Define a custom descriptor for octilinear edge routing
    var octilinearEdgeDescriptor = new HierarchicalLayoutEdgeDescriptor {
        MinimumFirstSegmentLength = 5,
        MinimumLastSegmentLength = 20,
        RoutingStyleDescriptor = new RoutingStyleDescriptor() { DefaultRoutingStyle = RoutingStyle.Octilinear }
    };

    // Initialize layout data
    var layoutData = new HierarchicalLayoutData<INode, IEdge, IModelItem, ILabel, ILabel>();

    // Use octilinear routing for edges tagged 'octilinear', default otherwise
    layoutData.EdgeDescriptors.MapperFunction = edge =>
        (string?) edge.Tag == "octilinear" ? octilinearEdgeDescriptor : layout.DefaultEdgeDescriptor;

    // Prioritize edges tagged 'criticalPath' for straighter routing
    layoutData.CriticalEdgePriorities.MapperFunction = edge => (string?) edge.Tag == "criticalPath" ? 10 : 0;

    // Force edge from node 20→21 to exit from the RIGHT side
    layoutData.Ports.SourcePortCandidates.MapperFunction = edge =>
        (string?) edge.Tag == "rightOut" ? new EdgePortCandidates().AddFreeCandidate(PortSides.Right) : null;

    // Force edge from node 9→7 to enter from the RIGHT side
    layoutData.Ports.TargetPortCandidates.MapperFunction = edge =>
        (string?) edge.Tag == "rightIn" ? new EdgePortCandidates().AddFreeCandidate(PortSides.Right) : null;

    await graphControl.ApplyLayoutAnimated(layout, TimeSpan.Zero, layoutData);

    await graphControl.FitGraphBounds();
  }

  private void BuildGraph() {
    var nodes = new INode[27];
    foreach (var (id, w, h) in NodeSizes) {
      nodes[id] = graph.CreateNode(new RectD(0, 0, w, h));
      graph.AddLabel(nodes[id], id.ToString());
    }

    foreach (var (src, tgt, tag, cssClass) in EdgeData) {
      var style = GetEdgeStyle(cssClass);
      graph.CreateEdge(nodes[src], nodes[tgt], style, tag);
    }
  }

  private static PolylineEdgeStyle GetEdgeStyle(string? cssClass) =>
      cssClass switch {
          "orange" => new PolylineEdgeStyle { Pen = new Pen(new SolidColorBrush(0xFFE96200), 3).ToImmutable(), TargetArrow = new Arrow(ArrowType.Stealth, null, new Pen(new SolidColorBrush(0xFFE96200), 2).ToImmutable())},
          "green" => new PolylineEdgeStyle { Pen = new Pen(new SolidColorBrush(0xFF7CB038), 3).ToImmutable(), TargetArrow = new Arrow(ArrowType.Stealth, null, new Pen(new SolidColorBrush(0xFF7CB038), 2).ToImmutable()) },
          "pink" => new PolylineEdgeStyle { Pen = new Pen(new SolidColorBrush(0xFFD7144D), 3).ToImmutable(), TargetArrow = new Arrow(ArrowType.Stealth, null, new Pen(new SolidColorBrush(0xFFD7144D), 2).ToImmutable()) },
          "blue" => new PolylineEdgeStyle { Pen = new Pen(new SolidColorBrush(0xFF38A0DA), 3).ToImmutable(), TargetArrow = new Arrow(ArrowType.Stealth, null, new Pen(new SolidColorBrush(0xFF38A0DA), 2).ToImmutable()) },
          _ => new PolylineEdgeStyle() { TargetArrow = new Arrow(ArrowType.Stealth, null, Pens.Black)}
      };

  // Node sizes (id, width, height)
  private static readonly (int Id, double W, double H)[] NodeSizes = [
      (0, 30, 30), (1, 30, 80), (2, 50, 30), (3, 50, 60), (4, 30, 30), (5, 50, 70), (6, 70, 30), (7, 50, 30),
      (8, 30, 30), (9, 30, 30), (10, 60, 30), (11, 30, 30), (12, 30, 80), (13, 30, 30), (14, 30, 50), (15, 60, 30),
      (16, 30, 30), (17, 80, 80), (18, 40, 30), (19, 60, 50), (20, 70, 30), (21, 30, 60), (22, 30, 30), (23, 40, 120),
      (24, 30, 50), (25, 30, 40), (26, 70, 60)
  ];

  // Edge data: (source, target, tag, cssClass)
  private static readonly (int Src, int Tgt, string? Tag, string? CssClass)[] EdgeData = [
      (3, 7, null, null), (0, 1, "criticalPath", "orange"), (0, 4, "octilinear", "green"),
      (1, 2, "criticalPath", "orange"), (0, 9, null, null), (6, 10, null, null), (11, 12, "octilinear", "green"),
      (11, 13, "octilinear", "green"), (8, 11, null, null), (15, 16, null, null), (16, 17, null, null),
      (18, 19, null, null), (20, 21, "rightOut", "pink"), (7, 17, null, null), (9, 22, null, null), (22, 3, null, null),
      (19, 0, "criticalPath", "orange"), (8, 4, "octilinear", "green"), (18, 25, null, null), (24, 8, null, null),
      (26, 25, null, null), (10, 20, null, "blue"), (5, 23, null, null), (25, 15, null, null), (10, 15, null, null),
      (21, 17, null, null), (26, 6, null, "blue"), (13, 12, null, null), (12, 14, "octilinear", "green"),
      (14, 11, null, null), (21, 5, null, null), (5, 6, null, null), (9, 7, "rightIn", "pink"),
      (19, 24, "octilinear", "green")
  ];
}
