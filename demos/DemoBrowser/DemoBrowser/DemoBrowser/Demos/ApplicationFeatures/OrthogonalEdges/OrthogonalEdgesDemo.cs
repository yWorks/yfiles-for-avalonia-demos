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
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.OrthogonalEdges;

[Demo("Orthogonal Edges", "Demos/ApplicationFeatures")]
public class OrthogonalEdgesDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;
    graphControl.InputMode = new GraphEditorInputMode();

    DemoStyles.InitDemoStyles(graph);

    if (graph.GroupNodeDefaults.Style is GroupNodeStyle groupStyle) {
      groupStyle.TabPosition = GroupNodeStyleTabPosition.Left;
    }

    graph.NodeDefaults.Size = new SizeD(40, 40);
    graph.NodeDefaults.Labels.LayoutParameter =
        new ExteriorNodeLabelModel { Margins = new InsetsD(5) }.CreateParameter(ExteriorNodeLabelModel.Position.Bottom);
    graph.EdgeDefaults.Labels.LayoutParameter =
        new EdgePathLabelModel { Distance = 5, AutoRotation = true }.CreateRatioParameter(0.5, EdgeSides.BelowEdge);

    // Enable orthogonal edge editing — bends are constrained to 90° angles
    graph.EdgeDefaults.Style = new PolylineEdgeStyle { OrthogonalEditing = true };

    BuildSampleGraph(graph);

    graph.ApplyLayout(new HierarchicalLayout { MinimumLayerDistance = 35 });
    await graphControl.FitGraphBounds();

    graph.SetUndoEngineEnabled(true);
  }

  private static void BuildSampleGraph(IGraph graph) {
    var group1 = graph.CreateGroupNode();
    graph.AddLabel(group1, "Group 1");
    var group2 = graph.CreateGroupNode();
    graph.AddLabel(group2, "Group 2");

    var n1 = graph.CreateNode();
    graph.SetParent(n1, group1);
    graph.AddLabel(n1, "Node 1");
    var n2 = graph.CreateNode();
    graph.SetParent(n2, group1);
    graph.AddLabel(n2, "Node 2");
    var n3 = graph.CreateNode();
    graph.SetParent(n3, group1);
    graph.AddLabel(n3, "Node 3");
    var n4 = graph.CreateNode();
    graph.SetParent(n4, group2);
    graph.AddLabel(n4, "Node 4");
    var n5 = graph.CreateNode();
    graph.SetParent(n5, group2);
    graph.AddLabel(n5, "Node 5");
    var n6 = graph.CreateNode();
    graph.AddLabel(n6, "Node 6");
    var n7 = graph.CreateNode();
    graph.AddLabel(n7, "Node 7");

    graph.CreateEdge(n1, n2);
    graph.CreateEdge(n1, n3);
    graph.CreateEdge(n2, n4);
    graph.CreateEdge(n3, n5);
    graph.CreateEdge(n4, n6);
    graph.CreateEdge(n5, n7);
    graph.CreateEdge(n6, n7);
    graph.CreateEdge(n1, n6);
  }
}
