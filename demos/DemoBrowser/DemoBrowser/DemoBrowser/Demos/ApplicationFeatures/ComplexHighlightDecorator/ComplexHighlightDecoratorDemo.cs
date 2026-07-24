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
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.ComplexHighlightDecorator;

[Demo("Complex Highlight Decorator", "Demos/ApplicationFeatures")]
public class ComplexHighlightDecoratorDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;

    var inputMode = new GraphViewerInputMode();
    ConfigureHoverHighlight(inputMode, graph);
    graphControl.InputMode = inputMode;

    DemoStyles.InitDemoStyles(graph);
    graph.NodeDefaults.ShareStyleInstance = false;
    graph.NodeDefaults.Size = new SizeD(40, 40);
    graph.NodeDefaults.Labels.LayoutParameter =
        new ExteriorNodeLabelModel { Margins = new InsetsD(5) }.CreateParameter(ExteriorNodeLabelModel.Position.Bottom);

    BuildSampleGraph(graph);

    graph.ApplyLayout(new HierarchicalLayout { MinimumLayerDistance = 35 });

    await graphControl.FitGraphBounds();
  }

  private void ConfigureHoverHighlight(GraphViewerInputMode inputMode, IGraph graph) {
    inputMode.ItemHoverInputMode.Enabled = true;
    inputMode.ItemHoverInputMode.HoverItems = GraphItemTypes.Node;

    inputMode.ItemHoverInputMode.HoveredItemChanged += (_, evt) => {
      graphControl.Highlights.Clear();
      if (evt.Item != null) {
        graphControl.Highlights.Add(evt.Item);
      }
    };

    // Per-node highlight style: use the node's shape (stored in tag) for the highlight
    var highlightPen = new Pen(new SolidColorBrush(Color.Parse("#621B00")), 3).ToImmutable();
    graph.GetDecorator().Nodes.HighlightRenderer.AddFactory(node => {
      var shape = node.Tag is ShapeNodeShape s ? s : ShapeNodeShape.Rectangle;
      return new NodeStyleIndicatorRenderer {
          NodeStyle = new ShapeNodeStyle { Shape = shape, Pen = highlightPen, Brush = null }, Margins = new InsetsD(4)
      };
    });
  }

  private static void BuildSampleGraph(IGraph graph) {
    // Create nodes with different shapes (stored as tags)
    var shapes = new[] {
        ShapeNodeShape.Ellipse, ShapeNodeShape.Triangle, ShapeNodeShape.Rectangle, ShapeNodeShape.Ellipse,
        ShapeNodeShape.Triangle, ShapeNodeShape.Rectangle, ShapeNodeShape.Ellipse, ShapeNodeShape.Triangle,
        ShapeNodeShape.Rectangle,
    };

    var nodes = new INode[shapes.Length];
    for (int i = 0; i < shapes.Length; i++) {
      nodes[i] = graph.CreateNode(style : DemoStyles.CreateDemoShapeNodeStyle(shapes[i]), tag: shapes[i]);
      graph.AddLabel(nodes[i], $"Node {i + 1}");
    }

    // Create edges
    graph.CreateEdge(nodes[0], nodes[1]);
    graph.CreateEdge(nodes[1], nodes[2]);
    graph.CreateEdge(nodes[2], nodes[3]);
    graph.CreateEdge(nodes[3], nodes[4]);
    graph.CreateEdge(nodes[4], nodes[5]);
    graph.CreateEdge(nodes[5], nodes[6]);
    graph.CreateEdge(nodes[6], nodes[7]);
    graph.CreateEdge(nodes[7], nodes[8]);
    graph.CreateEdge(nodes[0], nodes[4]);
    graph.CreateEdge(nodes[2], nodes[6]);
  }
}
