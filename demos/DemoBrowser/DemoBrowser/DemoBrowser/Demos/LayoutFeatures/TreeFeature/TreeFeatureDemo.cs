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
using yWorks.Layout;
using yWorks.Layout.Tree;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.TreeFeature;

[Demo("Tree Layout", "Demos/LayoutFeatures")]
public class TreeFeatureDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();
    await graphControl.FitContent();

    var treeLayout = new TreeLayout {
        // Left-to-right horizontal flow
        LayoutOrientation = LayoutOrientation.LeftToRight,
        // Configure the single layer subtree placer
        DefaultSubtreePlacer = new SingleLayerSubtreePlacer {
            VerticalDistance = 30,
            HorizontalDistance = 30,
            MinimumFirstSegmentLength = 30,
            MinimumLastSegmentLength = 30,
            // Right-aligned nodes within a layer
            VerticalAlignment = 1,
            MinimumChannelSegmentDistance = 6
        },
        // Distribute ports evenly on node sides
        DefaultPortAssigner = new TreeLayoutPortAssigner { Mode = PortAssignmentMode.Distributed }
    };

    var treeLayoutData = new TreeLayoutData<INode, IEdge, ILabel, ILabel> {
        // Sort out-edges by the label text of their target node
        ChildOrder = {
            OutEdgeComparisons = {
                Constant = (edge1, edge2) => {
                  var label1 = edge1.GetTargetNode()?.Labels.Count > 0 ? edge1.GetTargetNode()!.Labels[0].Text : null;
                  var label2 = edge2.GetTargetNode()?.Labels.Count > 0 ? edge2.GetTargetNode()!.Labels[0].Text : null;
                  if (label1 != null && label2 != null) return string.Compare(label1, label2, StringComparison.Ordinal);
                  return 0;
                }
            }
        }
    };

    await graphControl.ApplyLayoutAnimated(treeLayout, TimeSpan.FromMilliseconds(500), treeLayoutData);
  }

  private void BuildGraph() {
    // (id, width, height, label)
    var nodeData = new (int Id, double W, double H, string? Label)[] {
        (0, 58, 30, "ROOT"), (1, 30, 68, null), (2, 30, 68, null), (3, 30, 30, null), (4, 30, 30, null),
        (5, 78, 23.75, null), (6, 30, 30, null), (7, 30, 30, null), (8, 30, 30, null), (9, 30, 30, null),
        (10, 30, 30, null), (11, 52, 55, null), (12, 30, 30, "Long Node Label Text"), (13, 30, 30, null),
        (14, 30, 30, "Long Node Label Text"), (15, 30, 30, null), (16, 30, 30, null), (17, 30, 30, null),
        (18, 30, 30, "Long Node Label Text"), (19, 30, 30, null), (20, 43, 41, null), (21, 43, 41, null),
        (22, 99.25, 30.25, null), (23, 49.25, 30, null), (24, 30, 30, null), (25, 30, 30, null), (26, 30, 30, null),
        (27, 30, 30, null), (28, 30, 30, "b"), (29, 30, 53, "d"), (30, 52, 55, null), (31, 30, 30, "a"),
        (32, 30, 30, "c"), (33, 141, 30, null), (34, 30, 30, null), (35, 30, 30, null)
    };

    var nodes = new INode[36];
    foreach (var (id, w, h, label) in nodeData) {
      nodes[id] = graph.CreateNode(new RectD(0, 0, w, h));
      if (label != null) graph.AddLabel(nodes[id], label);
    }

    foreach (var (src, tgt) in EdgeData) graph.CreateEdge(nodes[src], nodes[tgt]);
  }

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (0, 1), (3, 7), (0, 2), (2, 6), (2, 5), (7, 9), (7, 8), (9, 10), (8, 11), (14, 15), (13, 16), (13, 17), (15, 18),
      (15, 19), (16, 20), (16, 21), (19, 22), (19, 23), (6, 12), (24, 25), (25, 26), (25, 27), (26, 28), (26, 29),
      (4, 24), (1, 4), (1, 3), (8, 30), (6, 14), (6, 13), (26, 31), (26, 32), (19, 33), (19, 34), (9, 35)
  ];
}
