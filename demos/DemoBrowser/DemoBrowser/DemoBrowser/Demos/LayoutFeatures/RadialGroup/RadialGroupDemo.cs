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
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Layout;
using yWorks.Layout.Grouping;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.RadialGroup;

[Demo("Radial Group Layout", "Demos/LayoutFeatures")]
public class RadialGroupDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    var palette = new Palette("#ced6d7", "#093237", "#ced6d7", "#ced6d7", "#093237");

    // Use ellipse (circle) shape for regular nodes
    graph.NodeDefaults.Style = DemoStyles.CreateDemoShapeNodeStyle(ShapeNodeShape.Ellipse);
    graph.GroupNodeDefaults.Style = DemoStyles.CreateDemoShapeNodeStyle(ShapeNodeShape.Ellipse, palette);

    // Use BezierEdgeStyle for smoother curves
    graph.EdgeDefaults.Style = new BezierEdgeStyle { Pen = new Pen(palette.Stroke, 1.5) };

    // Use FreeNodeLabelModel for maximum layout flexibility
    graph.NodeDefaults.Labels.LayoutParameter = FreeNodeLabelModel.Center;

    BuildGraph();
    await graphControl.FitContent();

    var radialGroupLayout = new RadialGroupLayout {
        GroupSizePolicy = GroupSizePolicy.Adaptive,
        NodeLabelPlacement = RadialNodeLabelPlacement.RayLikeLeaves,
        PreferredRootSectorAngle = 200,
        EdgeBundling = { DefaultBundleDescriptor = { Bundled = true, BezierFitting = true } }
    };

    var radialGroupLayoutData = new RadialGroupLayoutData<INode, IEdge, ILabel, ILabel> {
        // Allow overlap with parent nodes for compact drawings (except avoidParentOverlap nodes)
        ParentOverlapRatios = { MapperFunction = node => (string?) node.Tag == "avoidParentOverlap" ? 0.0 : 0.5 }
    };

    await graphControl.ApplyLayoutAnimated(radialGroupLayout, TimeSpan.FromMilliseconds(500), radialGroupLayoutData);
  }

  private void BuildGraph() {
    var highlightNodeStyle = DemoStyles.CreateDemoShapeNodeStyle(ShapeNodeShape.Ellipse, Themes.PaletteBlue);
    var highlightLabelStyle = DemoStyles.CreateDemoNodeLabelStyle(Themes.PaletteBlue);

    var nodes = new INode[74];

    // Helper: create group node
    INode CreateGroup(INode? parent = null) => parent == null ? graph.CreateGroupNode() : graph.CreateGroupNode(parent);

    // Helper: create leaf node
    INode CreateLeaf(INode parent, string label, bool avoidOverlap = false) {
      var node = graph.CreateNode(parent, new RectD(0, 0, 30, 30),
          avoidOverlap ? highlightNodeStyle : graph.NodeDefaults.Style,
          avoidOverlap ? (object) "avoidParentOverlap" : null);
      graph.AddLabel(node, label, style : avoidOverlap ? highlightLabelStyle : graph.NodeDefaults.Labels.Style);
      return node;
    }

    // Root group (0)
    nodes[0] = CreateGroup();

    // Group 1 (parent=0) with children
    nodes[1] = CreateGroup(nodes[0]);
    nodes[2] = CreateLeaf(nodes[1], "Leaf");
    nodes[3] = CreateGroup(nodes[1]);
    nodes[4] = CreateLeaf(nodes[3], "Leaf");
    nodes[5] = CreateLeaf(nodes[3], "Leaf");
    nodes[6] = CreateLeaf(nodes[3], "Leaf");
    nodes[7] = CreateLeaf(nodes[3], "Leaf");
    nodes[8] = CreateGroup(nodes[1]);
    nodes[9] = CreateLeaf(nodes[8], "Leaf");
    nodes[10] = CreateLeaf(nodes[8], "Leaf");
    nodes[11] = CreateLeaf(nodes[8], "Leaf");
    nodes[12] = CreateLeaf(nodes[8], "Leaf");
    nodes[13] = CreateLeaf(nodes[8], "Leaf");
    nodes[14] = CreateGroup(nodes[1]);
    nodes[15] = CreateLeaf(nodes[14], "Leaf");
    nodes[16] = CreateLeaf(nodes[14], "Leaf");
    nodes[17] = CreateLeaf(nodes[14], "Leaf");
    nodes[18] = CreateLeaf(nodes[14], "Leaf");
    nodes[19] = CreateGroup(nodes[1]);
    nodes[20] = CreateLeaf(nodes[19], "Leaf");
    nodes[21] = CreateLeaf(nodes[19], "Leaf");
    nodes[22] = CreateLeaf(nodes[19], "Leaf");
    nodes[23] = CreateGroup(nodes[1]);
    nodes[24] = CreateLeaf(nodes[23], "Leaf");

    // Group 25 (parent=0) with avoidParentOverlap nodes
    nodes[25] = CreateGroup(nodes[0]);
    nodes[26] = CreateLeaf(nodes[25], "Leaf", true);
    nodes[27] = CreateLeaf(nodes[25], "Leaf", true);
    nodes[28] = CreateGroup(nodes[25]);
    nodes[29] = CreateLeaf(nodes[28], "Leaf", true);
    nodes[30] = CreateLeaf(nodes[28], "Leaf", true);
    nodes[31] = CreateLeaf(nodes[28], "Leaf", true);
    nodes[32] = CreateLeaf(nodes[28], "Leaf", true);
    nodes[33] = CreateLeaf(nodes[28], "Leaf", true);
    nodes[34] = CreateLeaf(nodes[28], "Leaf", true);
    nodes[35] = CreateLeaf(nodes[28], "Leaf", true);
    nodes[36] = CreateGroup(nodes[25]);
    nodes[37] = CreateLeaf(nodes[36], "Leaf", true);
    nodes[38] = CreateGroup(nodes[25]);
    nodes[39] = CreateLeaf(nodes[38], "Leaf", true);

    // Group 40 (parent=0)
    nodes[40] = CreateGroup(nodes[0]);
    nodes[41] = CreateGroup(nodes[40]);
    nodes[42] = CreateLeaf(nodes[41], "Leaf");
    nodes[43] = CreateLeaf(nodes[41], "Leaf");
    nodes[44] = CreateLeaf(nodes[41], "Leaf");
    nodes[45] = CreateGroup(nodes[40]);
    nodes[46] = CreateLeaf(nodes[45], "Leaf");
    nodes[47] = CreateLeaf(nodes[45], "Leaf");
    nodes[48] = CreateLeaf(nodes[45], "Leaf");
    nodes[49] = CreateLeaf(nodes[45], "Leaf");
    nodes[50] = CreateLeaf(nodes[45], "Leaf");
    nodes[51] = CreateLeaf(nodes[45], "Leaf");
    nodes[52] = CreateLeaf(nodes[45], "Leaf");
    nodes[53] = CreateGroup(nodes[40]);
    nodes[54] = CreateLeaf(nodes[53], "Leaf");
    nodes[55] = CreateLeaf(nodes[53], "Leaf");

    // Small groups (parent=0)
    nodes[56] = CreateGroup(nodes[0]);
    nodes[57] = CreateGroup(nodes[56]);
    nodes[58] = CreateLeaf(nodes[57], "Leaf");
    nodes[59] = CreateGroup(nodes[0]);
    nodes[60] = CreateLeaf(nodes[59], "Leaf");
    nodes[61] = CreateGroup(nodes[59]);
    nodes[62] = CreateLeaf(nodes[61], "Leaf");
    nodes[63] = CreateGroup(nodes[0]);
    nodes[64] = CreateLeaf(nodes[63], "Leaf");
    nodes[65] = CreateGroup(nodes[63]);
    nodes[66] = CreateLeaf(nodes[65], "Leaf");
    nodes[67] = CreateLeaf(nodes[65], "Leaf");
    nodes[68] = CreateGroup(nodes[0]);
    nodes[69] = CreateLeaf(nodes[68], "Leaf");
    nodes[70] = CreateGroup(nodes[68]);
    nodes[71] = CreateLeaf(nodes[70], "Leaf");
    nodes[72] = CreateGroup(nodes[0]);
    nodes[73] = CreateLeaf(nodes[72], "Leaf");

    // Edges
    foreach (var (src, tgt) in EdgeData) {
      graph.CreateEdge(nodes[src], nodes[tgt]);
    }
  }

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (11, 16), (17, 5), (15, 11), (2, 21), (13, 5), (12, 18), (7, 15), (9, 24), (20, 9), (17, 9), (24, 12), (9, 4),
      (10, 16), (55, 51), (9, 47), (43, 26), (22, 60), (27, 15), (7, 35), (13, 60), (69, 52), (27, 49), (27, 4),
      (31, 55), (24, 58), (7, 33), (7, 47), (33, 43), (27, 46), (20, 46), (47, 7), (2, 27), (26, 64), (35, 43), (67, 6),
      (52, 13), (27, 4), (33, 47), (60, 37), (43, 13), (60, 21), (4, 67), (24, 42), (51, 4), (48, 69), (39, 71),
      (30, 16), (30, 6), (32, 15), (16, 30), (29, 47), (6, 71), (67, 11), (24, 71), (62, 12), (22, 42), (48, 29),
      (37, 60), (71, 66), (17, 32), (35, 18), (69, 10), (4, 37)
  ];
}
