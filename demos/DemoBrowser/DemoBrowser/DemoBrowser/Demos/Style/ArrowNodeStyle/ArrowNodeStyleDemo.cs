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
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Utils;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.ArrowNodeStyle;

[Demo("Arrow Node Style", "Demos/Style")]
public class ArrowNodeStyleDemo : DemoAppDemoBase
{
  private bool optionsUpdating;
  private ISelectHandle<ArrowStyleShape> arrowStyleShape = null!;
  private ISelectHandle<ArrowNodeDirection> direction = null!;
  private ISliderHandle angle = null!;
  private ISliderHandle shaftRatio = null!;

  protected override async Task OnRunAsync() {
    InitializeGraph(graph);

    InitializeInteraction();
    InitializeUI();
    await graphControl.FitGraphBounds();
  }

  private static void InitializeGraph(IGraph graph) {
    // initialize the graph defaults
    var defaultLabelParameter =
        FreeNodeLabelModel.Instance.CreateParameter(new PointD(0.5, 0), new PointD(0, -10), new PointD(0.5, 1));

    var palette = Themes.PaletteOrange;
    graph.NodeDefaults.Style = new Graph.Styles.ArrowNodeStyle { Brush = palette.Fill, Pen = new Pen(palette.Stroke) };
    graph.NodeDefaults.Size = new SizeD(200, 100);
    graph.NodeDefaults.ShareStyleInstance = false;
    graph.NodeDefaults.Labels.Style = CreateLabelStyle(Themes.PaletteOrange);
    graph.NodeDefaults.Labels.LayoutParameter = defaultLabelParameter;

    // create nodes with different shapes, angles and shaft ratios
    CreateNodes(graph, 0, ArrowStyleShape.Arrow, Themes.PaletteOrange);
    CreateNodes(graph, 300, ArrowStyleShape.DoubleArrow, Themes.PaletteBlue);
    CreateNodes(graph, 600, ArrowStyleShape.NotchedArrow, Themes.PaletteRed);
    CreateNodes(graph, 900, ArrowStyleShape.Parallelogram, Themes.PaletteGreen);
    CreateNodes(graph, 1200, ArrowStyleShape.Trapezoid, Themes.PalettePurple);
  }

  private static ILabelStyle CreateLabelStyle(Palette palette) {
    var style = DemoStyles.CreateDemoNodeLabelStyle(palette);
    style.TextAlignment = TextAlignment.Left;
    style.Padding = new InsetsD(4, 8, 4, 8);
    style.TextSize = 14;
    return style;
  }

  /// <summary>
  ///   Creates several nodes with the given shape and different angles and shaft ratios.
  /// </summary>
  /// <param name="graph">The graph to create the node in.</param>
  /// <param name="xOffset">The x-location where to place the nodes.</param>
  /// <param name="shape">The shape to use for the arrow.</param>
  /// <param name="palette">The colors to use for nodes and labels.</param>
  private static void CreateNodes(IGraph graph, double xOffset, ArrowStyleShape shape, Palette palette) {
    var angleFactor = shape == ArrowStyleShape.Parallelogram || shape == ArrowStyleShape.Trapezoid ? 0.5 : 1;

    Graph.Styles.ArrowNodeStyle[] styles = {
        // small angle and shaft ratio pointing left
        new() {
            Shape = shape,
            Direction = ArrowNodeDirection.Left,
            Angle = angleFactor * Math.PI / 8,
            ShaftRatio = 0.25,
            Brush = palette.Fill,
            Pen = new Pen(palette.Stroke, 1)
        },
        // default angle and shaft ratio pointing up
        new() {
            Shape = shape,
            Direction = ArrowNodeDirection.Up,
            Angle = angleFactor * Math.PI / 4,
            ShaftRatio = 1.0 / 3,
            Brush = palette.Fill,
            Pen = new Pen(palette.Stroke, 1)
        },
        // bigger angle and shaft ratio pointing right
        new() {
            Shape = shape,
            Direction = ArrowNodeDirection.Right,
            Angle = angleFactor * Math.PI * 3 / 8,
            ShaftRatio = 0.75,
            Brush = palette.Fill,
            Pen = new Pen(palette.Stroke, 1)
        },
        // negative angle and max shaft ratio pointing right
        new() {
            Shape = shape,
            Direction = ArrowNodeDirection.Right,
            Angle = angleFactor * -Math.PI / 8,
            ShaftRatio = 1,
            Brush = palette.Fill,
            Pen = new Pen(palette.Stroke, 1)
        }
    };

    // create a sample node for each sample style instance
    var y = 0;
    var layoutParameter =
        new ExteriorNodeLabelModel { Margins = new InsetsD(30) }.CreateParameter(ExteriorNodeLabelModel.Position
            .Bottom);
    for (var i = 0; i < styles.Length; ++i) {
      var x = xOffset + (i == 1 ? 50 : 0);
      var width = i == 1 ? 100 : 200;
      var height = i == 1 ? 200 : 100;
      var style = styles[i];
      graph.AddLabel(graph.CreateNode(new RectD(x, y, width, height), style), StyleToText(style), layoutParameter,
          CreateLabelStyle(palette));
      y += height + 250;
    }
  }

  private void InitializeInteraction() {
    var inputMode = new GraphEditorInputMode {
        AllowCreateEdge = false, EditLabelInputMode = { Enabled = false }, SelectableItems = GraphItemTypes.Node
    };
    graphControl.InputMode = inputMode;

    // add a label to newly created node that shows the current style settings
    inputMode.NodeCreated += (sender, evt) => {
      var node = evt.Item;
      graphControl.Graph.AddLabel(node, StyleToText((Graph.Styles.ArrowNodeStyle) node.Style));
    };

    // listen for selection changes to update the option handler for the style properties
    graphControl.Selection.Nodes.ItemAdded += (sender, e) => { AdjustOptionPanel(e.Item); };

    var nodeDecorator = graphControl.Graph.GetDecorator().Nodes;

    // add handle that enables the user to change the angle and shaft ratio of a node style
    nodeDecorator.HandleProvider.AddWrapperFactory(n => n.Style is Graph.Styles.ArrowNodeStyle,
        (node, delegateProvider) => new ArrowNodeStyleHandleProvider(node, () => {
          AdjustOptionPanel(node);
          var style = (Graph.Styles.ArrowNodeStyle) node.Style;
          if (node.Labels.Count == 0) {
            graphControl.Graph.AddLabel(node, StyleToText(style));
          } else {
            graphControl.Graph.SetLabelText(node.Labels[0], StyleToText(style));
          }
        }, delegateProvider));

    // only provide reshape handles for the east, south and south-east sides so they don't clash with the custom handles
    nodeDecorator.ReshapeHandleProvider.AddFactory(node => node.Lookup<IReshapeHandler>() is { } handler
        ? new NodeReshapeHandleProvider(node, handler,
            HandlePositions.Right | HandlePositions.Bottom | HandlePositions.BottomRight)
        : null);

    nodeDecorator.SelectionRenderer.Hide();
  }

  private void InitializeUI() {
    arrowStyleShape = Sidebar.AddSelect("Basic Shape",
        Enum.GetValues<ArrowStyleShape>().Select(shape => new SelectOption<ArrowStyleShape>(shape, shape.ToString())),
        value => ApplyStyleSetting(style => style.Shape = value));
    direction = Sidebar.AddSelect("Shape Direction",
        Enum.GetValues<ArrowNodeDirection>().Select(dir => new SelectOption<ArrowNodeDirection>(dir, dir.ToString())),
        value => ApplyStyleSetting(style => style.Direction = value));
    angle = Sidebar.AddSlider("Angle", -180, 180,
        value => ApplyStyleSetting(style => style.Angle = ToRadians(value)), 90);
    shaftRatio = Sidebar.AddSlider("Shaft Ratio", 0, 1,
        value => ApplyStyleSetting(style => style.ShaftRatio = value), 0.3, 0.05);
  }

  private void ApplyStyleSetting(Action<Graph.Styles.ArrowNodeStyle> adjustStyle) {
    if (optionsUpdating) {
      return;
    }
    foreach (var node in graphControl.Selection.Nodes) {
      if (node.Style is Graph.Styles.ArrowNodeStyle style) {
        adjustStyle(style);
        if (node.Labels.Count == 0) {
          graphControl.Graph.AddLabel(node, StyleToText(style));
        } else {
          graphControl.Graph.SetLabelText(node.Labels[0], StyleToText(style));
        }
      }

      // adjust also the default style applied to newly created nodes
      adjustStyle((Graph.Styles.ArrowNodeStyle) graph.NodeDefaults.Style);

      // Available handles may have changed depending on the style, update them
      if (graphControl.InputMode is GraphEditorInputMode geim) {
        geim.RequeryHandles();
      }
      graphControl.Invalidate();
    }
  }

  private static string StyleToText(Graph.Styles.ArrowNodeStyle style) {
    return $@"Shape: {Enum.GetName(style.Shape)}
Direction: {Enum.GetName(style.Direction)}
Angle: {Math.Round(ToDegrees(style.Angle), 0)}
Shaft Ratio: {Math.Round(style.ShaftRatio, 1)}";
  }

  /// <summary>
  ///   Returns the given angle in degrees.
  /// </summary>
  private static double ToDegrees(double radians) {
    return radians * 180 / Math.PI;
  }

  private static double ToRadians(double degree) {
    return degree / 180.0 * Math.PI;
  }

  private void AdjustOptionPanel(INode node) {
    if (node.Style is not Graph.Styles.ArrowNodeStyle style) {
      return;
    }
    optionsUpdating = true;

    arrowStyleShape.SelectedValue = style.Shape;
    direction.SelectedValue = style.Direction;
    angle.Value = ToDegrees(style.Angle);
    shaftRatio.Value = style.ShaftRatio;

    // update defaultArrowNodeStyle to correspond to the option panel
    if (graph.NodeDefaults.Style is Graph.Styles.ArrowNodeStyle defaultArrowNodeStyle) {
      defaultArrowNodeStyle.Shape = style.Shape;
      defaultArrowNodeStyle.Direction = style.Direction;
      defaultArrowNodeStyle.Angle = style.Angle;
      defaultArrowNodeStyle.ShaftRatio = style.ShaftRatio;
      graph.NodeDefaults.Size = node.Layout.GetSize();
    }

    optionsUpdating = false;
  }
}
