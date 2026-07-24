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
using yWorks.Layout.Circular;
using yWorks.Layout.Grouping;
using yWorks.Layout.Organic;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.CompactDiskGroups;

[Demo("Compact Disk Groups", "Demos/LayoutFeatures")]
public class CompactDiskGroupsDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    // Set circular style for standard nodes
    graph.NodeDefaults.Style = DemoStyles.CreateDemoShapeNodeStyle(ShapeNodeShape.Ellipse);

    // Configure circular style and appearance for group nodes
    graph.GroupNodeDefaults.Style = new ShapeNodeStyle {
        Brush = Brushes.White,
        Pen = new Pen(new SolidColorBrush(Color.FromRgb(9, 50, 55)), 5),
        Shape = ShapeNodeShape.Ellipse
    };

    // Add padding to group nodes to keep contents inside bounds
    graph.GetDecorator().Nodes.GroupPaddingProvider.AddConstant(
        node => graph.IsGroupNode(node), new GroupPaddingProvider(new InsetsD(20)));

    // Improve edge cropping at nodes
    graph.GetDecorator().Ports.EdgePathCropper.AddConstant(
        new EdgePathCropper { CropAtPort = false, ExtraCropLength = 2 });

    BuildGraph();

    // Initialize compact disk layout for grouping node contents
    var compactDiskLayout = new CompactDiskLayout { MinimumNodeDistance = 4 };
    // Configure layout data to use node tags as types
    var compactDiskLayoutData =
        new CompactDiskLayoutData<INode, IEdge, ILabel, ILabel> {
            NodeTypes = { MapperFunction = node => node.Tag as string }
        };

    // Setup recursive layout to apply compact disk layout separately in each group
    var recursiveGroupLayout = new yWorks.Layout.Grouping.RecursiveGroupLayout {
        CoreLayout = new OrganicLayout { Deterministic = true, DefaultMinimumNodeDistance = 20 }
    };
    // Make recursive layout use compact disk layout for group nodes
    var recursiveGroupLayoutData =
        new RecursiveGroupLayoutData<INode, IEdge, ILabel, ILabel> {
            GroupNodeLayouts = { Constant = compactDiskLayout }
        };

    graph.ApplyLayout(recursiveGroupLayout, compactDiskLayoutData.CombineWith(recursiveGroupLayoutData));

    await graphControl.FitGraphBounds();
  }

  private void BuildGraph() {
    var nodeData = NodeData;
    var groupData = new[] { 4, 48, 60, 72 };

    var nodes = new INode[nodeData.Length + groupData.Length];

    // Create top-level group nodes
    foreach (var id in groupData) {
      nodes[id] = graph.CreateGroupNode();
    }

    // Create regular nodes
    foreach (var (id, parent, tag) in nodeData) {
      var palette = GetPalette(tag);
      var nodeStyle = DemoStyles.CreateDemoShapeNodeStyle(ShapeNodeShape.Ellipse, palette);
      nodes[id] = graph.CreateNode(parent >= 0 ? nodes[parent] : null, new RectD(0, 0, 50, 50), nodeStyle, tag);

      if (tag != null) {
        graph.AddLabel(nodes[id], tag, style: DemoStyles.CreateDemoNodeLabelStyle(palette));
      }
    }

    // Create edges
    foreach (var (src, tgt) in EdgeData) {
      graph.CreateEdge(nodes[src], nodes[tgt]);
    }
  }

  private static Palette GetPalette(string? tag) =>
      tag switch {
          "A" => Themes.PaletteBlue,
          "B" => Themes.PaletteGreen,
          "C" => Themes.PalettePurple,
          _ => Themes.PaletteOrange
      };

  // Node data: (id, parentId, tag) — group nodes 4, 48, 60, 72 handled separately
  private static readonly (int Id, int Parent, string? Tag)[] NodeData = [
      (0, -1, null), (1, -1, null), (2, -1, null), (3, -1, null), (5, 4, "B"), (6, 4, "A"), (7, 4, "B"), (8, 4, "A"), (9, 4, "B"),
      (10, 4, "A"), (11, 4, "B"), (12, 4, "A"), (13, 4, "A"), (14, 4, "B"), (15, 4, "A"), (16, 4, "A"), (17, 4, "A"), (18, 4, "B"), (19, 4, "A"),
      (20, 4, "B"), (21, 4, "B"), (22, 4, "B"), (23, 4, "B"), (24, 4, "B"), (25, 4, "B"), (26, 4, "B"), (27, 4, "B"), (28, 4, "B"), (29, 4, "B"),
      (30, 4, "B"), (31, 4, "B"), (32, 4, "B"), (33, 4, "B"), (34, 4, "B"), (35, 4, "B"), (36, 4, "C"), (37, 4, "C"), (38, 4, "C"), (39, 4, "C"), (40, 4, "C"),
      (41, 4, "C"), (42, 4, "A"), (43, 4, "A"), (44, 4, "A"), (45, 4, "A"), (46, 4, "A"), (47, 4, "A"), (49, 48, "A"),
      (50, 48, "B"), (51, 48, "A"), (52, 48, "A"), (53, 48, "A"), (54, 48, "B"), (55, 48, "A"), (56, 48, "A"), (57, 48, "B"), (58, 48, "B"), (59, 48, "B"),
      (61, 60, "C"), (62, 60, "A"), (63, 60, "C"), (64, 60, "C"), (65, 60, "A"), (66, 60, "A"), (67, 60, "A"), (68, 60, "A"), (69, 60, "A"),
      (70, 60, "A"), (71, 60, "C"), (73, 72, "A"), (74, 72, "A"), (75, 72, "A"), (76, 72, "A"), (77, 72, "A")
  ];

  private static readonly (int Source, int Target)[] EdgeData = [
      (14, 11), (15, 16), (12, 13), (10, 6), (16, 17), (60, 4), (4, 48), (48, 60), (4, 72), (48, 72), (27, 26), (60, 0),
      (72, 1), (72, 2), (60, 3), (76, 75), (75, 74)
  ];
}
