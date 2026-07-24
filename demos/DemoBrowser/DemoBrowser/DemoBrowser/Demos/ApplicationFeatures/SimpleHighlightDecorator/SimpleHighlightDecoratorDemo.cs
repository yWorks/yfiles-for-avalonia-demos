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
using yWorks.Graph.Styles;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.SimpleHighlightDecorator;

[Demo("Simple Highlight Decorator", "Demos/ApplicationFeatures")]
public class SimpleHighlightDecoratorDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graphControl.Graph);

    // Set up input mode with hover support
    var inputMode = new GraphEditorInputMode();
    inputMode.ItemHoverInputMode.Enabled = true;
    inputMode.ItemHoverInputMode.HoverItems = GraphItemTypes.Node | GraphItemTypes.Edge;

    // Update highlights whenever the hovered item changes
    inputMode.ItemHoverInputMode.HoveredItemChanged += (_, e) => {
      graphControl.Highlights.Clear();
      if (e.Item is { } item) {
        graphControl.Highlights.Add(item);
      }
    };

    graphControl.InputMode = inputMode;

    // Configure the node highlight style using the Decorator API
    var highlightBrush = new SolidColorBrush(Color.Parse("#64a8be"));
    graphControl.Graph.GetDecorator().Nodes.HighlightRenderer.AddConstant(new NodeStyleIndicatorRenderer {
        NodeStyle = new ShapeNodeStyle {
            Shape = ShapeNodeShape.Rectangle, Pen = new Pen(highlightBrush, 3).ToImmutable(), Brush = null
        },
        Margins = new InsetsD(4)
    });

    // Configure the edge highlight style using the Decorator API
    graphControl.Graph.GetDecorator().Edges.HighlightRenderer.AddConstant(new EdgeStyleIndicatorRenderer {
        EdgeStyle = new PolylineEdgeStyle {
            SmoothingLength = 50,
            TargetArrow = new Arrow(ArrowType.Triangle, highlightBrush, new Pen(highlightBrush, 2).ToImmutable()),
            Pen = new Pen(highlightBrush, 3).ToImmutable()
        }
    });

    // Build the sample graph and apply layout
    BuildSampleGraph(graphControl.Graph);
    graphControl.Graph.ApplyLayout(new HierarchicalLayout());
    await graphControl.FitGraphBounds();
  }

  private static void BuildSampleGraph(IGraph graph) {
    // Create a sample graph with group and child nodes
    var group = graph.CreateGroupNode();
    graph.AddLabel(group, "Group 1");

    var n1 = graph.CreateNode();
    var n2 = graph.CreateNode();
    var n3 = graph.CreateNode();
    graph.SetParent(n3, group);
    var n4 = graph.CreateNode();
    graph.SetParent(n4, group);
    var n5 = graph.CreateNode();
    graph.SetParent(n5, group);

    graph.CreateEdge(n5, n3);
    graph.CreateEdge(n3, n2);
    graph.CreateEdge(n3, n1);
    graph.CreateEdge(n5, n4);
    graph.CreateEdge(n5, n1);
  }

}
