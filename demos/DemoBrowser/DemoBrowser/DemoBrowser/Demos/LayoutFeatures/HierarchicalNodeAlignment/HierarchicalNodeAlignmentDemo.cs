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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media;
using yWorks.Analysis;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalNodeAlignment;

[Demo("Hierarchical Node Alignment", "Demos/LayoutFeatures")]
public class HierarchicalNodeAlignmentDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    BuildGraph();

    // Find edges forming the longest path (requires an acyclic graph)
    var cycleEdges = GetCycleEdges();
    var longestPathEdges = new LongestPath {
        SubgraphEdges = { Excludes = { Source = cycleEdges } }
    }.Run(graph).Edges;

    // Style longest-path edges to highlight them
    var criticalEdgeStyle = DemoStyles.CreateDemoEdgeStyle(new SolidColorBrush(0xFFD70CA6), 3);
    foreach (var edge in graph.Edges) {
      if (longestPathEdges.Contains(edge)) {
        graph.SetStyle(edge, criticalEdgeStyle);
      }
    }

    // Prioritize edges on the longest path for layout alignment
    var layoutData = new HierarchicalLayoutData<INode, IEdge, IModelItem, ILabel, ILabel> {
        CriticalEdgePriorities = { MapperFunction = edge => longestPathEdges.Contains(edge) ? 10 : 1 }
    };

    graph.ApplyLayout(new HierarchicalLayout(), layoutData);

    await graphControl.FitGraphBounds();
  }

  /// <summary>Returns edges that create cycles in the graph (feedback edges and self-loops).</summary>
  private IEnumerable<IEdge> GetCycleEdges() {
    var feedbackResult = new FeedbackEdgeSet().Run(graph);
    return graph.Edges.Where(e => feedbackResult.FeedbackEdgeSet.Contains(e) || e.IsSelfLoop());
  }

  private void BuildGraph() {
    var nodes = new INode[15];
    for (var i = 0; i < 15; i++) {
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30));
    }

    graph.CreateEdge(nodes[8], nodes[10]);
    graph.CreateEdge(nodes[8], nodes[9]);
    graph.CreateEdge(nodes[11], nodes[12]);
    graph.CreateEdge(nodes[11], nodes[13]);
    graph.CreateEdge(nodes[13], nodes[14]);
    graph.CreateEdge(nodes[10], nodes[3]);
    graph.CreateEdge(nodes[10], nodes[0]);
    graph.CreateEdge(nodes[9], nodes[1]);
    graph.CreateEdge(nodes[9], nodes[2]);
    graph.CreateEdge(nodes[10], nodes[11]);
    graph.CreateEdge(nodes[13], nodes[4]);
    graph.CreateEdge(nodes[4], nodes[5]);
    graph.CreateEdge(nodes[4], nodes[6]);
    graph.CreateEdge(nodes[4], nodes[7]);
    graph.CreateEdge(nodes[11], nodes[14]);
  }
}
