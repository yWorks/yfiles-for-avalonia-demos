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
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.InteractiveGraphRestructuring;

/// <summary>
///   An <see cref="IPositionHandler"/> that moves a node and its subtree.
/// </summary>
public sealed class SubtreePositionHandler : IPositionHandler
{
  private readonly INode node;
  private readonly IPositionHandler nodePositionHandler;
  private readonly INodeStyle movingNodeStyle;
  private readonly Dictionary<INode, INodeStyle> nodeToNormalStyle = [];

  private RelocateSubtreeLayoutHelper layoutHelper = null!;
  private IPositionHandler compositeHandler = null!;
  private Subtree subtree = null!;

  public SubtreePositionHandler(INode node, IPositionHandler nodePositionHandler, INodeStyle movingNodeStyle) {
    this.node = node;
    this.nodePositionHandler = nodePositionHandler;
    this.movingNodeStyle = movingNodeStyle;
  }

  public IPoint Location => nodePositionHandler.Location;

  public void InitializeDrag(IInputModeContext context) {
    subtree = new Subtree(context.GetGraph()!, node);

    foreach (var subtreeNode in subtree.Nodes) {
      nodeToNormalStyle[subtreeNode] = subtreeNode.Style;
      context.GetGraph()!.SetStyle(subtreeNode, movingNodeStyle);
    }

    layoutHelper = new RelocateSubtreeLayoutHelper((GraphControl) context.CanvasControl, subtree);
    layoutHelper.InitializeLayout();

    compositeHandler = CreateCompositeHandler(subtree);
    compositeHandler.InitializeDrag(context);
  }

  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    compositeHandler.HandleMove(context, originalLocation, newLocation);
    layoutHelper.RunLayout();
  }

  public void CancelDrag(IInputModeContext context, PointD originalLocation) {
    compositeHandler.CancelDrag(context, originalLocation);
    layoutHelper.CancelLayout();
    ResetStyles(context.GetGraph()!);
  }

  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) {
    compositeHandler.DragFinished(context, originalLocation, newLocation);
    layoutHelper.StopLayout();
    ResetStyles(context.GetGraph()!);
  }

  private void ResetStyles(IGraph graph) {
    foreach (var subtreeNode in subtree.Nodes) {
      if (nodeToNormalStyle.TryGetValue(subtreeNode, out var style)) {
        graph.SetStyle(subtreeNode, style);
      }
    }
    nodeToNormalStyle.Clear();
  }

  private static IPositionHandler CreateCompositeHandler(Subtree subtree) {
    var handlers = new List<IPositionHandler>();

    foreach (var subtreeNode in subtree.Nodes) {
      var handler = subtreeNode.Lookup<IPositionHandler>();
      if (handler != null) {
        // Use the inner handler if this is a SubtreePositionHandler
        handlers.Add(handler is SubtreePositionHandler subtreeHandler ? subtreeHandler.nodePositionHandler : handler);
      }
    }

    foreach (var edge in subtree.Edges) {
      handlers.Add(new EdgePositionHandler(edge));
    }

    return PositionHandlers.Combine(handlers);
  }
}
