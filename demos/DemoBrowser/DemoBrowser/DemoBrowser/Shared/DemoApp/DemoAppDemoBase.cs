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
using System.Threading;
using System.Threading.Tasks;
using yWorks.Controls;
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

public abstract class DemoAppDemoBase : IDisposable
{
  private static readonly Random Random = new();

  private CancellationTokenRegistration? registration;

  protected GraphControl graphControl { get; private set; } = null!;

  protected IMenu Toolbar { get; private set; } = null!;

  protected IMenu Sidebar { get; private set; } = null!;

  protected IGraph graph { get; private set; } = null!;

  public async Task RunAsync(GraphControl graphControl, IMenu toolbar, IMenu sidebar, CancellationToken token) {
    registration = token.Register(OnCancelled);
    this.graphControl = graphControl;
    graph = this.graphControl.Graph;
    Toolbar = toolbar;
    Sidebar = sidebar;
    try {
      await OnRunAsync().ConfigureAwait(false);
    } catch (Exception ex) {
      Console.WriteLine("Caught exception: " + ex);
      throw;
    }
  }

  protected virtual void OnCancelled() { }

  protected abstract Task OnRunAsync();

  public void Dispose() {
    registration?.Dispose();
    graphControl = null!;
    graph = null!;
    Toolbar = null!;
    Sidebar = null!;
  }

  protected void CreateRandomGraph(
      IGraph? graph = null,
      int? nodeCount = null,
      int? edgeCount = null,
      int? groupCount = null,
      Action<INode, int>? onNodeCreated = null,
      Action<IEdge, int>? onEdgeCreated = null) {
    graph ??= this.graph;

    var actualNodeCount = nodeCount ?? 10;
    var desiredEdges = edgeCount.HasValue
        ? Math.Max(0, Math.Min(edgeCount.Value, actualNodeCount * Math.Max(0, actualNodeCount - 1)))
        : Math.Max(0, actualNodeCount - 1);

    var nodes = new List<INode>(actualNodeCount);
    var edges = new List<IEdge>(desiredEdges);

    var remainingEdges = desiredEdges;

    var root = graph.CreateNode();
    nodes.Add(root);

    for (var i = 1; i < actualNodeCount; i++) {
      var node = graph.CreateNode();
      nodes.Add(node);

      if (remainingEdges > 0) {
        var parentIndex = Random.Next(i);
        var edge = graph.CreateEdge(nodes[parentIndex], node);
        edges.Add(edge);
        remainingEdges--;
      }
    }

    var groupsToCreate = Math.Max(0, groupCount ?? 0);
    if (groupsToCreate > 0) {
      var availableNodes = new List<INode>(nodes);
      for (var i = 0; i < groupsToCreate; i++) {
        var groupNode = graph.CreateGroupNode();
        var contentCount = Math.Max(1, (int) Math.Round(availableNodes.Count * Random.NextDouble() * 0.3));

        for (var j = 0; j < contentCount && availableNodes.Count > 0; j++) {
          var index = Random.Next(availableNodes.Count);
          var child = availableNodes[index];
          availableNodes.RemoveAt(index);
          graph.SetParent(child, groupNode);
        }

        availableNodes.Add(groupNode);
        nodes.Add(groupNode);
      }
    }

    var nodeArray = nodes.ToArray();
    while (remainingEdges > 0) {
      var from = nodeArray[Random.Next(nodeArray.Length)];
      var to = nodeArray[Random.Next(nodeArray.Length)];

      if (ReferenceEquals(from, to) || graph.GetEdge(from, to) != null) {
        continue;
      }

      edges.Add(graph.CreateEdge(from, to));
      remainingEdges--;
    }

    if (onNodeCreated != null) {
      for (var i = 0; i < nodes.Count; i++) {
        onNodeCreated(nodes[i], i);
      }
    }

    if (onEdgeCreated != null) {
      for (var i = 0; i < edges.Count; i++) {
        onEdgeCreated(edges[i], i);
      }
    }
  }
}
