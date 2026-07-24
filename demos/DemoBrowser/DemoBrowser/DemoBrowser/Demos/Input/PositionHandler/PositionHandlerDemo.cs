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
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.SizeConstraintProvider;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.PositionHandler;

[Demo("Position Handler", "Demos/Input")]
public class PositionHandlerDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    graphControl.InputMode = new GraphEditorInputMode {
        AllowCreateEdge = false,
        AllowCreateNode = false,
        AllowClipboardOperations = false,
        ShowHandleItems = GraphItemTypes.None
    };

    // The boundary rectangle that constrains orange and blue nodes
    var boundaryRect = new RectD(20, 20, 480, 400);

    // add a visualization of the boundary rectangle to the background render group
    graphControl.RenderTree.CreateElement(graphControl.RenderTree.BackgroundGroup, boundaryRect,
        new LimitingRectangleRenderer());

    RegisterPositionHandlers(graph, boundaryRect);
    CreateSampleGraph(graph);

    await graphControl.FitGraphBounds();
  }

  private static void RegisterPositionHandlers(IGraph graph, RectD boundary) {
    graph.GetDecorator().Nodes.PositionHandler.AddWrapperFactory((node, handler) => {
      if (node.Tag is not string tag || handler == null) return null;
      return tag switch {
          "red" => new RedPositionHandler(),
          "green" => new GreenPositionHandler(handler),
          "orange" => new OrangePositionHandler(boundary, node, handler),
          "blue" => new OrangePositionHandler(boundary, node, new GreenPositionHandler(handler)),
          _ => null
      };
    });
  }

  private static void CreateSampleGraph(IGraph graph) {
    CreateNode(graph, new RectD(100, 100, 100, 30), Themes.PaletteRed, "red", "Unmovable");
    CreateNode(graph, new RectD(300, 100, 100, 30), Themes.PaletteGreen, "green", "One Axis");
    CreateNode(graph, new RectD(80, 250, 140, 40), Themes.PaletteOrange, "orange", "Limited to Rectangle");
    CreateNode(graph, new RectD(280, 250, 140, 40), Themes.PaletteLightblue, "blue", "Limited to Rectangle\nand One Axis");
  }

  private static void CreateNode(IGraph graph, RectD layout, Palette palette, string tag, string labelText) {
    var node = graph.CreateNode(layout, DemoStyles.CreateDemoNodeStyle(palette), tag);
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
