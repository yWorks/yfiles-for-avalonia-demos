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
using yWorks.Layout.Orthogonal;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrthogonalFeature;

[Demo("Orthogonal Layout", "Demos/LayoutFeatures")]
public class OrthogonalFeatureDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    var orthogonalLayout = new OrthogonalLayout {
        // Use strict mode: always orthogonal edge routes, maintain node sizes
        LayoutMode = OrthogonalLayoutMode.Strict,
        // Compact grid spacing
        GridSpacing = 5,
        // Disable uniform port assignment for fewer bends
        UniformPortAssignment = false,
        // Enable tree substructure placement with compact left-to-right style
        TreeSubstructureStyle = TreeSubstructureStyle.Compact,
        TreeSubstructureOrientation = SubstructureOrientation.LeftToRight,
        // Minimum size for tree detection
        TreeSubstructureSize = 6,
        // Top-to-bottom orientation for directed edges
        LayoutOrientation = LayoutOrientation.TopToBottom
    };

    var orthogonalLayoutData = new OrthogonalLayoutData<INode, IEdge, ILabel, ILabel> {
        // Directed edges must flow in the main layout orientation
        EdgeOrientation = { MapperFunction = edge => "directed".Equals(edge.Tag) ? 1 : 0 },
        // Higher bend cost for directed edges keeps them straight
        EdgeBendCosts = { MapperFunction = edge => "directed".Equals(edge.Tag) ? 4.0 : 1.0 },
        // Add margins around the node labeled "Insets"
        NodeMargins = {
            MapperFunction = node =>
                node.Labels.Count > 0 && node.Labels[0].Text == "Insets" ? new InsetsD(50) : new InsetsD(0)
        }
    };

    await graphControl.ApplyLayoutAnimated(orthogonalLayout, TimeSpan.FromMilliseconds(500), orthogonalLayoutData);
  }

  private void BuildGraph() {
    var directedStyle = new PolylineEdgeStyle { Pen = new Pen(new SolidColorBrush(0xFF41BBFF), 3).ToImmutable(), TargetArrow = new Arrow(ArrowType.Stealth, null, new Pen(new SolidColorBrush(0xFF41BBFF), 3).ToImmutable())};

    // Node data: (id, x, y, w, h, label)
    var nodeData = new (int Id, double X, double Y, double W, double H, string Label)[] {
        (0, 185, 245, 40, 40, "Insets"), (1, 140, 310, 30, 30, "1"), (2, 185, 310, 30, 30, "2"),
        (3, 339.5, 227.5, 50, 30, "Tree"), (4, 95, 245, 30, 30, "Longer Label"), (5, 185, 150, 30, 30, "5"),
        (6, 95, 195, 30, 30, "6"), (7, 275, 245, 30, 30, "7"), (8, 230, 245, 30, 30, "8"), (9, 185, 195, 30, 30, "9"),
        (10, 5, 245, 30, 30, "10"), (11, 140, 245, 30, 30, "11"), (12, 230, 355, 30, 30, "12"),
        (13, 275, 45, 30, 30, "13"), (14, 339.5, 262.5, 50, 30, "Tree"), (15, 185, 355, 30, 30, "15"),
        (16, 50, 245, 30, 30, "Longer Label"), (17, 185, 105, 30, 30, "17"), (18, 95, 290, 30, 30, "18"),
        (19, 275, 0, 30, 30, "19"), (20, 400, 268.75, 50, 30, "Tree"), (21, 400, 186.25, 50, 30, "Tree"),
        (22, 515, 216.25, 50, 30, "Tree"), (23, 515, 156.25, 50, 30, "Tree"), (24, 480, 216.25, 50, 30, "Tree"),
        (25, 480, 156.25, 50, 30, "Tree"), (26, 445, 216.25, 50, 30, "Tree"), (27, 460.5, 286.25, 50, 30, "Tree"),
        (28, 460.5, 251.25, 50, 30, "Tree"), (29, 445, 156.25, 50, 30, "Tree")
    };

    var nodes = new INode[30];
    foreach (var (id, x, y, w, h, label) in nodeData) {
      nodes[id] = graph.CreateNode(new RectD(x, y, w, h));
      graph.AddLabel(nodes[id], label);
    }

    // Edges (src, tgt, isDirected)
    foreach (var (src, tgt, directed) in EdgeData) {
      var edge = graph.CreateEdge(nodes[src], nodes[tgt]);
      if (directed) {
        graph.SetStyle(edge, directedStyle);
        edge.Tag = "directed";
      }
    }
  }

  private static readonly (int Src, int Tgt, bool Directed)[] EdgeData = [
      (0, 11, false), (0, 8, false), (0, 2, true), (11, 4, false), (11, 18, false), (8, 7, false), (19, 13, true),
      (19, 15, false), (13, 7, false), (13, 17, true), (2, 15, true), (2, 1, false), (4, 18, false), (16, 6, false),
      (7, 14, false), (17, 5, true), (15, 10, false), (15, 12, false), (6, 9, false), (5, 9, true), (9, 0, true),
      (16, 10, false), (16, 4, false), (4, 6, false), (11, 6, false), (6, 10, false), (3, 20, false), (3, 21, false),
      (21, 22, false), (21, 23, false), (21, 24, false), (21, 25, false), (21, 26, false), (20, 27, false),
      (20, 28, false), (7, 3, false), (21, 29, false), (5, 13, false)
  ];
}
