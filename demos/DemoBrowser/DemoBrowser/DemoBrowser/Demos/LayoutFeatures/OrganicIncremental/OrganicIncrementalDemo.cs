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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrganicIncremental;

[Demo("Organic Incremental", "Demos/LayoutFeatures")]
public class OrganicIncrementalDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    // Button to run incremental hierarchical layout
    Toolbar.AddButton("Run Incremental Layout", async () => await ApplyIncrementalOrganicLayout());
    Toolbar.AddButton("Reset Graph", () => { graph.Clear(); BuildGraph(); });

    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    BuildGraph();

    await graphControl.FitGraphBounds();
  }

  private async Task ApplyIncrementalOrganicLayout() {
    var organicLayoutData = new OrganicLayoutData<INode, IEdge, ILabel, ILabel> {
        Scope = {
            // Only include nodes that have the 'includeInLayout' tag, but also arrange nodes that are close to the included nodes
            ScopeModes = {
                MapperFunction = node =>
                    "includeInLayout".Equals(node.Tag) ? OrganicScope.IncludeCloseNodes : OrganicScope.Fixed
            }
        }
    };

    await graphControl.ApplyLayoutAnimated(new OrganicLayout(), TimeSpan.FromMilliseconds(500), organicLayoutData);
  }

  private void BuildGraph() {
    var highlightStyle = DemoStyles.CreateDemoNodeStyle(Themes.PaletteBlue);

    // Static nodes with pre-defined positions (index, x, y)
    var staticNodeData = new (int Id, double X, double Y)[] {
        (0, 214, 397), (1, 451, 2), (3, 330, 195), (6, 398, 90), (7, 313, 83), (8, 349, 5), (9, 428, 42),
        (10, 389, 38), (11, 404, 2), (12, 370, 146), (13, 330, 139), (14, 357, 107), (15, 273, 41), (16, 287, 2), (17, 314, 34), (18, 275, 310), (19, 175, 306),
        (20, 228, 239), (21, 309, 256), (22, 269, 267), (23, 283, 224), (24, 243, 362), (25, 197, 352), (26, 229, 327), (27, 144, 255), (28, 171, 224), (29, 183, 263)
    };

    // Incremental nodes (no fixed position — will be laid out)
    var incrementalNodeIds = new[] { 2, 4, 5, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41 };

    var nodes = new INode[staticNodeData.Length + incrementalNodeIds.Length];

    foreach (var (id, x, y) in staticNodeData) {
      nodes[id] = graph.CreateNode(new RectD(x, y, 30, 30));
    }

    foreach (var id in incrementalNodeIds) {
      nodes[id] = graph.CreateNode(new RectD(0, 0, 30, 30), highlightStyle, "includeInLayout");
    }

    foreach (var (src, tgt) in EdgeData) {
      graph.CreateEdge(nodes[src], nodes[tgt]);
    }
  }

  private static readonly (int Src, int Tgt)[] EdgeData = [
      (1, 9), (9, 11), (11, 1), (9, 6), (6, 10), (10, 9), (10, 8), (8, 11), (11, 10), (6, 12), (12, 14), (14, 6),
      (12, 3), (3, 13), (13, 12), (13, 7), (7, 14), (14, 13), (7, 15), (15, 17), (17, 7), (15, 5), (5, 16), (16, 15),
      (16, 8), (8, 17), (17, 16), (3, 21), (21, 23), (23, 3), (21, 18), (18, 22), (22, 21), (22, 20), (20, 23),
      (23, 22), (18, 24), (24, 26), (26, 18), (24, 0), (0, 25), (25, 24), (25, 19), (19, 26), (26, 25), (19, 27),
      (27, 29), (29, 19), (27, 4), (4, 28), (28, 27), (28, 20), (20, 29), (29, 28), (4, 33), (33, 35), (35, 4),
      (33, 30), (30, 34), (34, 33), (34, 32), (32, 35), (35, 34), (30, 36), (36, 38), (38, 30), (36, 2), (2, 37),
      (37, 36), (37, 31), (31, 38), (38, 37), (31, 39), (39, 41), (41, 31), (39, 5), (5, 40), (40, 39), (40, 32),
      (32, 41), (41, 40)
  ];
}
