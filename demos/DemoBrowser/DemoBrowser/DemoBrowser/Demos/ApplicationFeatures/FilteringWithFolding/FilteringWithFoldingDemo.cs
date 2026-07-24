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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.FilteringWithFolding;

/// <summary>
///   Demonstrates how to combine <see cref="FilteredGraphWrapper"/> and
///   <see cref="FoldingManager"/> so that filtering and folding work together
///   on the same graph.
/// </summary>
[Demo("Filtering With Folding", "Demos/ApplicationFeatures")]
public class FilteringWithFoldingDemo : DemoAppDemoBase
{
  private FilteredGraphWrapper? filteredGraph;
  private IGraph? masterGraph;

  protected override async Task OnRunAsync() {
    // Step 1: Create the flat master graph.
    masterGraph = new DefaultGraph();
    DemoStyles.InitDemoStyles(masterGraph, foldingEnabled : true);

    // Ensure every newly created item gets a fresh FilterTag so the predicates work.
    masterGraph.NodeCreated += (_, evt) => evt.Item.Tag = new FilterTag();
    masterGraph.EdgeCreated += (_, evt) => evt.Item.Tag = new FilterTag();

    // Step 2: Wrap with FilteredGraphWrapper — items whose tag.Filtered = true are hidden.
    filteredGraph = new FilteredGraphWrapper(masterGraph,
        node => node.Tag is FilterTag { Filtered: false },
        edge => edge.Tag is FilterTag { Filtered: false });

    // Step 3: Wrap the filtered view with FoldingManager so folding operates on the already-filtered graph.
    var foldingManager = new FoldingManager(filteredGraph);
    var foldingView = foldingManager.CreateFoldingView();
    graphControl.Graph = foldingView.Graph;

    // Allow selecting nodes and edges for filtering.
    graphControl.InputMode = new GraphEditorInputMode { SelectableItems = GraphItemTypes.Node | GraphItemTypes.Edge };

    // Build a representative sample graph into the master graph.
    BuildSampleGraph(masterGraph);

    // Apply a hierarchical layout and fit the view.
    graphControl.Graph.ApplyLayout(new HierarchicalLayout { MinimumLayerDistance = 35 });
    await graphControl.FitGraphBounds();

    // Enable undo on the master graph.
    masterGraph.SetUndoEngineEnabled(true);

    InitializeToolbar();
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

  private void InitializeToolbar() {
    var resetEnabled = false;

    Toolbar.AddButton("Filter Items", () => {
      if (filteredGraph == null || masterGraph == null || graphControl.Selection.Count == 0) {
        return;
      }

      // Mark selected items (in the folding view) as filtered.
      // We look up the corresponding master-graph items via the folding view.
      var selectedNodes = graphControl.Selection.Nodes.ToList();
      var selectedEdges = graphControl.Selection.Edges.ToList();

      SetItemFilter(selectedNodes, selectedEdges, true);

      resetEnabled = true;
    });

    Toolbar.AddButton("Reset Filter", () => {
      if (!resetEnabled || filteredGraph == null || masterGraph == null) {
        return;
      }

      // Mark all items (in the folding view) as not filtered.
      SetItemFilter(masterGraph.Nodes, masterGraph.Edges, false);

      resetEnabled = false;
    });
  }

  private void SetItemFilter(IReadOnlyList<INode> nodes, IReadOnlyList<IEdge> edges, bool newFilterValue) {
    foreach (var node in nodes) {
      if (node.Tag is FilterTag t) {
        t.Filtered = newFilterValue;
      }
    }
    foreach (var edge in edges) {
      if (edge.Tag is FilterTag t) {
        t.Filtered = newFilterValue;
      }
    }

    filteredGraph!.NodePredicateChanged();
    filteredGraph.EdgePredicateChanged();
  }

  protected override void OnCancelled() {
    base.OnCancelled();
    filteredGraph = null;
    masterGraph = null;
  }
}

/// <summary>
///   Tag class that tracks whether a graph item is currently filtered out.
/// </summary>
internal sealed class FilterTag
{
  public bool Filtered { get; set; } = false;
}
