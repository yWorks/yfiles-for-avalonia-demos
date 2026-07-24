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
using yWorks.Layout;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalCompactGroups;

[Demo("Hierarchical Compact Groups", "Demos/LayoutFeatures")]
public class HierarchicalCompactGroupsDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    await ApplyHierarchicalLayoutWithGroupCompaction();

    // Toggle button to switch compact groups on/off
    Toolbar.AddToggleButton("Compact Groups", async pressed => {
      if (pressed)
        await ApplyHierarchicalLayoutWithGroupCompaction();
      else
        await graphControl.ApplyLayoutAnimated(
            new HierarchicalLayout { LayoutOrientation = LayoutOrientation.LeftToRight }, TimeSpan.Zero);
    }, true);
  }

  /// <summary>
  /// Applies a left-to-right hierarchical layout with compact group nodes.
  /// </summary>
  private async Task ApplyHierarchicalLayoutWithGroupCompaction() {
    var hierarchicalLayout = new HierarchicalLayout {
        // Arrange group nodes recursively for minimal width in left-to-right layout
        GroupLayeringPolicy = GroupLayeringPolicy.RecursiveCompact,
        NodeDistance = 10,
        LayoutOrientation = LayoutOrientation.LeftToRight
    };
    // Compact groups vertically (reduces group height)
    hierarchicalLayout.CoordinateAssigner.GroupCompaction = true;

    await graphControl.ApplyLayoutAnimated(hierarchicalLayout, TimeSpan.Zero);
  }

  private void BuildGraph() {
    var nodeMap = new Dictionary<int, INode>();

    // Create group nodes
    var group0 = graph.CreateGroupNode(null, new RectD(99, -249.5, 198, 240));
    graph.AddLabel(group0, "Group 1");
    nodeMap[0] = group0;

    var group7 = graph.CreateGroupNode(null, new RectD(332, -249.5, 198, 120));
    graph.AddLabel(group7, "Group 2");
    nodeMap[7] = group7;

    var group11 = graph.CreateGroupNode(null, new RectD(332, -99, 431, 99));
    graph.AddLabel(group11, "Group 3");
    nodeMap[11] = group11;

    // Create child nodes of Group 1
    nodeMap[1] = graph.CreateNode(group0, new RectD(104, -124.5, 188, 30));
    nodeMap[2] = graph.CreateNode(group0, new RectD(104, -44.5, 188, 30));
    nodeMap[3] = graph.CreateNode(group0, new RectD(104, -204.5, 188, 30));
    nodeMap[4] = graph.CreateNode(group0, new RectD(104, -84.5, 188, 30));
    nodeMap[5] = graph.CreateNode(group0, new RectD(104, -244.5, 188, 30));
    nodeMap[6] = graph.CreateNode(group0, new RectD(104, -164.5, 188, 30));

    // Create child nodes of Group 2
    nodeMap[8] = graph.CreateNode(group7, new RectD(337, -244.5, 188, 30));
    nodeMap[9] = graph.CreateNode(group7, new RectD(337, -164.5, 188, 30));
    nodeMap[10] = graph.CreateNode(group7, new RectD(337, -204.5, 188, 30));

    // Create child nodes of Group 3
    nodeMap[12] = graph.CreateNode(group11, new RectD(337, -94, 188, 30));
    nodeMap[13] = graph.CreateNode(group11, new RectD(570, -94, 188, 30));
    nodeMap[14] = graph.CreateNode(group11, new RectD(570, -35, 188, 30));
    nodeMap[15] = graph.CreateNode(group11, new RectD(411, -54, 40, 34));

    // Top-level node
    nodeMap[16] = graph.CreateNode(new RectD(0, -144.5, 59, 30));

    // Create edges
    foreach (var (src, tgt) in EdgeData) graph.CreateEdge(nodeMap[src], nodeMap[tgt]);
  }

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (2, 14), (6, 9), (4, 12), (9, 13), (15, 14), (5, 8), (15, 13), (2, 15), (16, 2), (16, 5)
  ];
}
