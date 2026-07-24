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

using System;
using System.Linq;
using System.Threading.Tasks;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.DataBinding;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.Tooltips;

/// <summary>
///   Demonstrates how to add dynamic tooltips to graph items.
///   Tooltips are generated via the <see cref="GraphEditorInputMode.QueryItemToolTip"/> event
///   and can display context-sensitive information about nodes, edges, ports, and labels.
/// </summary>
[Demo("Tooltips", "Demos/ApplicationFeatures")]
public class TooltipsDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;

    InitializeGraph(graph);

    graphControl.InputMode = new GraphEditorInputMode();

    InitializeTooltips();

    BuildGraph(graph);

    graph.ApplyLayout(new HierarchicalLayout());
    await graphControl.FitGraphBounds();

    graph.SetUndoEngineEnabled(true);
  }

  /// <summary>
  ///   Configures default styles and label placement for nodes, groups, and edges.
  /// </summary>
  private static void InitializeGraph(IGraph graph) {
    DemoStyles.InitDemoStyles(graph);

    // Override group node tab position and corner radius
    if (graph.GroupNodeDefaults.Style is GroupNodeStyle groupNodeStyle) {
      groupNodeStyle.TabPosition = GroupNodeStyleTabPosition.Right;
      groupNodeStyle.CornerRadius = 8;
    }

    graph.NodeDefaults.Size = new SizeD(40, 40);

    // Labels appear centered below the node
    graph.NodeDefaults.Labels.LayoutParameter =
        new ExteriorNodeLabelModel { Margins = new InsetsD(5) }.CreateParameter(ExteriorNodeLabelModel.Position.Bottom);

    // Edge labels appear below the edge path
    graph.EdgeDefaults.Labels.LayoutParameter =
        new EdgePathLabelModel { Distance = 5, AutoRotation = true }.CreateRatioParameter(0.5, EdgeSides.BelowEdge);
  }

  /// <summary>
  ///   Wires up the <see cref="GraphEditorInputMode.QueryItemToolTip"/> event so that every
  ///   hovered graph item shows a descriptive tooltip.
  /// </summary>
  private void InitializeTooltips() {
    var inputMode = (GraphEditorInputMode) graphControl.InputMode!;
    var toolTipInputMode = inputMode.ToolTipInputMode;

    toolTipInputMode.ToolTipLocationOffset = new PointD(15, 15);
    toolTipInputMode.Delay = TimeSpan.FromMilliseconds(500);
    toolTipInputMode.Duration = TimeSpan.FromSeconds(5);

    inputMode.QueryItemToolTip += (_, args) => {
      if (args.Handled) return;
      args.ToolTip = CreateTooltipContent(args.Item!);
    };
  }

  /// <summary>
  ///   Returns a plain-text tooltip for the hovered graph item.
  /// </summary>
  private static string CreateTooltipContent(IModelItem item) {
    string title = item is INode ? "Node Tooltip" :
        item is IEdge ? "Edge Tooltip" :
        item is IPort ? "Port Tooltip" : "Label Tooltip";

    string label = "";
    if (item is INode n && n.Labels.Count > 0) {
      label = n.Labels.First().Text;
    } else if (item is IEdge e && e.Labels.Count > 0) {
      label = e.Labels.First().Text;
    } else if (item is ILabel l) {
      label = l.Text;
    }

    return string.IsNullOrEmpty(label) ? title : $"{title}\nLabel: {label}";
  }

  /// <summary>
  ///   Builds a representative sample graph with regular nodes, group nodes, and labeled edges.
  /// </summary>
  private static void BuildGraph(IGraph graph) {
    var graphData = new {
        NodeList =
            new[] {
                new NodeData(0, -1, null, false), new NodeData(1, 10, "Alice", false),
                new NodeData(2, 10, "Bob", false), new NodeData(3, 10, "Carol", false),
                new NodeData(4, -1, "Dave", false), new NodeData(5, 11, "Eve", false),
                new NodeData(6, 11, "Frank", false), new NodeData(7, -1, null, false),
                new NodeData(10, -1, "Group A", true), new NodeData(11, -1, "Group B", true),
            },
        EdgeList = new[] {
            new { Source = 0, Target = 1, Label = (string?) null },
            new { Source = 0, Target = 4, Label = (string?) "delegates" },
            new { Source = 1, Target = 2, Label = (string?) null },
            new { Source = 1, Target = 3, Label = (string?) null },
            new { Source = 2, Target = 5, Label = (string?) "reports to" },
            new { Source = 3, Target = 6, Label = (string?) null },
            new { Source = 4, Target = 5, Label = (string?) null },
            new { Source = 5, Target = 7, Label = (string?) "delivers" },
            new { Source = 6, Target = 7, Label = (string?) null },
        }
    };

    var graphBuilder = new GraphBuilder(graph);

    var nodes = graphBuilder.CreateNodesSource(graphData.NodeList.Where(n => !n.IsGroup), item => item.Id);
    nodes.ParentIdProvider = item => item.ParentId >= 0 ? item.ParentId : (int?) null;
    nodes.NodeCreator.CreateLabelBinding(item => item.Label);

    var groups = graphBuilder.CreateGroupNodesSource(graphData.NodeList.Where(n => n.IsGroup), item => item.Id);
    groups.NodeCreator.CreateLabelBinding(item => item.Label);

    var edges = graphBuilder.CreateEdgesSource(graphData.EdgeList, item => item.Source, item => item.Target);
    edges.EdgeCreator.CreateLabelBinding(item => item.Label);

    graphBuilder.BuildGraph();
  }
}

internal sealed record NodeData(int Id, int ParentId, string? Label, bool IsGroup);
