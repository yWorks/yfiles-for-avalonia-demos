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
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.GraphDecorator;

[Demo("Graph Decorator", "Demos/ApplicationFeatures")]
public class GraphDecoratorDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;
    graphControl.InputMode = new GraphEditorInputMode();

    DemoStyles.InitDemoStyles(graph);

    graph.GroupNodeDefaults.Style = new GroupNodeStyle { TabBrush = Brushes.SteelBlue };

    graph.NodeDefaults.Size = new SizeD(40, 40);
    graph.NodeDefaults.Labels.LayoutParameter =
        new ExteriorNodeLabelModel { Margins = new InsetsD(5) }.CreateParameter(ExteriorNodeLabelModel.Position.Bottom);
    graph.EdgeDefaults.Labels.LayoutParameter =
        new EdgePathLabelModel { Distance = 5, AutoRotation = true }.CreateRatioParameter(0.5, EdgeSides.BelowEdge);

    BuildSampleGraph(graph);

    graph.ApplyLayout(new HierarchicalLayout { MinimumLayerDistance = 35 });
    await graphControl.FitGraphBounds();

    graph.SetUndoEngineEnabled(true);

    ConfigurePortCandidateProvider(graph);
  }

  private static void ConfigurePortCandidateProvider(IGraph graph) {
    // disable auto-cleanup of ports, so ports are not removed anymore when the last attached edge has been removed
    graph.NodeDefaults.Ports.AutoCleanUp = false;

    var portCandidateProvider = graph.GetDecorator().Nodes.PortCandidateProvider;
    portCandidateProvider.AddFactory(node => graph.IsGroupNode(node)
        ? PortCandidateProviders.FromShapeGeometry(node, 0.5)
        : PortCandidateProviders.Combine(
            PortCandidateProviders.FromExistingPorts(node),
            PortCandidateProviders.FromNodeCenter(node),
            PortCandidateProviders.FromShapeGeometry(node, 0.5)));
  }

  private static void BuildSampleGraph(IGraph graph) {
    var group1 = graph.CreateGroupNode();
    graph.AddLabel(group1, "Group 1");
    var group2 = graph.CreateGroupNode();
    graph.AddLabel(group2, "Group 2");

    var n1 = graph.CreateNode();
    graph.SetParent(n1, group1);
    var n2 = graph.CreateNode();
    graph.SetParent(n2, group1);
    var n3 = graph.CreateNode();
    graph.SetParent(n3, group1);
    var n4 = graph.CreateNode();
    graph.SetParent(n4, group2);
    var n5 = graph.CreateNode();
    graph.SetParent(n5, group2);
    var n6 = graph.CreateNode();

    graph.CreateEdge(n1, n2);
    graph.CreateEdge(n2, n3);
    graph.CreateEdge(n3, n4);
    graph.CreateEdge(n4, n5);
    graph.CreateEdge(n5, n6);
    graph.CreateEdge(n1, n6);
  }
}
