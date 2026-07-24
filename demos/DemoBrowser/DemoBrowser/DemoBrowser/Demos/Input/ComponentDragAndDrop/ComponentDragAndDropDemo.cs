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

using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.GraphDragAndDrop;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ComponentDragAndDrop;

[Demo("Component Drag and Drop", "Demos/Input")]
public class ComponentDragAndDropDemo : DemoAppDemoBase
{
  private ClearAreaLayoutHelper? layoutHelper;
  private bool keepComponents;
  private int componentCount;

  protected override async Task OnRunAsync() {
    InitializeGraph();
    InitializeInputModes();
    BuildSampleGraph();
    await graphControl.FitGraphBounds();
    InitializeUI();
  }

  private void InitializeGraph() {
    var brush = new SolidColorBrush(Color.Parse("#c1c1c1"));
    graph.NodeDefaults.Style = new ShapeNodeStyle { Shape = ShapeNodeShape.Ellipse, Brush = brush, Pen = null };
    graph.EdgeDefaults.Style = new PolylineEdgeStyle { Pen = new Pen(brush, 5).ToImmutable() };
  }

  private void InitializeInputModes() {
    var mode = new GraphEditorInputMode { FocusableItems = GraphItemTypes.None };

    // Assign component ID to newly interactively created nodes
    mode.NodeCreated += (_, args) => args.Item.Tag = componentCount++;

    // Match edge style to the component color when both endpoints share the same component
    mode.CreateEdgeInputMode.EdgeCreated += (_, args) => {
      var edge = args.Item;
      var sourceTag = edge.GetSourceNode()?.Tag;
      var targetTag = edge.GetTargetNode()?.Tag;
      if (sourceTag != null && targetTag != null && sourceTag.Equals(targetTag) &&
          edge.GetSourceNode().Style is ShapeNodeStyle nodeStyle) {
        graph.SetStyle(edge, new PolylineEdgeStyle { Pen = new Pen(nodeStyle.Brush, 5).ToImmutable() });
      }
    };

    // Select the entire component when a node or same-component edge is selected
    var deleting = false;
    mode.DeletingSelection += (_, _) => deleting = true;
    mode.DeletedSelection += (_, _) => deleting = false;

    graphControl.Selection.ItemAdded += (_, args) => {
      if (!deleting) {
        OnSelectionChanged(args.Item, true);
      }
    };
    graphControl.Selection.ItemRemoved += (_, args) => {
      if (!deleting) {
        OnSelectionChanged(args.Item, false);
      }
    };

    // Configure move modes to use ClearAreaLayout during drag
    ConfigureMoveInputMode(mode.MoveSelectedItemsInputMode);
    ConfigureMoveInputMode(mode.MoveUnselectedItemsInputMode);

    // Add the graph drop input mode for palette drops
    var graphDropMode = new GraphDropInputMode();
    graphDropMode.DragEntered += (_, _) => {
      if (graphDropMode.DropData is IGraph droppedGraph) {
        layoutHelper = new ClearAreaLayoutHelper(graphControl, droppedGraph.Nodes.ToList(), keepComponents);
        layoutHelper.InitializeLayout();
      }
    };
    graphDropMode.DragOver += (_, _) => {
      if (layoutHelper != null) {
        layoutHelper.Location = graphDropMode.PointerPosition.ToPointD();
        layoutHelper.RunLayout();
      }
    };
    graphDropMode.ItemCreated += (_, args) => {
      if (layoutHelper != null && args.Item is IGraph droppedGraph) {
        layoutHelper.Location = graphDropMode.DropLocation;
        layoutHelper.Component = droppedGraph.Nodes.ToList();
        foreach (var node in droppedGraph.Nodes) {
          node.Tag = componentCount;
        }

        componentCount++;
        layoutHelper.FinishLayout();
      }
    };
    graphDropMode.DragLeft += (_, _) => layoutHelper?.CancelLayout();
    mode.Add(graphDropMode);

    graphControl.InputMode = mode;
  }

  private void ConfigureMoveInputMode(MoveInputMode moveMode) {
    moveMode.DragStarted += (_, _) => {
      var nodes = moveMode.AffectedItems.OfType<INode>().ToList();
      layoutHelper = new ClearAreaLayoutHelper(graphControl, nodes, keepComponents);
      layoutHelper.InitializeLayout();
    };
    moveMode.Dragged += (_, _) => {
      if (layoutHelper != null) {
        layoutHelper.Location = graphControl.LastPointerEvent.Location.ToPointD();
        layoutHelper.RunLayout();
      }
    };
    moveMode.DragFinished += (_, _) => {
      if (layoutHelper != null) {
        layoutHelper.Location = graphControl.LastPointerEvent.Location.ToPointD();
        layoutHelper.Component = moveMode.AffectedItems.OfType<INode>().ToList();
        layoutHelper.FinishLayout();
      }
    };
    moveMode.DragCanceled += (_, _) => layoutHelper?.CancelLayout();
  }

  private void OnSelectionChanged(IModelItem item, bool selected) {
    int? componentId = null;
    if (item is INode node) {
      componentId = node.Tag is int id ? id : null;
    } else if (item is IEdge edge) {
      var src = edge.GetSourceNode()?.Tag;
      var tgt = edge.GetTargetNode()?.Tag;
      if (src != null && src.Equals(tgt)) {
        componentId = src as int?;
      }
    }

    if (componentId.HasValue) {
      var componentNodes = graphControl.Graph.Nodes.Where(n => n.Tag is int id && id == componentId.Value).ToList();

      foreach (var n in componentNodes) {
        SetSelected(n, selected);
        foreach (var edge in graphControl.Graph.EdgesAt(n)) {
          if (componentNodes.Contains(edge.GetSourceNode()) && componentNodes.Contains(edge.GetTargetNode())) {
            foreach (var bend in edge.Bends) {
              SetSelected(bend, selected);
            }
            SetSelected(edge, selected);
          }
        }
      }
    }
  }

  private void SetSelected(IModelItem item, bool selected) {
    if (selected) {
      graphControl.Selection.Add(item);
    } else {
      graphControl.Selection.Remove(item);
    }
  }

  private void BuildSampleGraph() {
    // Hub component (star, gray)
    var defaultSize = graph.NodeDefaults.Size;
    var nodePositions = new[] {
        new PointD(35, -15), new PointD(85, 35), new PointD(35, 85), new PointD(-15, 35), new PointD(35, 35)
    };
    // Tag all as component 0
    var nodes = nodePositions.Select(p => graph.CreateNode(new RectD(p, defaultSize), tag : 0)).ToArray();
    graph.CreateEdge(nodes[0], nodes[4]);
    graph.CreateEdge(nodes[1], nodes[4]);
    graph.CreateEdge(nodes[2], nodes[4]);
    graph.CreateEdge(nodes[3], nodes[4]);

    // Triangle component (gray)
    var triPositions = new[] { new PointD(35 + 200, -15), new PointD(-15 + 200, 71.6), new PointD(85 + 200, 71.6) };
    var triNodes = triPositions.Select(p => graph.CreateNode(new RectD(p, defaultSize), tag : 1)).ToArray();
    graph.CreateEdge(triNodes[0], triNodes[1]);
    graph.CreateEdge(triNodes[0], triNodes[2]);
    graph.CreateEdge(triNodes[1], triNodes[2]);

    componentCount = 2;
    graph.SetUndoEngineEnabled(true);
  }

  private void InitializeUI() {
    Toolbar.AddToggleButton("Keep Components", initialState : false,
        callback : value => keepComponents = value);

    // Build palette
    if (Sidebar.Container is Panel sidebarPanel) {
      BuildPalette(sidebarPanel);
    }
  }

  private static void BuildPalette(Panel sidebarPanel) {
    sidebarPanel.Children.Add(new TextBlock {
        Text = "Drag components onto the canvas",
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(8),
        FontWeight = FontWeight.Bold
    });

    var componentData = new[] {
        (Color.Parse("#76b041"), "Hub"), (Color.Parse("#ffc914"), "Cycle"), (Color.Parse("#2d728f"), "Fan"),
        (Color.Parse("#ff6c00"), "Triangle")
    };

    foreach (var (color, name) in componentData) {
      var graph = CreateComponentGraph(color, name);
      AddPaletteItem(sidebarPanel, name, graph, 100);
    }
  }

  private static void AddPaletteItem(Panel panel, string label, IGraph graph, double maxSize) {
    var graphVisual = CreateGraphVisual(graph);

    var border = new Border {
        Child = new Viewbox {
            Child = graphVisual,
            ClipToBounds = false,
            Margin = new Thickness(8),
            Height = maxSize,
            Stretch = Stretch.Uniform
        },
        Background = Brushes.Transparent,
        BorderBrush = Brushes.Gray,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(4),
        Cursor = new Cursor(StandardCursorType.Hand)
    };
    ToolTip.SetTip(border, new TextBlock { Text = label });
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
        Transform = new TranslateTransform(2 - bounds.X, 2 - bounds.Y),
        Children = { visualContent },
        Width = bounds.Width + 4,
        Height = bounds.Height + 4
    };
  }

  private static IGraph CreateComponentGraph(Color color, string label) {
    var graph = new DefaultGraph();
    var brush = new SolidColorBrush(color);
    graph.NodeDefaults.Style = new ShapeNodeStyle { Shape = ShapeNodeShape.Ellipse, Brush = brush, Pen = null };
    graph.EdgeDefaults.Style = new PolylineEdgeStyle { Pen = new Pen(brush, 5).ToImmutable() };

    var defaultSize = graph.NodeDefaults.Size;
    if (label.StartsWith("Hub")) {
      var positions = new[] {
          new PointD(35, -15), new PointD(85, 35), new PointD(35, 85), new PointD(-15, 35), new PointD(35, 35)
      };
      var nodes = positions.Select(p => graph.CreateNode(new RectD(p + new PointD(0, +15), defaultSize))).ToArray();
      for (var i = 0; i < 4; i++) {
        graph.CreateEdge(nodes[i], nodes[4]);
      }
    } else if (label.StartsWith("Cycle")) {
      var positions = new[] { new PointD(-15, -15), new PointD(85, -15), new PointD(85, 85), new PointD(-15, 85) };
      var nodes = positions.Select(p => graph.CreateNode(new RectD(p, defaultSize))).ToArray();
      for (var i = 0; i < 4; i++) {
        graph.CreateEdge(nodes[i], nodes[(i + 1) % 4]);
      }
    } else if (label.StartsWith("Fan")) {
      var positions = new[] { new PointD(35, -15), new PointD(-15, 71.6), new PointD(85, 71.6), new PointD(35, 42.7) };
      var nodes = positions.Select(p => graph.CreateNode(new RectD(p, defaultSize))).ToArray();
      for (var i = 0; i < 3; i++) {
        graph.CreateEdge(nodes[i], nodes[3]);
      }
    } else {
      // Triangle
      var positions = new[] { new PointD(35, -15), new PointD(-15, 71.6), new PointD(85, 71.6) };
      var nodes = positions.Select(p => graph.CreateNode(new RectD(p, defaultSize))).ToArray();
      graph.CreateEdge(nodes[0], nodes[1]);
      graph.CreateEdge(nodes[0], nodes[2]);
      graph.CreateEdge(nodes[1], nodes[2]);
    }

    return graph;
  }

  protected override void OnCancelled() {
    base.OnCancelled();
    layoutHelper = null;
  }
}
