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

using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.GraphDragAndDrop;

[Demo("Graph Drag and Drop", "Demos/Input")]
public sealed class GraphDragAndDropDemo : DemoAppDemoBase
{
  private GraphDropInputMode graphDropInputMode = null!;

  protected override async Task OnRunAsync() {
    // Enable folding
    var masterGraph = new DefaultGraph();
    var manager = new FoldingManager(masterGraph);
    var viewGraph = manager.CreateFoldingView().Graph;
    graphControl.Graph = viewGraph;

    masterGraph.SetUndoEngineEnabled(true);

    DemoStyles.InitDemoStyles(viewGraph, foldingEnabled : true);

    InitializeInputModes();
    await graphControl.FitGraphBounds();

    InitializeUI();
  }

  private void InitializeInputModes() {
    var mode = new GraphEditorInputMode {
        SnapContext = new GraphSnapContext {
            SnappableItems = SnappableItems.Node | SnappableItems.Edge,
            NodeDistance = 30,
            NodeToEdgeDistance = 20,
            SnapDistance = 10,
            GridSnapType = GridSnapTypes.All
        },
        NavigationInputMode = { AutoGroupNodeAlignmentPolicy = NodeAlignmentPolicy.TopRight }
    };

    graphDropInputMode = new GraphDropInputMode {
        SnappingEnabled = true, ShowPreview = true, AllowFolderNodeAsParent = false
    };
    mode.Add(graphDropInputMode);

    graphControl.InputMode = mode;
  }

  private void InitializeUI() {
    Toolbar.AddToggleButton("Preview", initialState : true, callback : value => {
      graphDropInputMode.ShowPreview = value;
      if (!value && graphDropInputMode.SnappingEnabled) {
        graphDropInputMode.SnappingEnabled = false;
      }
    });

    Toolbar.AddToggleButton("Snapping", initialState : true, callback : value => {
      graphDropInputMode.SnappingEnabled = value;
      if (value && !graphDropInputMode.ShowPreview) {
        graphDropInputMode.ShowPreview = true;
      }
    });

    Toolbar.AddToggleButton("Folders As Parents", initialState : false,
        callback : value => graphDropInputMode.AllowFolderNodeAsParent = value);

    // Build palette in sidebar
    if (Sidebar.Container is Panel sidebarPanel) {
      BuildPalette(sidebarPanel);
    }
  }

  private static void BuildPalette(Panel sidebarPanel) {
    sidebarPanel.Children.Add(new TextBlock {
        Text = "Drag graphs onto the canvas",
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(8, 8, 8, 4),
        FontWeight = FontWeight.Bold
    });

    // Create palette entries from the hardcoded graph data (matching graphs.json)
    var paletteGraphs = CreatePaletteGraphs();
    foreach (var (graph, label) in paletteGraphs) {
      AddPaletteItem(sidebarPanel, label, graph);
    }
  }

  /// <summary>
  ///   Creates the palette graphs.
  /// </summary>
  private static (IGraph, string)[] CreatePaletteGraphs() {
    // Graph 1: 3 nodes (Node 1, Node 2, Node 3) with 2 edges and bends
    var g1 = CreateFoldingGraph();
    DemoStyles.InitDemoStyles(g1, foldingEnabled : true);
    var n1 = g1.CreateNode(new RectD(0, 0, 60, 40));
    g1.AddLabel(n1, "Node 1");
    var n2 = g1.CreateNode(new RectD(0, 80, 60, 40));
    g1.AddLabel(n2, "Node 2");
    var n3 = g1.CreateNode(new RectD(120, 40, 60, 40));
    g1.AddLabel(n3, "Node 3");
    var e1 = g1.CreateEdge(n1, n3);
    g1.AddBend(e1, new PointD(90, 20));
    g1.AddBend(e1, new PointD(90, 60));
    var e2 = g1.CreateEdge(n2, n3);
    g1.AddBend(e2, new PointD(90, 100));
    g1.AddBend(e2, new PointD(90, 60));

    // Graph 2: Single group node
    var g2 = CreateFoldingGraph();
    DemoStyles.InitDemoStyles(g2, foldingEnabled : true);
    var group = g2.CreateGroupNode(null, new RectD(0, 0, 120, 100));
    g2.AddLabel(group, "Group 1");

    // Graph 3: Group with nodes and edges
    var g3 = CreateFoldingGraph();
    DemoStyles.InitDemoStyles(g3, foldingEnabled : true);
    var grp3 = g3.CreateGroupNode(null, new RectD(0, 0, 100, 100));
    g3.AddLabel(grp3, "Group 2");
    var n4 = g3.CreateNode(grp3, new RectD(20, 40, 60, 40));
    g3.AddLabel(n4, "Node 4");
    var n5 = g3.CreateNode(null, new RectD(150, 40, 60, 40));
    g3.AddLabel(n5, "Node 5");
    g3.CreateEdge(n4, n5);

    return [(g1, "3 nodes, 2 edges"), (g2, "Group node"), (g3, "Group + nodes")];
  }

  private static IGraph CreateFoldingGraph() {
    var master = new DefaultGraph();
    var manager = new FoldingManager(master);
    return manager.CreateFoldingView().Graph;
  }

  private static void AddPaletteItem(Panel panel, string label, IGraph graph) {
    var graphVisual = CreateGraphVisual(graph);

    var border = new Border {
        Child = new Viewbox {
            Child = graphVisual,
            Margin = new Thickness(8),
            Height = 150,
            Stretch = Stretch.Uniform
        },
        Background = Brushes.Transparent,
        BorderBrush = Brushes.Gray,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(4),
        Cursor = new Cursor(StandardCursorType.Hand),
        [ToolTip.TipProperty] = label
    };

    border.AddHandler(InputElement.PointerPressedEvent,
        (_, _) => DropInputMode.DoDragDropAsync(GraphDropInputMode.GraphDataFormat, graph, graphVisual));

    panel.Children.Add(border);
  }

  private static Control CreateGraphVisual(IGraph graph) {
    var graphControl = new GraphControl { Graph = graph };
    graphControl.UpdateContentBounds();
    var bounds = graphControl.ContentBounds;

    var cc = new ContextConfigurator(bounds);
    var renderContext = cc.CreateRenderContext(graphControl);
    var visualContent = graphControl.ExportContent(renderContext);

    return new VisualGroup {
        RenderTransformOrigin = RelativePoint.TopLeft,
        RenderTransform = new TranslateTransform(2 - bounds.X, 2 - bounds.Y),
        Children = { visualContent },
        Width = bounds.Width + 4,
        Height = bounds.Height + 4,
    };
  }

  protected override void OnCancelled() {
    base.OnCancelled();
    graphDropInputMode = null!;
  }
}
