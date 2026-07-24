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
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.LabelStyle;

[Demo("Label Style", "Demos/Style")]
public class LabelStyleDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    // Create node and edge labels using different label style settings
    CreateSampleNodeLabels(graph);
    CreateSampleEdgeLabels(graph);

    ConfigureInteraction();

    await graphControl.FitGraphBounds();
  }

  static void CreateSampleNodeLabels(IGraph graph) {
    var n1 = graph.CreateNode(new RectD(-25, -100, 50, 200), CreateNodeStyle(Themes.PaletteOrange));
    // Add sample node labels to the first node, distributed evenly on the side and with different
    // background shapes
    graph.AddLabel(n1, "Rectangle Node Label", CreateNodeLabelParameter(new PointD(1, 0.2), new PointD(100, 0)),
        CreateNodeLabelStyle(shape : LabelShape.Rectangle));
    graph.AddLabel(n1, "Rounded Node Label", CreateNodeLabelParameter(new PointD(1, 0.4), new PointD(100, 0)),
        CreateNodeLabelStyle(shape : LabelShape.RoundRectangle, padding : 2));
    graph.AddLabel(n1, "Hexagon Node Label", CreateNodeLabelParameter(new PointD(1, 0.6), new PointD(100, 0)),
        // The hexagon background needs slightly larger padding at the sides
        CreateNodeLabelStyle(shape : LabelShape.Hexagon));
    graph.AddLabel(n1, "Pill Node Label", CreateNodeLabelParameter(new PointD(1, 0.8), new PointD(100, 0)),
        CreateNodeLabelStyle(shape : LabelShape.Pill));

    // Create two more nodes, the bottom one and the right one
    var n2 = graph.CreateNode(new RectD(275, 600, 50, 50));
    graph.SetStyle(n2, CreateNodeStyle(Themes.Palette14));
    var n3 = graph.CreateNode(new RectD(525, -100, 50, 200));
    graph.SetStyle(n3, CreateNodeStyle(Themes.Palette12));

    // Add three node labels to the right node showing different text clipping and text wrapping options
    graph.AddLabel(n3, "Wrapped and clipped label text",
        CreateNodeLabelParameter(new PointD(1, 0.2), new PointD(120, 0)),
        CreateNodeLabelStyle(Themes.Palette12, LabelShape.Pill, wrapping : TextWrapping.Wrap,
            trimming : TextTrimming.WordEllipsis, clipText : true), new SizeD(140, 25));

    graph.AddLabel(n3, "Un-wrapped but clipped label text",
        CreateNodeLabelParameter(new PointD(1, 0.5), new PointD(120, 0)),
        CreateNodeLabelStyle(Themes.Palette12, LabelShape.Pill, wrapping : TextWrapping.NoWrap,
            trimming : TextTrimming.None, clipText : true), new SizeD(140, 25));

    // For the last label, disable text clipping
    graph.AddLabel(n3, "Un-wrapped and un-clipped label text",
        CreateNodeLabelParameter(new PointD(1, 0.8), new PointD(120, 0)),
        CreateNodeLabelStyle(Themes.Palette12, LabelShape.Pill, wrapping : TextWrapping.NoWrap,
            trimming : TextTrimming.None, clipText : false), new SizeD(140, 25));
  }

  static void CreateSampleEdgeLabels(IGraph graph) {
    var edgeLabelModel = new SmartEdgeLabelModel { Angle = Math.PI / 2 };

    graph.EdgeDefaults.Labels.LayoutParameter = edgeLabelModel.CreateParameterFromCenter();
    graph.EdgeDefaults.Style = CreateEdgeStyle(Themes.Palette12);

    var edge1 = graph.CreateEdge(graph.Nodes[0], graph.Nodes[1]);
    graph.AddBend(edge1, new PointD(0, 400));

    // Add sample edge labels on the first edge segment, distributed evenly on the path and with different
    // background shapes
    graph.AddLabel(edge1, "Rectangle Edge Label\n" + "A second line of sample text.",
        edgeLabelModel.CreateParameterFromSource(0, 0, 0.2), CreateEdgeLabelStyle(shape : LabelShape.Rectangle));
    graph.AddLabel(edge1, "Rounded Edge Label\n" + "A second line of sample text.",
        edgeLabelModel.CreateParameterFromSource(0, 0, 0.4),
        // For the round rectangle, we can manually increase the padding around the text
        // using the padding property. By default, this would be just as tight as for
        // LabelShape.RECTANGLE, but in order to make sure that text is less likely to touch
        // the stroke of the round rectangle, we add 2 extra pixels.
        CreateEdgeLabelStyle(shape : LabelShape.RoundRectangle, padding : 2));
    graph.AddLabel(edge1, "Hexagon Edge Label\n" + "A second line of sample text.",
        edgeLabelModel.CreateParameterFromSource(0, 0, 0.6), CreateEdgeLabelStyle(shape : LabelShape.Hexagon));
    graph.AddLabel(edge1, "Pill Edge Label\n" + "A second line of sample text.",
        edgeLabelModel.CreateParameterFromSource(0, 0, 0.8), CreateEdgeLabelStyle(shape : LabelShape.Pill));

    // Add rotated edge labels on the second edge segment, distributed evenly and with different
    // background shapes
    graph.AddLabel(edge1, "Rotated Rectangle", edgeLabelModel.CreateParameterFromSource(1, 0, 0.2),
        CreateEdgeLabelStyle(Themes.Palette15, typeface : new Typeface("Monospace"), textSize : 16));
    graph.AddLabel(edge1, "Rotated Rounded Rectangle", edgeLabelModel.CreateParameterFromSource(1, 0, 0.4),
        CreateEdgeLabelStyle(Themes.Palette15, LabelShape.RoundRectangle,
            // For the round rectangle, we can manually increase the padding around the text
            // using the padding property. By default, this would be just as tight as for
            // LabelShape.RECTANGLE, but in order to make sure that text is less likely to touch
            // the stroke of the round rectangle, we add 2 extra pixels.
            2, new Typeface("Monospace"), 16));
    graph.AddLabel(edge1, "Rotated Hexagon", edgeLabelModel.CreateParameterFromSource(1, 0, 0.6),
        CreateEdgeLabelStyle(Themes.Palette15, LabelShape.Hexagon, typeface : new Typeface("Monospace"),
            textSize : 16));
    graph.AddLabel(edge1, "Rotated Pill", edgeLabelModel.CreateParameterFromSource(1, 0, 0.8),
        CreateEdgeLabelStyle(Themes.Palette15, LabelShape.Pill, typeface : new Typeface("Monospace"), textSize : 16));

    var edge2 = graph.CreateEdge(graph.Nodes[2], graph.Nodes[1]);
    graph.AddBend(edge2, new PointD(550, 625));

    // Add larger edge labels with different vertical and horizontal text alignment settings to the second edge
    graph.AddLabel(edge2, "Edge Label\nwith vertical text\nalignment at bottom",
        edgeLabelModel.CreateParameterFromSource(0, -20, 0.4),
        CreateEdgeLabelStyle(Themes.Palette12, LabelShape.RoundRectangle, 2,
            new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Bold, FontStretch.Normal),
            verticalAlignment : VerticalAlignment.Bottom),
        // Explicitly specify a preferred size for the label that is much larger than needed for the label's text
        new SizeD(180, 120));
    graph.AddLabel(edge2, "Edge Label\nwith vertical text\nalignment at top",
        edgeLabelModel.CreateParameterFromSource(0, 20, 0.4),
        CreateEdgeLabelStyle(Themes.Palette12, LabelShape.RoundRectangle, 2,
            new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Bold, FontStretch.Normal),
            verticalAlignment : VerticalAlignment.Top),
        // Explicitly specify a preferred size for the label that is much larger than needed for the label's text
        new SizeD(180, 120));
    graph.AddLabel(edge2, "Edge Label\nwith vertical center\nand horizontal left\ntext alignment",
        edgeLabelModel.CreateParameterFromSource(0, 20, 0.7),
        CreateEdgeLabelStyle(Themes.Palette12, LabelShape.RoundRectangle, 2,
            new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Bold, FontStretch.Normal),
            verticalAlignment : VerticalAlignment.Center, textAlignment : TextAlignment.Left),
        // Explicitly specify a preferred size for the label that is much larger than needed for the label's text
        new SizeD(180, 120));
    graph.AddLabel(edge2, "Edge Label\nwith vertical bottom\nand horizontal right\ntext alignment",
        edgeLabelModel.CreateParameterFromSource(0, -20, 0.7),
        CreateEdgeLabelStyle(Themes.Palette12, LabelShape.RoundRectangle, 2,
            new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Bold, FontStretch.Normal),
            verticalAlignment : VerticalAlignment.Bottom, textAlignment : TextAlignment.Right),
        // Explicitly specify a preferred size for the label that is much larger than needed for the label's text
        new SizeD(180, 120));
  }

  static INodeStyle CreateNodeStyle(Palette palette) {
    return new RectangleNodeStyle {
        Brush = palette.Fill, Pen = new Pen(palette.Stroke, 1.5), CornerStyle = CornerStyle.Round, CornerSize = 3.5
    };
  }

  static IEdgeStyle CreateEdgeStyle(Palette palette) {
    return new PolylineEdgeStyle {
        Pen = new Pen(palette.Stroke, 1.5), TargetArrow = new Arrow(brush : palette.Stroke, type : ArrowType.Triangle)
    };
  }

  static ILabelStyle CreateNodeLabelStyle(
      Palette? palette = null,
      LabelShape shape = LabelShape.Rectangle,
      double padding = 0,
      TextWrapping wrapping = TextWrapping.NoWrap,
      bool clipText = true,
      TextTrimming? trimming = null) {
    palette ??= Themes.Palette13;
    return new Graph.Styles.LabelStyle {
        Shape = shape,
        BackgroundBrush = palette.NodeLabelFill,
        BackgroundPen = null,
        TextSize = 14,
        TextBrush = palette.Text,
        Padding = new InsetsD(padding),
        TextWrapping = wrapping,
        VerticalTextAlignment = VerticalAlignment.Center,
        TextAlignment = TextAlignment.Center,
        ClipText = clipText,
        TextTrimming = trimming ?? TextTrimming.None
    };
  }

  /// <summary>
  ///   Creates and configures an edge label style.
  /// </summary>
  /// <param name="palette">The palette to use for the style's fills and stroke.</param>
  /// <param name="shape">The label shape for the background.</param>
  /// <param name="padding">Optional padding to account for special background shapes.</param>
  /// <param name="typeface">The font for the label text.</param>
  /// <param name="textSize">The size of the text.</param>
  /// <param name="verticalAlignment">The vertical text alignment.</param>
  /// <param name="textAlignment">The vertical text alignment.</param>
  static ILabelStyle CreateEdgeLabelStyle(
      Palette? palette = null,
      LabelShape shape = LabelShape.Rectangle,
      double padding = 0,
      Typeface? typeface = null,
      double textSize = 14,
      VerticalAlignment verticalAlignment = VerticalAlignment.Center,
      TextAlignment textAlignment = TextAlignment.Center) {
    palette ??= Themes.Palette13;
    typeface ??= new Typeface("Arial");
    return new Graph.Styles.LabelStyle {
        Shape = shape,
        BackgroundBrush = palette.EdgeLabelFill,
        BackgroundPen = null,
        Padding = new InsetsD(padding),
        Typeface = typeface.Value,
        TextSize = textSize,
        TextWrapping = TextWrapping.NoWrap,
        VerticalTextAlignment = verticalAlignment,
        TextAlignment = textAlignment
    };
  }

  /// <summary>
  ///   Creates a node label at the specified vertical ratio.
  /// </summary>
  /// <param name="layoutRatio">The ratio that describes the point on the node's layout relative to its upper-left corner.</param>
  /// <param name="layoutOffset">The absolute offset to apply to the point on the node after the ratio has been determined.</param>
  static ILabelModelParameter CreateNodeLabelParameter(PointD layoutRatio, PointD layoutOffset) {
    return FreeNodeLabelModel.Instance.CreateParameter(layoutRatio, layoutOffset, new PointD(0.5, 0.5));
  }

  private void ConfigureInteraction() {
    var inputMode = new GraphEditorInputMode {
        AllowCreateNode = false,
        AllowCreateEdge = false,
        AllowCreateBend = false,
        ShowHandleItems = GraphItemTypes.None,
        SelectableItems = GraphItemTypes.Label,
        MovableSelectedItems = GraphItemTypes.Label,
        DeletableItems = GraphItemTypes.None,
        ToolTipItems = GraphItemTypes.Label,
    };
    inputMode.EditLabelInputMode.QueryLabelEditing += (_, e) => {
      if (e.Owner != graphControl.Graph.Nodes[0]) {
        e.Cancel = true;
      }
    };
    inputMode.QueryItemToolTip += (_, e) => {
      if (e.Item is ILabel { Style: Graph.Styles.LabelStyle style } label) {
        var presenter = new ContentPresenter {
            Content = label,
            ContentTemplate = new FuncDataTemplate<ILabel>((label, nameScope) => {
              var panel = new StackPanel();
              panel.Children.Add(new TextBlock {
                  Text = $"Properties of {label.Text.Replace('\n', ' ')}", FontWeight = FontWeight.Bold,
              });
              var grid1 = new Grid {
                  ColumnDefinitions = new ColumnDefinitions("*,*"),
                  RowDefinitions = new RowDefinitions("Auto,Auto,Auto")
              };
              grid1.Children.Add(new TextBlock { Text = "Shape", [Grid.RowProperty] = 0, [Grid.ColumnProperty] = 0 });
              grid1.Children.Add(new TextBlock {
                  Text = style.Shape.ToString(), [Grid.RowProperty] = 0, [Grid.ColumnProperty] = 1
              });
              grid1.Children.Add(new TextBlock {
                  Text = "Background brush", [Grid.RowProperty] = 1, [Grid.ColumnProperty] = 0
              });
              grid1.Children.Add(new Rectangle {
                  Width = 60,
                  Stroke = Brushes.Black,
                  StrokeThickness = 1,
                  Fill = style.BackgroundBrush,
                  HorizontalAlignment = HorizontalAlignment.Left,
                  [Grid.RowProperty] = 1,
                  [Grid.ColumnProperty] = 1
              });
              grid1.Children.Add(new TextBlock { Text = "Padding", [Grid.RowProperty] = 2, [Grid.ColumnProperty] = 0 });
              grid1.Children.Add(new TextBlock {
                  Text = style.Padding.ToString(), [Grid.RowProperty] = 2, [Grid.ColumnProperty] = 1
              });
              panel.Children.Add(grid1);

              panel.Children.Add(new TextBlock {
                  Text = "Text properties", FontWeight = FontWeight.Bold, Margin = new Thickness(0, 15)
              });

              var grid2 = new Grid {
                  ColumnDefinitions = new ColumnDefinitions("*,*"),
                  RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto,Auto")
              };
              grid2.Children.Add(new TextBlock { Text = "Font", [Grid.RowProperty] = 0, [Grid.ColumnProperty] = 0 });
              grid2.Children.Add(new TextBlock {
                  Text = $"{style.Typeface.FontFamily}, {style.TextSize}",
                  [Grid.RowProperty] = 0,
                  [Grid.ColumnProperty] = 1
              });
              grid2.Children.Add(new TextBlock {
                  Text = "Text color", [Grid.RowProperty] = 1, [Grid.ColumnProperty] = 0
              });
              grid2.Children.Add(new Rectangle {
                  Width = 60,
                  Stroke = Brushes.Black,
                  StrokeThickness = 1,
                  Fill = style.TextBrush,
                  HorizontalAlignment = HorizontalAlignment.Left,
                  [Grid.RowProperty] = 1,
                  [Grid.ColumnProperty] = 1
              });
              grid2.Children.Add(new TextBlock {
                  Text = "Horizontal alignment", [Grid.RowProperty] = 2, [Grid.ColumnProperty] = 0
              });
              grid2.Children.Add(new TextBlock {
                  Text = style.TextAlignment.ToString(), [Grid.RowProperty] = 2, [Grid.ColumnProperty] = 1
              });
              grid2.Children.Add(new TextBlock {
                  Text = "Vertical alignment", [Grid.RowProperty] = 3, [Grid.ColumnProperty] = 0
              });
              grid2.Children.Add(new TextBlock {
                  Text = style.VerticalTextAlignment.ToString(), [Grid.RowProperty] = 3, [Grid.ColumnProperty] = 1
              });
              grid2.Children.Add(new TextBlock {
                  Text = "Wrapping", [Grid.RowProperty] = 4, [Grid.ColumnProperty] = 0
              });
              grid2.Children.Add(new TextBlock {
                  Text = style.TextWrapping.ToString(), [Grid.RowProperty] = 4, [Grid.ColumnProperty] = 1
              });
              panel.Children.Add(grid2);

              return new Border {
                  Padding = new Thickness(8),
                  Child = panel,
                  BorderBrush = Brushes.Black,
                  BorderThickness = new Thickness(1)
              };
            })
        };
        e.ToolTip = presenter;
      }
    };

    graphControl.InputMode = inputMode;
  }
}
