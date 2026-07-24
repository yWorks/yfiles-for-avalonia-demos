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
using Avalonia.Layout;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.ShapeNodeStyle;

[Demo("Shape Node Style", "Demos/Style")]
public class ShapeNodeStyleDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    InitializeStyleDefaults(graph);

    // Create and configure nodes using shape node style
    CreateSampleNodes();

    ConfigureInteraction(graphControl);
    await graphControl.FitGraphBounds();
    InitializeUI();
  }

  /// <summary>
  ///   Creates a sample graph with all the shapes that are available for <see cref="ShapeNodeStyle"/>.
  /// </summary>
  private void CreateSampleNodes() {
    // Create the various shape samples
    ShapeNodeShape[] rectangularAndEllipseShapes = {
        ShapeNodeShape.Rectangle, ShapeNodeShape.Diamond, ShapeNodeShape.RoundRectangle, ShapeNodeShape.Pill,
        ShapeNodeShape.Ellipse
    };
    ShapeNodeShape[] triangleShapes = {
        ShapeNodeShape.Triangle, ShapeNodeShape.TrianglePointingDown, ShapeNodeShape.TrianglePointingLeft,
        ShapeNodeShape.TrianglePointingRight
    };
    ShapeNodeShape[] polygonalShapes = {
        ShapeNodeShape.Pentagon, ShapeNodeShape.Hexagon, ShapeNodeShape.HexagonStanding, ShapeNodeShape.Octagon,
        ShapeNodeShape.OctagonStanding
    };
    ShapeNodeShape[] starShapes = { ShapeNodeShape.Star5, ShapeNodeShape.Star6, ShapeNodeShape.Star8 };

    CreateShapeSamples(rectangularAndEllipseShapes, 0, graph);
    CreateShapeSamples(triangleShapes, 1, graph);
    CreateShapeSamples(polygonalShapes, 2, graph);
    CreateShapeSamples(starShapes, 3, graph);
  }

  private static void CreateShapeSamples(ShapeNodeShape[] shapes, int column, IGraph graph) {
    const int size1 = 45;
    const int size2 = 90;

    // Define colors for distinguishing the three different aspect ratios used below
    var fill1 = Themes.Palette54.Fill;
    var fill2 = Themes.Palette56.Fill;
    var fill3 = Themes.Palette510.Fill;
    var pen1 = new Pen(Themes.Palette54.Stroke, 1).ToImmutable();
    var pen2 = new Pen(Themes.Palette56.Stroke, 1).ToImmutable();
    var pen3 = new Pen(Themes.Palette510.Stroke, 1).ToImmutable();

    for (var i = 0; i < shapes.Length; i++) {
      // Create a green node with aspect ratio 1:1
      var n1 = graph.CreateNode(new RectD(column * 350 - size1 / 2, i * 200 - size1 / 2, size1, size1),
          new Graph.Styles.ShapeNodeStyle { Shape = shapes[i], Brush = fill1, Pen = pen1 });

      // Create a blue node with aspect ratio 2:1
      var n2 = graph.CreateNode(new RectD(column * 350 + 100 - size2 / 2, i * 200 - size1 / 2, size2, size1),
          new Graph.Styles.ShapeNodeStyle { Shape = shapes[i], Brush = fill2, Pen = pen2 });
      graph.AddLabel(n2, Enum.GetName(typeof(ShapeNodeShape), shapes[i])!);

      // Create a yellow node with aspect ratio 1:2
      var n3 = graph.CreateNode(new RectD(column * 350 + 200 - size1 / 2, i * 200 - size2 / 2, size1, size2),
          new Graph.Styles.ShapeNodeStyle { Shape = shapes[i], Brush = fill3, Pen = pen3 });

      graph.CreateEdge(n1, n2);
      graph.CreateEdge(n2, n3);
    }
  }

  private static void InitializeStyleDefaults(IGraph graph) {
    // All node labels share the same style and label model parameter
    var labelPalette = Themes.Palette58;
    graph.NodeDefaults.Labels.Style = new Graph.Styles.LabelStyle {
        Shape = LabelShape.RoundRectangle,
        BackgroundBrush = labelPalette.NodeLabelFill,
        TextBrush = labelPalette.Text,
        VerticalTextAlignment = VerticalAlignment.Center,
        TextAlignment = TextAlignment.Center,
        Padding = new InsetsD(4, 2, 4, 1),
        TextSize = 24
    };
    graph.NodeDefaults.Labels.LayoutParameter = FreeNodeLabelModel.Instance.CreateParameter(
        new PointD(0.5, 0), new PointD(0, -50), new PointD(0.5, 0.5));

    // Edges share the same style as well, they are not important in this demo
    var edgePalette = Themes.Palette56;
    graph.EdgeDefaults.Style = new PolylineEdgeStyle {
        Pen = new Pen(edgePalette.Stroke, 1.5),
        TargetArrow = new Arrow(type : ArrowType.Triangle, brush : edgePalette.Stroke)
    };
  }

  /// <summary>
  ///   Restricts user interaction.
  /// </summary>
  private static void ConfigureInteraction(GraphControl graphControl) {
    graphControl.InputMode = new GraphEditorInputMode {
        AllowGroupingOperations = false,
        MarqueeSelectableItems = GraphItemTypes.Node,
        AllowCreateBend = false,
        AllowCreateEdge = false,
        AllowCreateNode = false,
        EditLabelInputMode = { Enabled = false },
        DeletableItems = GraphItemTypes.None,
        MovableSelectedItems = GraphItemTypes.Node,
        MovableUnselectedItems = GraphItemTypes.Node
    };
  }

  /**
 * Binds actions to the demo's UI controls.
 */
  private void InitializeUI() {
    Toolbar.AddToggleButton("Keep Intrinsic Aspect Ratio", keepAspectRatio => {
      foreach (var node in graphControl.Graph.Nodes) {
        var shapeNodeStyle = (Graph.Styles.ShapeNodeStyle) node.Style;
        shapeNodeStyle.KeepIntrinsicAspectRatio = keepAspectRatio;
      }
      // Force the graph control to repaint itself
      // This ensures the visual effects of changing ShapeNodeStyle's keep-intrinsic-aspect-ratio
      // behavior is immediately visible
      graphControl.Invalidate();
    });
  }
}
