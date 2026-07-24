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
using Avalonia.Media;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.PortLocationModels;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.EdgeReconnection;

[Demo("Edge Reconnection", "Demos/Input")]
public class EdgeReconnectionDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;

    // Disable automatic cleanup of unconnected ports since some nodes have predefined ports
    graph.NodeDefaults.Ports.AutoCleanUp = false;

    graphControl.InputMode = new GraphEditorInputMode {
        AllowCreateEdge = false,
        AllowCreateNode = false,
        AllowClipboardOperations = false,
        SelectableItems = GraphItemTypes.All & ~GraphItemTypes.Port
    };

    // Make predefined ports visible
    graph.NodeDefaults.Ports.Style = new ShapePortStyle {
        Shape = ShapeNodeShape.Ellipse, RenderSize = new SizeD(8, 8)
    };

    RegisterEdgePortCandidateProvider(graph);
    CreateSampleGraph(graph);

    graph.SetUndoEngineEnabled(true);
    await graphControl.FitGraphBounds();
  }

  private static void RegisterEdgePortCandidateProvider(IGraph graph) {
    graph.GetDecorator().Edges.ReconnectionPortCandidateProvider.AddFactory(edge => {
      return (edge.Tag as string) switch {
          "red" => new RedEdgePortCandidateProvider(edge),
          "orange" => new OrangeEdgePortCandidateProvider(edge),
          "blue" => new BlueEdgePortCandidateProvider(),
          "green" => new GreenEdgePortCandidateProvider(),
          _ => null
      };
    });
  }

  private static void CreateSampleGraph(IGraph graph) {
    var blackPortStyle = new ShapePortStyle {
        Shape = ShapeNodeShape.Ellipse, Brush = new SolidColorBrush(Colors.DimGray), RenderSize = new SizeD(8, 8)
    };

    CreateSubgraph(graph, Themes.PaletteRed, "red", 0);
    CreateSubgraph(graph, Themes.PaletteOrange, "orange", 200);
    var blueNodes = CreateSubgraph(graph, Themes.PaletteLightblue, "blue", 400);
    CreateSubgraph(graph, Themes.PaletteGreen, "green", 600);

    // Blue nodes[0]: two extra ports on the right side
    graph.AddPort(blueNodes[0], FreeNodePortLocationModel.Instance.CreateParameter(new PointD(1.0, 0.2)),
        blackPortStyle);
    graph.AddPort(blueNodes[0], FreeNodePortLocationModel.Instance.CreateParameter(new PointD(1.0, 0.8)),
        blackPortStyle);

    // Blue nodes[2]: ports at four cardinal positions
    graph.AddPort(blueNodes[2], FreeNodePortLocationModel.Instance.CreateParameter(new PointD(1.0, 0.5)),
        blackPortStyle);
    graph.AddPort(blueNodes[2], FreeNodePortLocationModel.Instance.CreateParameter(new PointD(0.5, 0.0)),
        blackPortStyle);
    graph.AddPort(blueNodes[2], FreeNodePortLocationModel.Instance.CreateParameter(new PointD(0.0, 0.5)),
        blackPortStyle);
    graph.AddPort(blueNodes[2], FreeNodePortLocationModel.Instance.CreateParameter(new PointD(0.5, 1.0)),
        blackPortStyle);
  }

  private static INode[] CreateSubgraph(IGraph graph, Palette palette, string tag, double yOffset) {
    var nodeStyle = DemoStyles.CreateDemoNodeStyle(palette);
    var n1 = graph.CreateNode(new RectD(100, 100 + yOffset, 60, 60), nodeStyle, tag);
    var n2 = graph.CreateNode(new RectD(500, 100 + yOffset, 60, 60), nodeStyle, tag);
    var n3 = graph.CreateNode(new RectD(300, 160 + yOffset, 60, 60), nodeStyle, tag);

    var edgeStyle = DemoStyles.CreateDemoEdgeStyle(palette, showTargetArrow : false);
    edgeStyle.Pen = new Pen(edgeStyle.Pen!.Brush, 4);
    graph.CreateEdge(n1, n2, edgeStyle, tag);
    return [n1, n2, n3];
  }
}
