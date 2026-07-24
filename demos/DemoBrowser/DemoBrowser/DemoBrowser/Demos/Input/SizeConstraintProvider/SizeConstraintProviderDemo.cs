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
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.SizeConstraintProvider;

[Demo("Size Constraint Provider", "Demos/Input")]
public class SizeConstraintProviderDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    graphControl.InputMode = new GraphEditorInputMode {
        AllowCreateEdge = false,
        AllowCreateNode = false,
        AllowClipboardOperations = false,
        MovableSelectedItems = GraphItemTypes.None
    };

    // Create the rectangle that limits the size of the orange node
    var boundaryRectangle = new MutableRectangle(210, 350, 30, 30);

    // Add a visual indicator for the boundary rectangle to the render tree
    var renderTree = graphControl.RenderTree;
    renderTree.CreateElement(renderTree.HighlightGroup, new LimitingRectangleRenderer(boundaryRectangle));

    // Register size constraint providers
    RegisterSizeConstraintProvider(graph, boundaryRectangle);

    CreateSampleGraph(graph);

    graph.SetUndoEngineEnabled(true);

    await graphControl.FitGraphBounds();
  }

  private static void RegisterSizeConstraintProvider(IGraph graph, MutableRectangle boundaryRectangle) {
    graph.GetDecorator().Nodes.SizeConstraintProvider.AddFactory(node => {
      return node.Tag switch {
          "blue" => new BlueSizeConstraintProvider(node),
          "green" => new GreenSizeConstraintProvider(node),
          "orange" => new NodeSizeConstraintProvider(new SizeD(50, 50), new SizeD(300, 300), boundaryRectangle),
          _ => null
      };
    });
  }

  private static void CreateSampleGraph(IGraph graph) {
    CreateNode(graph, 100, 100, 100, 60, Themes.PaletteLightblue, "blue", "Never Shrink\n(Max 3x)");
    CreateNode(graph, 300, 100, 160, 30, Themes.PaletteLightblue, "blue", "Never Shrink (Max 3x)");
    CreateNode(graph, 100, 215, 100, 30, Themes.PaletteGreen, "green", "Enclose Label");
    CreateNode(graph, 300, 200, 140, 80, Themes.PaletteGreen, "green", "Enclose Label,\nEven Large Ones");
    CreateNode(graph, 200, 340, 140, 140, Themes.PaletteOrange, "orange", "Encompass Rectangle,\nMin and Max Size");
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
}
