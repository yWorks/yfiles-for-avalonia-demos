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
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomDragAndDrop;

[Demo("Custom Drag and Drop", "Demos/Input")]
public class CustomDragAndDropDemo : DemoAppDemoBase
{
  private const int PaletteSize = 15;

  protected override async Task OnRunAsync() {
    InitializeInputModes();
    InitializeStyles(graph);
    CreateSampleGraph(graph);

    await graphControl.FitGraphBounds();

    // Enable undo and redo
    graph.SetUndoEngineEnabled(true);

    InitializeUI();
  }

  private void InitializeInputModes() {
    var graphEditorInputMode = new GraphEditorInputMode();
    // Add the color drop input mode that handles dropping colors onto nodes and edges
    graphEditorInputMode.Add(new ColorDropInputMode());
    graphControl.InputMode = graphEditorInputMode;
  }

  private static void InitializeStyles(IGraph graph) {
    graph.NodeDefaults.Size = new SizeD(50, 50);
    graph.NodeDefaults.ShareStyleInstance = false;
    graph.NodeDefaults.Style = new ShapeNodeStyle {
        Shape = ShapeNodeShape.Ellipse, Brush = Brushes.DarkGray, Pen = new Pen(Brushes.White, 0).ToImmutable()
    };
    graph.EdgeDefaults.ShareStyleInstance = false;
    graph.EdgeDefaults.Style = new PolylineEdgeStyle { Pen = new Pen(Brushes.DarkGray, 5).ToImmutable() };
  }

  /// <summary>
  ///   Creates the sample graph with a network topology of nodes and edges.
  /// </summary>
  private static void CreateSampleGraph(IGraph graph) {
    // A simple connected graph that exercises the color-drop feature
    var positions = new[] {
        new PointD(100, 100), new PointD(250, 50), new PointD(400, 100), new PointD(550, 50), new PointD(550, 200),
        new PointD(400, 250), new PointD(250, 250), new PointD(100, 200), new PointD(325, 150), new PointD(475, 150)
    };
    var defaultSize = graph.NodeDefaults.Size;
    var nodes = new INode[positions.Length];
    for (int i = 0; i < positions.Length; i++) {
      nodes[i] = graph.CreateNode(new RectD(positions[i], defaultSize));
    }

    graph.CreateEdge(nodes[0], nodes[1]);
    graph.CreateEdge(nodes[1], nodes[2]);
    graph.CreateEdge(nodes[2], nodes[3]);
    graph.CreateEdge(nodes[3], nodes[4]);
    graph.CreateEdge(nodes[4], nodes[5]);
    graph.CreateEdge(nodes[5], nodes[6]);
    graph.CreateEdge(nodes[6], nodes[7]);
    graph.CreateEdge(nodes[7], nodes[0]);
    graph.CreateEdge(nodes[8], nodes[0]);
    graph.CreateEdge(nodes[8], nodes[2]);
    graph.CreateEdge(nodes[8], nodes[5]);
    graph.CreateEdge(nodes[8], nodes[7]);
    graph.CreateEdge(nodes[9], nodes[2]);
    graph.CreateEdge(nodes[9], nodes[4]);
  }

  private void InitializeUI() {
    Toolbar.AddButton("Undo", () => GraphCommands.Undo.Execute(null));
    Toolbar.AddButton("Redo", () => GraphCommands.Redo.Execute(null));

    if (Sidebar.Container is not Panel sidebarPanel) return;

    var header = new TextBlock {
        Text = "Drag a color onto a node or edge",
        FontWeight = FontWeight.Bold,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(8, 8, 8, 4)
    };
    sidebarPanel.Children.Add(header);

    // Generate palette of 15 evenly-spaced hue colors
    var colorsPanel = new WrapPanel { Margin = new Thickness(4) };

    foreach (var color in GenerateColors(PaletteSize, 100, 50)) {
      colorsPanel.Children.Add(CreatePaletteEntry(color));
    }

    sidebarPanel.Children.Add(colorsPanel);
  }

  /// <summary>
  ///   Generates <paramref name="count"/> evenly-distributed hue colors at the given
  ///   saturation and lightness (in percent).
  /// </summary>
  private static Color[] GenerateColors(int count, int saturation, int lightness) {
    var colors = new Color[count];
    for (int i = 0; i < count; i++) {
      double hue = 360.0 / count * i;
      colors[i] = HslToColor(hue, saturation / 100.0, lightness / 100.0);
    }
    return colors;
  }

  /// <summary>
  ///   Converts an HSL color to an Avalonia <see cref="Color"/>.
  /// </summary>
  private static Color HslToColor(double h, double s, double l) {
    double c = (1.0 - Math.Abs(2.0 * l - 1.0)) * s;
    double x = c * (1.0 - Math.Abs((h / 60.0) % 2.0 - 1.0));
    double m = l - c / 2.0;

    double r, g, b;
    if (h < 60) {
      r = c;
      g = x;
      b = 0;
    } else if (h < 120) {
      r = x;
      g = c;
      b = 0;
    } else if (h < 180) {
      r = 0;
      g = c;
      b = x;
    } else if (h < 240) {
      r = 0;
      g = x;
      b = c;
    } else if (h < 300) {
      r = x;
      g = 0;
      b = c;
    } else {
      r = c;
      g = 0;
      b = x;
    }

    return Color.FromRgb((byte) ((r + m) * 255), (byte) ((g + m) * 255), (byte) ((b + m) * 255));
  }

  private static Border CreatePaletteEntry(Color color) {
    var circle = new Border {
        Width = 30,
        Height = 30,
        CornerRadius = new CornerRadius(15),
        Background = new SolidColorBrush(color),
        BorderBrush = Brushes.White,
        BorderThickness = new Thickness(2),
        Margin = new Thickness(2)
    };

    var entry = new Border {
        Width = 50,
        Height = 50,
        Cursor = new Cursor(StandardCursorType.Hand),
        Child = circle,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center
    };

    entry.AddHandler(InputElement.PointerPressedEvent, (_, _) => DropInputMode.DoDragDropAsync(ColorDropInputMode.ColorDataFormat, color, entry));
    return entry;
  }
}
