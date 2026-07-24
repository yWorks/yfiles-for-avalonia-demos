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
using yWorks.Geometry;
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.InteractiveGraphRestructuring;

/// <summary>
///   Holds the nodes and edges of a subtree rooted at a specific node.
/// </summary>
public sealed class Subtree
{
  private readonly IGraph graph;

  public INode Root { get; }

  public HashSet<INode> Nodes { get; } = [];

  public HashSet<IEdge> Edges { get; } = [];

  public Subtree(IGraph graph, INode root) {
    this.graph = graph;
    Root = root;
    InitializeSubtree(root);
    NewParent = Parent;
  }

  public IEdge? ParentToRootEdge => graph.InEdgesAt(Root).FirstOrDefault();

  public INode? Parent => ParentToRootEdge?.GetSourceNode();

  public INode? NewParent { get; set; }

  public void SetParent(INode? parent) {
    var edge = ParentToRootEdge;
    if (parent != null && edge != null) {
      graph.SetEdgePorts(edge, parent.Ports.First(), edge.TargetPort);
      graph.ClearBends(edge);
    }
  }

  public RectD Bounds {
    get {
      var subtreeBounds = RectD.Empty;
      foreach (var node in Nodes) {
        subtreeBounds = RectD.Add(subtreeBounds, node.Layout.ToRectD());
      }
      return subtreeBounds;
    }
  }

  private void InitializeSubtree(INode root) {
    foreach (var outEdge in graph.OutEdgesAt(root)) {
      Edges.Add(outEdge);
      InitializeSubtree(outEdge.GetTargetNode());
    }
    Nodes.Add(root);
  }
}
