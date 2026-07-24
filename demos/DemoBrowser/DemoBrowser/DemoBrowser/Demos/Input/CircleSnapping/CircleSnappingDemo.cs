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
using yWorks.Graph.DataBinding;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CircleSnapping;

[Demo("Circular Snapping", "Demos/Input")]
public class CircleSnappingDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;

    graphControl.InputMode = new GraphEditorInputMode {
        AllowCreateNode = false, AllowCreateEdge = false, ShowHandleItems = GraphItemTypes.None
    };

    DemoStyles.InitDemoStyles(graph);
    graph.NodeDefaults.Style = DemoStyles.CreateDemoShapeNodeStyle(ShapeNodeShape.Ellipse);

    InitializeCircularSnapping();

    BuildGraph(graph);

    graph.SetUndoEngineEnabled(true);

    await graphControl.FitGraphBounds();
  }

  private void InitializeCircularSnapping() {
    var inputMode = (GraphEditorInputMode) graphControl.InputMode!;
    inputMode.SnapContext = new GraphSnapContext {
        SnapDistance = 20,
        SnappableItems = SnappableItems.Node,
        ConsiderNodeLabelAllNodeLabelsDistanceSnapping = false,
        CollectNodePairCenterSnapLines = false,
        CollectNodePairSegmentSnapLines = false,
        ConsiderNodeLabelOwnerDistanceSnapping = false,
        ConsiderNodeLabelOwnerLabelsDistanceSnapping = false,
        CollectNodePairSnapLines = false,
        ConsiderEdgeLabelOwnerDistanceSnapping = false,
        ConsiderEdgeLabelOwnerLabelsDistanceSnapping = false,
        CollectNodeSizes = false,
        CollectEdgeSnapReferences = false,
        CollectPortSnapReferences = false,
        ConsiderEdgeLabelOwnerPathSnapping = false,
        ConsiderEdgeLabelAllEdgeLabelsDistanceSnapping = false,
        ConsiderInitialLabelLocationSnapping = false,
        ConsiderPortLabelOwnerLocationSnapping = false
    };

    var nodeDecorator = graphControl.Graph.GetDecorator().Nodes;
    nodeDecorator.SnapReferenceProvider.AddFactory(node => new SnapCircleProvider(node));
    nodeDecorator.SnapResultProvider.AddConstant(new CircleSnapResultProvider());
  }

  private static void BuildGraph(IGraph graph) {
    // Node positions from the original demo's graph-data.json
    var nodes = new (int Id, double X, double Y)[] {
        (0, 122.65, 535.16), (1, 0, 585.10), (2, 72.72, 412.51), (3, 244.69, 586.58), (4, 199.91, 711.21),
        (5, 544.89, 289.63), (6, 773.02, 294.57), (7, 467.21, 524.41), (8, 456.72, 117.82), (9, 872.54, 381.94),
        (10, 685.80, 394.21), (11, 860.55, 195.19), (12, 422.50, 399.76), (13, 493.58, 654.19), (14, 577.44, 451.03),
        (15, 589.61, 574.95), (16, 372.49, 220.00), (17, 588.85, 108.96), (18, 690.20, 191.24), (19, 396.25, 0),
        (20, 302.60, 467.49), (21, 355.94, 658.41), (22, 1058.07, 544.86), (23, 925.82, 538.04), (24, 1104.19, 668.99),
        (25, 1153.79, 453.34), (26, 1187.13, 574.54), (27, 1034.21, 414.60), (28, 979.70, 651.60)
    };
    var edges = new (int Src, int Tgt)[] {
        (0, 2), (0, 1), (3, 4), (5, 8), (5, 6), (5, 7), (6, 11), (6, 9), (6, 10), (7, 14), (7, 13), (7, 12), (7, 15),
        (8, 16), (8, 17), (6, 18), (8, 19), (3, 20), (3, 21), (3, 0), (7, 3), (22, 25), (22, 24), (22, 23), (22, 27),
        (22, 26), (22, 28), (9, 22)
    };

    var graphBuilder = new GraphBuilder(graph);
    var nodesSource = graphBuilder.CreateNodesSource(nodes, item => item.Id);
    nodesSource.NodeCreator.LayoutProvider = item => new RectD(item.X, item.Y, 30, 30);
    graphBuilder.CreateEdgesSource(edges, item => item.Src, item => item.Tgt);
    graphBuilder.BuildGraph();
  }
}
