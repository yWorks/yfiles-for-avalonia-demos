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
using System.Linq;
using System.Threading.Tasks;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Layout.Grid;
using yWorks.Layout.Router;
using yWorks.Layout.Tabular;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.CompactTabularLayout;

[Demo("Compact Tabular Layout", "Demos/LayoutFeatures")]
public class CompactTabularLayoutDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    BuildGraph();

    await ApplyCompactTabularLayout(TabularLayoutMode.AutoSize);

    Toolbar.AddToggleButton("Preserve Aspect Ratio", async pressed => {
      var mode = pressed ? TabularLayoutMode.FixedSize : TabularLayoutMode.AutoSize;
      await ApplyCompactTabularLayout(mode);
    }, false);
  }

  private async Task ApplyCompactTabularLayout(TabularLayoutMode tabularLayoutMode) {
    // Initialize tabular layout with specified mode
    var tabularLayout = new TabularLayout { ConsiderEdges = true, LayoutMode = tabularLayoutMode };

    // Post-process with EdgeRouter for orthogonal paths
    var layout = new EdgeRouter { CoreLayout = tabularLayout };

    // Calculate layout grid based on the mode
    var layoutGrid = CalculateGrid(tabularLayoutMode);

    // Set up layout data with dynamic cell descriptors
    var layoutData = new TabularLayoutData<INode, IEdge, ILabel, ILabel>();
    layoutData.LayoutGridData.LayoutGridCellDescriptors.MapperFunction = _ => layoutGrid.CreateDynamicCellDescriptor();

    await graphControl.ApplyLayoutAnimated(layout, TimeSpan.FromSeconds(0.5), layoutData);
  }

  /// <summary>
  /// Computes the layout grid based on whether to preserve the aspect ratio.
  /// </summary>
  private LayoutGrid CalculateGrid(TabularLayoutMode tabularLayoutMode) {
    LayoutGrid layoutGrid;
    if (tabularLayoutMode == TabularLayoutMode.FixedSize) {
      // Get the aspect ratio of the graph control's viewport width/height
      var viewport = graphControl.Viewport;
      var aspectRatio = viewport.Width / viewport.Height;
      var nodeCount = graph.Nodes.Count;
      var rowCount = (int) Math.Ceiling(Math.Sqrt(nodeCount / aspectRatio));
      var columnCount = (int) Math.Ceiling((double) nodeCount / rowCount);
      layoutGrid = new LayoutGrid(rowCount, columnCount);
    } else {
      // Automatically assign table size without a specific grid
      layoutGrid = new LayoutGrid(1, 1);
    }

    // Determine max node dimensions for uniform grid sizing
    var maxWidth = graph.Nodes.Max(n => n.Layout.Width);
    var maxHeight = graph.Nodes.Max(n => n.Layout.Height);
    foreach (var row in layoutGrid.Rows) row.MinimumHeight = maxHeight + 20;
    foreach (var col in layoutGrid.Columns) col.MinimumWidth = maxWidth + 20;

    return layoutGrid;
  }

  private void BuildGraph() {
    var nodes = new INode[40];
    for (var i = 0; i < NodeSizes.Length; i++) {
      var (w, h) = NodeSizes[i];
      nodes[i] = graph.CreateNode(new RectD(0, 0, w, h));
      graph.AddLabel(nodes[i], (i + 1).ToString());
    }

    foreach (var (src, tgt) in EdgeData) graph.CreateEdge(nodes[src], nodes[tgt]);
  }

  // Node sizes (width, height) for nodes 0-39
  private static readonly (double W, double H)[] NodeSizes = [
      (110, 60), (50, 30), (80, 30), (90, 30), (80, 60), (70, 30), (60, 30), (40, 30), (50, 30), (80, 60), (70, 60),
      (40, 30), (80, 60), (40, 30), (70, 30), (70, 30), (70, 30), (80, 30), (50, 30), (90, 30), (70, 60), (50, 30),
      (70, 30), (40, 30), (70, 60), (60, 30), (70, 60), (80, 60), (80, 50), (70, 60), (70, 30), (90, 30), (70, 30),
      (50, 30), (80, 60), (70, 60), (70, 30), (70, 60), (70, 30), (70, 30)
  ];

  private static readonly (int Source, int Target)[] EdgeData = [
      (0, 19), (19, 36), (0, 31), (19, 31), (31, 4), (31, 23), (31, 3), (0, 32), (23, 27), (19, 4), (3, 21), (3, 27),
      (4, 8), (21, 26), (21, 24), (4, 20), (3, 14), (8, 16), (36, 22), (32, 17), (8, 30), (27, 25), (35, 25), (14, 35),
      (27, 6), (0, 2), (17, 28), (2, 28), (17, 12), (28, 11), (28, 12), (6, 5), (25, 13), (25, 34), (6, 34), (6, 29),
      (25, 38), (34, 38), (38, 15), (38, 33), (38, 7), (38, 10), (15, 37), (33, 9), (29, 9), (33, 18), (9, 18), (9, 39),
      (2, 1), (0, 1)
  ];
}
