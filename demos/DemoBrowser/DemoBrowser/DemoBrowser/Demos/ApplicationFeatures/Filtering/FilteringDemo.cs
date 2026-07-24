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

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using yWorks.Controls.Input;
using yWorks.Graph;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.Filtering;

/// <summary>
///   Demonstrates how to use <see cref="FilteredGraphWrapper"/> to selectively show
///   and hide nodes and edges without removing them from the underlying master graph.
/// </summary>
[Demo("Filtering", "Demos/ApplicationFeatures")]
public class FilteringDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graphControl.Graph);

    // Set up the FilteredGraphWrapper on top of the master graph.
    // Items are hidden when their tag (a bool) is set to true.
    var masterGraph = graphControl.Graph;

    var filteredGraph = new FilteredGraphWrapper(
        masterGraph, node => node.Tag is not true, edge => edge.Tag is not true);

    // Assign the filtered view to the graph control so only visible items are rendered.
    graphControl.Graph = filteredGraph;

    // Allow selecting both nodes and edges so users can choose what to filter.
    graphControl.InputMode = new GraphEditorInputMode { SelectableItems = GraphItemTypes.Node | GraphItemTypes.Edge };

    // When new items are created, initialize their tag so the predicate works (tag = false means "not filtered")
    masterGraph.NodeCreated += (_, evt) => evt.Item.Tag = false;
    masterGraph.EdgeCreated += (_, evt) => evt.Item.Tag = false;

    // Build a representative sample graph into the master graph.
    CreateRandomGraph(masterGraph, nodeCount : 20, edgeCount : 28, groupCount : 3);

    // Apply a hierarchical layout so the initial graph looks tidy.
    filteredGraph.ApplyLayout(new HierarchicalLayout { MinimumLayerDistance = 35 });
    await graphControl.FitGraphBounds();

    // Wire toolbar buttons
    InitializeToolbar(filteredGraph);
  }

  /// <summary>
  ///   Adds "Filter Items" and "Reset Filter" buttons to the demo toolbar.
  /// </summary>
  private void InitializeToolbar(FilteredGraphWrapper filteredGraph) {
    // Track whether any item is currently filtered, so it can be reset
    var resetEnabled = false;

    Toolbar.AddButton("Filter Items", () => {
      if (graphControl.Selection.Count == 0) {
        return;
      }

      // Mark all currently selected nodes and edges as filtered (hidden).
      var selectedNodes = graphControl.Selection.Nodes.ToList();
      var selectedEdges = graphControl.Selection.Edges.ToList();

      SetItemFilter(filteredGraph, selectedNodes, selectedEdges, true);

      resetEnabled = true;
    });
    var masterGraph = filteredGraph.WrappedGraph!;
    Toolbar.AddButton("Reset Filter", () => {
      if (!resetEnabled) {
        return;
      }

      // Un-filter every item in the master graph.
      SetItemFilter(filteredGraph, masterGraph.Nodes, masterGraph.Edges, false);

      resetEnabled = false;
    });
  }

  private static void SetItemFilter(FilteredGraphWrapper filteredGraph, IReadOnlyList<INode> nodes, IReadOnlyList<IEdge> edges,
      bool newFilterValue) {
    foreach (var node in nodes) {
      node.Tag = newFilterValue;
    }
    foreach (var edge in edges) {
      edge.Tag = newFilterValue;
    }

    // Notify the wrapper that predicates may have changed.
    filteredGraph.NodePredicateChanged();
    filteredGraph.EdgePredicateChanged();
  }
}
