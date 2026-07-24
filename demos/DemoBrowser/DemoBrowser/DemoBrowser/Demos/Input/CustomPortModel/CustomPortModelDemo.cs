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
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomPortModel;

[Demo("Custom Port Model", "Demos/Input")]
public class CustomPortModelDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;

    // initialize the input mode
    graphControl.InputMode = new GraphEditorInputMode();

    // initialize the graph
    InitializeGraph(graph);

    // add port handles for selected nodes
    graph.GetDecorator().Nodes.HandleProvider.AddFactory(node => new PortsHandleProvider(node));

    // add custom port candidate provider using our model
    graph.GetDecorator().Nodes.PortCandidateProvider.AddFactory(GetPortCandidateProvider);

    await graphControl.FitGraphBounds();
  }

  private static IPortCandidateProvider GetPortCandidateProvider(INode node) {
    var model = new CustomNodePortLocationModel(10);
    return PortCandidateProviders.FromCandidates(
        new PortCandidate(node, model.CreateCustomParameter(PortLocation.Center)),
        new PortCandidate(node, model.CreateCustomParameter(PortLocation.Top)),
        new PortCandidate(node, model.CreateCustomParameter(PortLocation.Right)),
        new PortCandidate(node, model.CreateCustomParameter(PortLocation.Bottom)),
        new PortCandidate(node, model.CreateCustomParameter(PortLocation.Left)));
  }

  private static void InitializeGraph(IGraph graph) {
    DemoStyles.InitDemoStyles(graph, nodeTheme : Themes.Palette58);

    var brush = new SolidColorBrush(Color.Parse("#4E4E4E"));
    graph.EdgeDefaults.Style = new PolylineEdgeStyle {
        Pen = new Pen(brush, 3).ToImmutable(),
        TargetArrow = new Arrow(type : ArrowType.Triangle, brush : brush)
    };

    // set default port location parameter to use the custom model
    graph.NodeDefaults.Ports.LocationParameter =
        new CustomNodePortLocationModel(10).CreateCustomParameter(PortLocation.Center);

    // set the default port style
    graph.NodeDefaults.Ports.Style = new ShapePortStyle {
        Brush = new SolidColorBrush(Color.Parse("#ff6c00")), Pen = null, RenderSize = new SizeD(10, 10)
    };

    graph.NodeDefaults.Size = new SizeD(100, 100);

    var source = graph.CreateNode(new RectD(90, 90, 100, 100));
    var target = graph.CreateNode(new RectD(250, 90, 100, 100));

    var sourcePort = graph.AddPort(source);
    var targetPort = graph.AddPort(target, new CustomNodePortLocationModel(10).CreateCustomParameter(PortLocation.Top));

    graph.CreateEdge(sourcePort, targetPort);
  }
}
