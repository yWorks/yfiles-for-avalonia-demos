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
using yWorks.Graph.DataBinding;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.InteractiveGraphRestructuring;

[Demo("Interactive Graph Restructuring", "Demos/Input")]
public class InteractiveGraphRestructuringDemo : DemoAppDemoBase
{
  private Subtree? subTree;

  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;

    DemoStyles.InitDemoStyles(graph, orthogonalEdgeEditing : true);
    graph.NodeDefaults.ShareStyleInstance = false;

    InitializeHighlightDecorator(graph);
    InitializeInputMode(graph);
    LoadGraph(graph);

    await graphControl.FitGraphBounds();
  }

  private void InitializeHighlightDecorator(IGraph graph) {
    graph.GetDecorator().Nodes.HighlightRenderer.AddConstant(new NodeStyleIndicatorRenderer {
        NodeStyle = new RectangleNodeStyle {
            CornerStyle = CornerStyle.Round,
            Brush = null,
            Pen = new Pen(new SolidColorBrush(Color.Parse("#00d8ff")), 5).ToImmutable()
        },
        Margins = new InsetsD(8)
    });
  }

  private void InitializeInputMode(IGraph graph) {
    var mode = new GraphEditorInputMode {
        SelectableItems = GraphItemTypes.None,
        AllowCreateBend = false,
        AllowCreateEdge = false,
        AllowCreateNode = false,
        MoveUnselectedItemsInputMode = { Enabled = true },
        MarqueeSelectionInputMode = { Enabled = false },
        ItemHoverInputMode = { Enabled = true, HoverItems = GraphItemTypes.Node },
        MoveViewportInputMode = { BeginRecognizer = EventRecognizers.MouseDrag }
    };
    graphControl.InputMode = mode;

    // Node style used while a subtree node is being moved
    var movingNodeStyle = DemoStyles.CreateDemoNodeStyle(Themes.Palette12);
    movingNodeStyle.Pen = new Pen(movingNodeStyle.Pen?.Brush, 3.5).ToImmutable();

    // Normal and hovered stroke for highlighting subtree
    var defaultStyle = (RectangleNodeStyle) graph.NodeDefaults.Style;
    var defaultFill = defaultStyle.Pen?.Brush;
    var normalStroke = new Pen(defaultFill, 1.5).ToImmutable();
    var hoveredThickStroke = new Pen(defaultFill, 3.5).ToImmutable();

    // Position handler wrapping: moves whole subtree when a node is dragged
    graph.GetDecorator().Nodes.PositionHandler
        .AddWrapperFactory((node, handler) => new SubtreePositionHandler(node, handler!, movingNodeStyle));

    // Hover effect: highlight the entire subtree
    mode.ItemHoverInputMode.HoveredItemChanged += (_, evt) => {
      if (subTree != null) {
        foreach (var node in subTree.Nodes) {
          if (node.Style is RectangleNodeStyle style) {
            graph.SetStyle(node,
                new RectangleNodeStyle {
                    Brush = style.Brush,
                    Pen = normalStroke,
                    CornerStyle = style.CornerStyle,
                    CornerSize = style.CornerSize
                });
          }
        }
      }

      if (evt.Item is INode newItem) {
        subTree = new Subtree(graph, newItem);
        foreach (var node in subTree.Nodes) {
          if (node.Style is RectangleNodeStyle style) {
            graph.SetStyle(node,
                new RectangleNodeStyle {
                    Brush = style.Brush,
                    Pen = hoveredThickStroke,
                    CornerStyle = style.CornerStyle,
                    CornerSize = style.CornerSize
                });
          }
        }
      } else {
        subTree = null;
      }
      graphControl.Invalidate();
    };
  }

  private void LoadGraph(IGraph graph) {
    var graphBuilder = new GraphBuilder(graph);

    var nodesSource = graphBuilder.CreateNodesSource(GraphData.NodesSource, data => data.Id);
    nodesSource.NodeCreator.LayoutProvider = data =>
        new RectD(data.X, data.Y, graph.NodeDefaults.Size.Width, graph.NodeDefaults.Size.Height);

    graphBuilder.CreateEdgesSource(GraphData.EdgesSource, data => data.Source, data => data.Target);

    graphBuilder.BuildGraph();

    // Add bends from edge data
    foreach (var edge in graph.Edges) {
      if (edge.Tag is EdgeData edgeData) {
        foreach (var bend in edgeData.Bends) {
          graph.AddBend(edge, bend);
        }
      }
    }
  }
}
