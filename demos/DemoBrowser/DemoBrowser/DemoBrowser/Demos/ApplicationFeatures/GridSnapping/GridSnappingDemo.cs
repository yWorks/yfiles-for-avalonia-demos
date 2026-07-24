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
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.DataBinding;
using yWorks.Graph.LabelModels;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.GridSnapping;

/// <summary>
///   Demonstrates how to use grid snapping to align graph elements on a configurable grid.
///   Nodes and bends snap to grid points or lines as they are dragged.
///   The grid appearance and snap behavior are fully configurable via the toolbar.
/// </summary>
[Demo("Grid Snapping", "Demos/ApplicationFeatures")]
public class GridSnappingDemo : DemoAppDemoBase
{
  private GridRenderer grid = null!;
  private GridInfo gridInfo = null!;

  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;

    InitializeGraph(graph);

    var geim = new GraphEditorInputMode();
    graphControl.InputMode = geim;

    BuildGraph(graph);

    graph.ApplyLayout(new HierarchicalLayout { MinimumLayerDistance = 70, NodeDistance = 70 });
    await graphControl.FitGraphBounds();

    graph.SetUndoEngineEnabled(true);

    InitializeSnapping(geim);
    InitializeGrid(geim);
    InitializeToolbar(geim);
  }

  /// <summary>
  ///   Configures default styles and label placement for this demo.
  /// </summary>
  private static void InitializeGraph(IGraph graph) {
    DemoStyles.InitDemoStyles(graph);
    graph.NodeDefaults.Size = new SizeD(40, 40);
    graph.NodeDefaults.Labels.LayoutParameter =
        new ExteriorNodeLabelModel { Margins = new InsetsD(5) }.CreateParameter(ExteriorNodeLabelModel.Position.Bottom);
    graph.EdgeDefaults.Labels.LayoutParameter =
        new EdgePathLabelModel { Distance = 5, AutoRotation = true }.CreateRatioParameter(0.5, EdgeSides.BelowEdge);
  }

  /// <summary>
  ///   Enables grid-only snapping: items snap to the grid instead of other graph elements.
  /// </summary>
  /// <param name="geim">The input mode to configure the snapping for.</param>
  private void InitializeSnapping(GraphEditorInputMode geim) {
    geim.SnapContext = new GraphSnapContext {
        SnappableItems = SnappableItems.None, GridSnappableItems = GridSnappableItems.All
    };
  }

  /// <summary>
  ///   Creates the grid info, adds the <see cref="GridRenderer"/> to the canvas background,
  ///   and wires up the snap constraint providers.
  /// </summary>
  /// <param name="geim">The input mode to configure the grid snapping for.</param>
  private void InitializeGrid(GraphEditorInputMode geim) {
    gridInfo = new GridInfo { HorizontalSpacing = 50, VerticalSpacing = 50 };

    grid = new GridRenderer { GridStyle = GridStyle.Dots, Pen = new Pen(new SolidColorBrush(Colors.Gray), 1) };

    graphControl.RenderTree.CreateElement(graphControl.RenderTree.BackgroundGroup, gridInfo, grid);

    var snapContext = geim.SnapContext;
    snapContext.NodeGridConstraintProvider = new GridConstraintProvider(gridInfo);
    snapContext.BendGridConstraintProvider = new GridConstraintProvider(gridInfo);
    snapContext.GridSnapType = GridSnapTypes.GridPoints;
  }

  /// <summary>
  ///   Adds toolbar controls for grid visibility, thickness, snap type, grid style, and color.
  /// </summary>
  /// <param name="geim">The input mode to configure the snapping for.</param>
  private void InitializeToolbar(GraphEditorInputMode geim) {
    var snapContext = geim.SnapContext;

    // Toggle grid visibility
    Toolbar.AddToggleButton("Show Grid", value => {
      grid.Visible = value;
      graphControl.Invalidate();
    }, initialState : true);

    // Thickness slider
    Toolbar.AddSlider("Thickness", min : 1, max : 5, initialValue : 1, step : 1, callback : thickness => {
      double actual = grid.GridStyle == GridStyle.Dots ? Math.Max(2, thickness) : thickness;
      grid.Pen = new Pen(grid.Pen.Brush, actual);
      graphControl.Invalidate();
    });

    // Snap type dropdown
    Toolbar.AddSelect("Snap Type",
        new[] {
            new SelectOption<GridSnapTypes>(GridSnapTypes.None, "None"),
            new SelectOption<GridSnapTypes>(GridSnapTypes.HorizontalLines, "Horizontal Lines"),
            new SelectOption<GridSnapTypes>(GridSnapTypes.VerticalLines, "Vertical Lines"),
            new SelectOption<GridSnapTypes>(GridSnapTypes.Lines, "Lines"),
            new SelectOption<GridSnapTypes>(GridSnapTypes.GridPoints, "Points"),
            new SelectOption<GridSnapTypes>(GridSnapTypes.All, "All"),
        }, snapType => snapContext.GridSnapType = snapType, initialValue : GridSnapTypes.GridPoints);

    // Grid style dropdown
    Toolbar.AddSelect("Grid Style",
        new[] {
            new SelectOption<GridStyle>(GridStyle.Dots, "Dots"),
            new SelectOption<GridStyle>(GridStyle.Lines, "Lines"),
            new SelectOption<GridStyle>(GridStyle.HorizontalLines, "Horizontal Lines"),
            new SelectOption<GridStyle>(GridStyle.VerticalLines, "Vertical Lines"),
            new SelectOption<GridStyle>(GridStyle.Crosses, "Crosses"),
        }, style => {
          grid.GridStyle = style;
          graphControl.Invalidate();
        }, initialValue : GridStyle.Dots);

    // Grid color dropdown
    Toolbar.AddSelect("Grid Color",
        new[] {
            new SelectOption<Color>(Colors.Black, "Black"),
            new SelectOption<Color>(Colors.Gray, "Gray"),
            new SelectOption<Color>(Colors.LightGray, "Light Gray"),
            new SelectOption<Color>(Colors.DarkOrchid, "Dark Orchid"),
            new SelectOption<Color>(Colors.Navy, "Navy"),
            new SelectOption<Color>(Colors.Teal, "Teal"),
            new SelectOption<Color>(Colors.Firebrick, "Firebrick"),
            new SelectOption<Color>(Colors.Sienna, "Sienna"),
        }, color => {
          grid.Pen = new Pen(new SolidColorBrush(color), grid.Pen.Thickness);
          graphControl.Invalidate();
        }, initialValue : Colors.Gray);
  }

  /// <summary>
  ///   Builds a sample graph.
  /// </summary>
  private static void BuildGraph(IGraph graph) {
    var graphData = new {
        NodeList = new[] {
            new GridNodeData(0, 5, null, false), new GridNodeData(1, 5, null, false),
            new GridNodeData(2, 5, null, false), new GridNodeData(3, -1, null, false),
            new GridNodeData(4, -1, null, false), new GridNodeData(5, -1, "Group 1", true),
        },
        EdgeList = new[] {
            new { Source = 0, Target = 1 }, new { Source = 0, Target = 2 }, new { Source = 2, Target = 3 },
            new { Source = 2, Target = 4 }, new { Source = 0, Target = 4 },
        }
    };

    var graphBuilder = new GraphBuilder(graph);

    var nodes = graphBuilder.CreateNodesSource(graphData.NodeList.Where(n => !n.IsGroup), item => item.Id);
    nodes.ParentIdProvider = item => item.ParentId >= 0 ? item.ParentId : (int?) null;

    var groups = graphBuilder.CreateGroupNodesSource(graphData.NodeList.Where(n => n.IsGroup), item => item.Id);
    groups.NodeCreator.CreateLabelBinding(item => item.Label);

    graphBuilder.CreateEdgesSource(graphData.EdgeList, item => item.Source, item => item.Target);

    graphBuilder.BuildGraph();
  }
}

internal sealed record GridNodeData(int Id, int ParentId, string? Label, bool IsGroup);
