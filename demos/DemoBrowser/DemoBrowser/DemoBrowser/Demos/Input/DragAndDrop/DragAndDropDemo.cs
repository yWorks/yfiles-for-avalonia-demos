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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.PortLocationModels;
using yWorks.Graph.Styles;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;
using Color = Avalonia.Media.Color;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.DragAndDrop;

[Demo("Drag and Drop", "Demos/Input")]
public sealed class DragAndDropDemo : DemoAppDemoBase
{
  private GraphEditorInputMode mode = null!;

  protected override async Task OnRunAsync() {
    InitializeGraph();
    InitializeInteraction();
    BuildGraph();

    var layout = new HierarchicalLayout {
        MinimumLayerDistance = 50,
        DefaultEdgeDescriptor = { MinimumFirstSegmentLength = 25, MinimumLastSegmentLength = 25 }
    };
    graph.ApplyLayout(layout);

    graph.SetUndoEngineEnabled(true);
    await graphControl.FitGraphBounds();
    graphControl.Zoom = 1.5;

    InitializeUI();
  }

  private void InitializeGraph() {
    DemoStyles.InitDemoStyles(graph);

    graph.NodeDefaults.Size = new SizeD(80, 40);

    graph.NodeDefaults.Ports.Style = new ShapePortStyle {
        Brush = Brushes.DarkBlue, Pen = new Pen(Brushes.CornflowerBlue).ToImmutable(), Shape = ShapeNodeShape.Ellipse
    };

    graph.NodeDefaults.Labels.Style = new LabelStyle {
        BackgroundBrush = new SolidColorBrush(Color.Parse("#ffc499")),
        TextBrush = new SolidColorBrush(Color.Parse("#662b00")),
        Padding = new InsetsD(5),
        Shape = LabelShape.RoundRectangle
    };
    graph.NodeDefaults.Labels.LayoutParameter = FreeNodeLabelModel.Center;

    graph.EdgeDefaults.Ports.Style = new ShapePortStyle {
        Brush = Brushes.DarkBlue, Pen = new Pen(Brushes.CornflowerBlue).ToImmutable(), Shape = ShapeNodeShape.Ellipse
    };

    graph.EdgeDefaults.Labels.Style = new LabelStyle {
        BackgroundBrush = new SolidColorBrush(Color.Parse("#c2aa99")),
        TextBrush = new SolidColorBrush(Color.Parse("#662b00")),
        Padding = new InsetsD(5),
        Shape = LabelShape.RoundRectangle
    };
    graph.EdgeDefaults.Labels.LayoutParameter = new SmartEdgeLabelModel().CreateParameterFromSource(0);
  }

  private void InitializeInteraction() {
    mode = new GraphEditorInputMode {
        SnapContext =
            new GraphSnapContext {
                SnappableItems = SnappableItems.Node | SnappableItems.Edge,
                NodeDistance = 30,
                NodeToEdgeDistance = 20,
                SnapDistance = 10,
                GridSnapType = GridSnapTypes.All
            },
        NodeDropInputMode =
            new NodeDropInputMode {
                ShowPreview = true,
                SnappingEnabled = false,
                Enabled = true,
                IsGroupNodePredicate = node => node.Style is GroupNodeStyle
            },
        LabelDropInputMode =
            new LabelDropInputMode {
                ShowPreview = true, SnappingEnabled = false, Enabled = true, UseLocationForParameter = true
            },
        PortDropInputMode = new PortDropInputMode {
            ShowPreview = true,
            SnappingEnabled = false,
            Enabled = true,
            UseLocationForParameter = true,
            IsValidPortOwnerPredicate = portOwner => portOwner is INode
        }
    };

    mode.Add(new EdgeDropInputMode());

    graphControl.InputMode = mode;
  }

  private void BuildGraph() {
    var node0 = graph.CreateNode();
    graph.AddLabel(node0, "Node Label");

    var node1 = graph.CreateNode();
    var node2 = graph.CreateNode();
    var node3 = graph.CreateNode();

    graph.CreateEdge(node0, node1);
    graph.CreateEdge(node0, node2);
    graph.CreateEdge(node2, node3);
  }

  private void InitializeUI() {
    Toolbar.AddToggleButton("Preview Snapping", initialState : false,
        callback : value => { mode.NodeDropInputMode.SnappingEnabled = value; });

    // Build the drag-and-drop palette in the sidebar
    if (Sidebar.Container is Panel sidebarPanel) {
      BuildPalette(sidebarPanel);
    }
  }

  /// <summary>
  ///   Populates the sidebar with draggable palette items for nodes, labels, ports, and edges.
  /// </summary>
  private static void BuildPalette(Panel sidebarPanel) {
    sidebarPanel.Children.Add(new TextBlock {
        Text = "Drag items onto the canvas",
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(8, 8, 8, 4),
        FontWeight = FontWeight.Bold
    });

    AddSection(sidebarPanel, "Nodes");

    var groupLabelStyle = new LabelStyle { TextBrush = Brushes.White };
    var groupNode = new SimpleNode { Layout = new RectD(0, 0, 80, 80), Style = DemoStyles.CreateDemoGroupStyle() };
    var groupLabel =
        new SimpleLabel(groupNode, "Group Node", new GroupNodeLabelModel().CreateTabBackgroundParameter()) {
            Style = groupLabelStyle
        };
    groupNode.Labels = [groupLabel];
    AddPaletteItem(sidebarPanel, "Group Node", groupNode, 80);

    var demoNode = new SimpleNode { Layout = new RectD(0, 0, 60, 40), Style = DemoStyles.CreateDemoNodeStyle() };
    AddPaletteItem(sidebarPanel, "Demo Node", demoNode, 40);

    var shapeNode = new SimpleNode {
        Layout = new RectD(0, 0, 60, 40),
        Style = new ShapeNodeStyle {
            Shape = ShapeNodeShape.RoundRectangle,
            Brush = new SolidColorBrush(Color.Parse("#ff8c00")),
            Pen = new Pen(new SolidColorBrush(Color.Parse("#ff8c00"))).ToImmutable()
        }
    };
    AddPaletteItem(sidebarPanel, "Shape Node", shapeNode, 40);

    var arrowNode = new SimpleNode {
        Layout = new RectD(0, 0, 60, 40),
        Style = new ArrowNodeStyle { Brush = new SolidColorBrush(Color.Parse("#ff8c00")) }
    };
    AddPaletteItem(sidebarPanel, "Arrow Node", arrowNode, 40);

    AddSection(sidebarPanel, "Ports");

    var portOwnerNode = new SimpleNode { Layout = new RectD(0, 0, 60, 40) };
    var port = new SimplePort {
        Owner = portOwnerNode,
        LocationParameter = FreeNodePortLocationModel.Center,
        Style = new ShapePortStyle {
            Brush = Brushes.DarkBlue,
            Pen = new Pen(Brushes.CornflowerBlue).ToImmutable(),
            Shape = ShapeNodeShape.Ellipse
        }
    };
    AddPaletteItem(sidebarPanel, "Port", port, 10);

    AddSection(sidebarPanel, "Labels");

    var nodeLabelStyle = new LabelStyle {
        BackgroundBrush = new SolidColorBrush(Color.Parse("#ffc499")),
        TextBrush = new SolidColorBrush(Color.Parse("#662b00")),
        Padding = new InsetsD(5),
        Shape = LabelShape.RoundRectangle
    };
    var nodeLabel = new SimpleLabel {
        Owner = portOwnerNode, Text = "Node Label", LayoutParameter = FreeNodeLabelModel.Center, Style = nodeLabelStyle
    };
    nodeLabel.PreferredSize = nodeLabelStyle.Renderer.GetPreferredSize(nodeLabel, nodeLabelStyle);
    AddPaletteItem(sidebarPanel, "Node Label", nodeLabel, nodeLabel.PreferredSize.Height);

    var dummyEdge = new SimpleEdge {
        Style = VoidEdgeStyle.Instance, SourcePort = new SimplePort(), TargetPort = new SimplePort()
    };
    var edgeLabelStyle = new LabelStyle {
        BackgroundBrush = new SolidColorBrush(Color.Parse("#c2aa99")),
        TextBrush = new SolidColorBrush(Color.Parse("#662b00")),
        Padding = new InsetsD(5),
        Shape = LabelShape.RoundRectangle
    };
    var edgeLabel = new SimpleLabel {
        Owner = dummyEdge,
        Text = "Edge Label",
        LayoutParameter = FreeEdgeLabelModel.Instance.CreateParameter(),
        Style = edgeLabelStyle
    };
    edgeLabel.PreferredSize = edgeLabelStyle.Renderer.GetPreferredSize(edgeLabel, edgeLabelStyle);
    AddPaletteItem(sidebarPanel, "Edge Label", edgeLabel, edgeLabel.PreferredSize.Height);

    var portLabelStyle = new LabelStyle {
        BackgroundBrush = new SolidColorBrush(Color.Parse("#e0d5cc")),
        TextBrush = new SolidColorBrush(Color.Parse("#662b00")),
        Padding = new InsetsD(5),
        Shape = LabelShape.RoundRectangle
    };
    var portLabel = new SimpleLabel {
        Owner = port, Text = "Port Label", LayoutParameter = FreePortLabelModel.Center, Style = portLabelStyle
    };
    portLabel.PreferredSize = portLabelStyle.Renderer.GetPreferredSize(portLabel, portLabelStyle);
    AddPaletteItem(sidebarPanel, "Port Label", portLabel, portLabel.PreferredSize.Height);

    AddSection(sidebarPanel, "Edges");

    var edgeDefault = new SimpleEdge { Style = new PolylineEdgeStyle { TargetArrow = new Arrow(ArrowType.Triangle) } };
    AddPaletteItem(sidebarPanel, "Default Edge", edgeDefault, 40);

    var edgeBidirectional = new SimpleEdge {
        Style = new PolylineEdgeStyle {
            SourceArrow = new Arrow(ArrowType.Triangle), TargetArrow = new Arrow(ArrowType.Triangle)
        }
    };
    AddPaletteItem(sidebarPanel, "Bidirectional Edge", edgeBidirectional, 40);

    var edgeDashed = new SimpleEdge {
        Style = new PolylineEdgeStyle { Pen = new Pen(Brushes.Gray, 2) { DashStyle = DashStyle.Dash }.ToImmutable() }
    };
    AddPaletteItem(sidebarPanel, "Dashed Edge", edgeDashed, 40);
  }

  private static void AddSection(Panel panel, string title) {
    panel.Children.Add(new TextBlock {
        Text = title, Margin = new Thickness(8, 8, 8, 2), FontWeight = FontWeight.SemiBold, Foreground = Brushes.Gray
    });
  }

  private static void AddPaletteItem(Panel panel, string tooltip, IModelItem modelItem, double height) {
    var graphVisual = CreateGraphVisual(CreatePaletteGraph(modelItem));
    var border = new Border {
        Child = new Viewbox {
            Child = graphVisual,
            ClipToBounds = false,
            Margin = new Thickness(4),
            Height = height,
            Stretch = Stretch.Uniform
        },
        Background = Brushes.Transparent,
        BorderBrush = Brushes.Gray,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(4),
        Cursor = new Cursor(StandardCursorType.Hand)
    };
    ToolTip.SetTip(border, new TextBlock { Text = tooltip });
    border.AddHandler(InputElement.PointerPressedEvent, (_, _) => StartDrag(modelItem, graphVisual));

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
        RenderTransform = new TranslateTransform(1 - bounds.X, 1 - bounds.Y),
        Children = { visualContent },
        Width = bounds.Width + 2,
        Height = bounds.Height + 2
    };
  }

  private static IGraph CreatePaletteGraph(IModelItem item) {
    var graph = new DefaultGraph();

    switch (item) {
      case INode originalNode:
        AddPaletteNode(graph, originalNode);
        break;
      case IEdge originalEdge:
        AddPaletteEdge(graph, originalEdge);
        break;
      case ILabel originalLabel:
        AddPaletteLabel(graph, originalLabel);
        break;
      case IPort originalPort:
        AddPalettePort(graph, originalPort);
        break;
    }

    return graph;
  }

  private static void AddPaletteNode(IGraph graph, INode prototype) {
    var node = graph.CreateNode(prototype.Layout.ToRectD(), prototype.Style, prototype.Tag);
    foreach (var label in prototype.Labels) {
      graph.AddLabel(node, label.Text, label.LayoutParameter, label.Style, label.PreferredSize, label.Text);
    }
  }

  private static void AddPaletteEdge(IGraph graph, IEdge prototype) {
    var n1 = graph.CreateNode(new RectD(0, 10, 0, 0), VoidNodeStyle.Instance);
    var n2 = graph.CreateNode(new RectD(50, 40, 0, 0), VoidNodeStyle.Instance);
    var edge = graph.CreateEdge(n1, n2, prototype.Style, prototype.Tag);
    graph.AddBend(edge, new PointD(25, 10));
    graph.AddBend(edge, new PointD(25, 40));
  }

  private static void AddPaletteLabel(IGraph graph, ILabel prototype) {
    var node = graph.CreateNode(new RectD(0, 10, 0, 0), VoidNodeStyle.Instance);
    ILabelOwner labelOwner = prototype.Owner switch {
        IPort => graph.AddPort(node, style : VoidPortStyle.Instance),
        IEdge => graph.CreateEdge(node, node, VoidEdgeStyle.Instance),
        _ => node
    };
    graph.AddLabel(labelOwner, prototype.Text, prototype.LayoutParameter, prototype.Style,
        prototype.PreferredSize, prototype.Tag);
  }

  private static void AddPalettePort(IGraph graph, IPort prototype) {
    var node = graph.CreateNode(new RectD(0, 10, 0, 0), VoidNodeStyle.Instance);
    IPortOwner portOwner = prototype.Owner is IEdge ? graph.CreateEdge(node, node, VoidEdgeStyle.Instance) : node;
    graph.AddPort(portOwner, style : prototype.Style);
  }

  private static void StartDrag(IModelItem item, Control draggedElement) {
    var dataFormat = item switch {
        INode => NodeDropInputMode.NodeDataFormat,
        IEdge => EdgeDropInputMode.EdgeDataFormat,
        ILabel => LabelDropInputMode.LabelDataFormat,
        IPort => PortDropInputMode.PortDataFormat,
        _ => throw new ArgumentOutOfRangeException(nameof(item), item, null)
    };
    DropInputMode.DoDragDropAsync(dataFormat, item, draggedElement);
  }

  protected override void OnCancelled() {
    base.OnCancelled();
    mode = null!;
  }
}
