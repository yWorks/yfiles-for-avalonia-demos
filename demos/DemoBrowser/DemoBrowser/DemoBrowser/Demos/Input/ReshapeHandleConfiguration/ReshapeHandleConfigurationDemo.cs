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
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Utils;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReshapeHandleConfiguration;

[Demo("Reshape Handle Configuration", "Demos/Input")]
public class ReshapeHandleConfigurationDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var mode = new GraphEditorInputMode {
        AllowCreateEdge = false,
        AllowCreateNode = false,
        AllowClipboardOperations = false,
        MovableSelectedItems = GraphItemTypes.None,
        MovableUnselectedItems = GraphItemTypes.None
    };

    graphControl.InputMode = mode;

    // Create the rectangle that limits the movement of some nodes and add a visualization to the background render group
    var boundaryRectangle = new RectD(20, 20, 480, 550);
    graphControl.RenderTree.CreateElement(graphControl.RenderTree.BackgroundGroup, boundaryRectangle,
        new LimitingRectangleRenderer());

    RegisterReshapeHandleProvider(graph, boundaryRectangle, new ApplicationState(mode, graph, true));

    CreateSampleGraph(graph);
    graph.SetUndoEngineEnabled(true);

    await graphControl.FitGraphBounds();
  }

  private static void RegisterReshapeHandleProvider(
      IGraph graph,
      RectD boundaryRectangle,
      ApplicationState applicationState) {
    graph.GetDecorator().Nodes.ReshapeHandleProvider.Hide(node => node.Tag is "red");

    graph.GetDecorator().Nodes.ReshapeHandleProvider.AddFactory(node => {
      var reshapeHandler = node.Lookup<IReshapeHandler>()!;
      return (node.Tag as string) switch {
          "orange" => new NodeReshapeHandleProvider(node, reshapeHandler, HandlePositions.Border) {
              MaximumBoundingArea = boundaryRectangle
          },
          "green" => new NodeReshapeHandleProvider(node, reshapeHandler, HandlePositions.Border) {
              HandlePositions = HandlePositions.Corners,
              RatioReshapeRecognizer = EventRecognizers.Always,
              MinimumSize = new SizeD(10, 10)
          },
          "blue" => new NodeReshapeHandleProvider(node, reshapeHandler, HandlePositions.Border) {
              MinimumSize = new SizeD(10, 10),
              MaximumBoundingArea = boundaryRectangle,
              HandlePositions = HandlePositions.Corners,
              RatioReshapeRecognizer = EventRecognizers.Always
          },
          "purple" => new PurpleNodeReshapeHandleProvider(node, reshapeHandler),
          "darkblue" => new NodeReshapeHandleProvider(node, reshapeHandler, HandlePositions.Border) {
              HandlePositions = HandlePositions.BottomRight,
              CenterReshapeRecognizer = EventRecognizers.Always,
              MinimumSize = new SizeD(10, 10)
          },
          "gold" => new ClickableNodeReshapeHandleProvider(node, reshapeHandler, applicationState),
          _ => (IReshapeHandleProvider?) null
      };
    });
  }

  private static void CreateSampleGraph(IGraph graph) {
    CreateNode(graph, 80, 100, 140, 30, Themes.PaletteRed, "red", "Fixed size");
    CreateNode(graph, 300, 100, 140, 30, Themes.PaletteGreen, "green", "Keep aspect ratio");
    CreateNode(graph, 80, 200, 140, 50, Themes.PaletteBlue, "darkblue", "Keep center");
    CreateNode(graph, 300, 200, 140, 50, Themes.PalettePurple, "purple", "Keep aspect ratio\nat corners");
    CreateNode(graph, 80, 310, 140, 30, Themes.PaletteOrange, "orange", "Limited to rectangle");
    CreateNode(graph, 300, 300, 140, 50, Themes.PaletteLightblue, "blue",
        "Limited to rectangle\nand keep aspect ratio");
    CreateNode(graph, 80, 400, 140, 70, Themes.Palette510, "gold", "Keep aspect ratio\ndepending on state:\n keep");
  }

  private static void CreateNode(
      IGraph graph,
      double x,
      double y,
      double w,
      double h,
      Palette palette,
      string tag,
      string labelText) {
    var node = graph.CreateNode(new RectD(x, y, w, h), DemoStyles.CreateDemoNodeStyle(palette), tag);
    graph.AddLabel(node, labelText, style : DemoStyles.CreateDemoNodeLabelStyle(palette));
  }

  /// <summary>
  ///   Creates the visualization for the limiting rectangle.
  /// </summary>
  private sealed class LimitingRectangleRenderer : ObjectRendererBase<RectD, Rectangle>
  {
    protected override Rectangle CreateVisual(IRenderContext context, RectD rect) {
      var rectangle = new Rectangle { Stroke = Brushes.Black, StrokeThickness = 2 };
      rectangle.SetCanvasArrangeRect(rect.ToRect());
      return rectangle;
    }

    protected override Rectangle UpdateVisual(IRenderContext context, Rectangle oldVisual, RectD rect) {
      oldVisual.SetCanvasArrangeRect(rect.ToRect());
      return oldVisual;
    }
  }
}
