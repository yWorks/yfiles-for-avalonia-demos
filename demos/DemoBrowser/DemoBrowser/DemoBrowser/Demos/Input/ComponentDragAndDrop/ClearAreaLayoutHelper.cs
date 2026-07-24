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
using yWorks.Controls;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Layout;
using yWorks.Layout.Partial;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ComponentDragAndDrop;

/// <summary>
///   Performs layout and animation during a drag and drop operation using ClearAreaLayout.
///   Clears space in the graph for a component that is being dragged.
/// </summary>
public sealed class ClearAreaLayoutHelper
{
  private readonly GraphControl graphControl;
  private readonly bool keepComponents;
  private PointD oldLocation;
  private GivenCoordinatesLayoutData<INode, IEdge, ILabel, ILabel> resetToOriginalGraphStageData = new();
  private LayoutExecutor? executor;
  private ClearAreaLayout? clearAreaLayout;

  /// <summary>The current drag location.</summary>
  public PointD Location { get; set; }

  /// <summary>The component being dragged.</summary>
  public IEnumerable<INode> Component { get; set; }

  private IGraph Graph => graphControl.Graph;

  private bool layoutIsRunning;
  private bool layoutPending;
  private bool canceled;
  private bool finished;

  public ClearAreaLayoutHelper(GraphControl graphControl, IEnumerable<INode> component, bool keepComponents) {
    this.graphControl = graphControl;
    this.Component = component;
    this.keepComponents = keepComponents;
    oldLocation = GetCenter(component);
    Location = oldLocation;
  }

  private PointD GetCenter(IEnumerable<INode> nodes) {
    var bounds = RectD.Empty;
    foreach (var node in nodes) {
      bounds = RectD.Add(bounds, node.Layout.ToRectD());
    }
    return bounds.GetCenter();
  }

  public void InitializeLayout() {
    resetToOriginalGraphStageData = CreateGivenCoordinateStageData();
    executor = CreateDraggingLayoutExecutor();
  }

  private GivenCoordinatesLayoutData<INode, IEdge, ILabel, ILabel> CreateGivenCoordinateStageData() {
    var data = new GivenCoordinatesLayoutData<INode, IEdge, ILabel, ILabel>();
    var componentSet = new HashSet<INode>(Component);

    foreach (var node in Graph.Nodes.Where(n => !componentSet.Contains(n))) {
      data.NodeLocations.Mapper[node] = node.Layout.GetTopLeft();
      data.NodeSizes.Mapper[node] = node.Layout.ToSizeD();
    }
    foreach (var edge in Graph.Edges.Where(e =>
        !componentSet.Contains(e.GetSourceNode()) || !componentSet.Contains(e.GetTargetNode()))) {
      data.EdgePaths.Mapper[edge] = edge.GetPathPoints();
    }
    return data;
  }

  private LayoutExecutor CreateDraggingLayoutExecutor() {
    clearAreaLayout = new ClearAreaLayout { ClearAreaStrategy = ClearAreaStrategy.PreserveShapes };
    clearAreaLayout.ConfigureAreaOutline(Component, 10);
    var layout = new GivenCoordinatesLayout(clearAreaLayout);
    var layoutData = new CompositeLayoutData<INode, IEdge, ILabel, ILabel>(resetToOriginalGraphStageData,
        new ClearAreaLayoutData<INode, IEdge, ILabel, ILabel> {
            ComponentIds = { MapperFunction = node => keepComponents ? (int?) node.Tag : null }
        });

    var componentSet = new HashSet<INode>(Component);
    var filteredGraph = new FilteredGraphWrapper(Graph, node => !componentSet.Contains(node));
    return new LayoutExecutor(graphControl, filteredGraph, layout) {
        LayoutData = layoutData,
        AnimationDuration = TimeSpan.FromMilliseconds(150),
        RunInThread = false,
        AnimateViewport = false
    };
  }

  private LayoutExecutor CreateCanceledLayoutExecutor() {
    return new LayoutExecutor(graphControl, new GivenCoordinatesLayout()) {
        LayoutData = resetToOriginalGraphStageData,
        AnimationDuration = TimeSpan.FromMilliseconds(150),
        RunInThread = false
    };
  }

  private LayoutExecutor CreateFinishedLayoutExecutor() {
    var layout = new GivenCoordinatesLayout(new ClearAreaLayout { ClearAreaStrategy = ClearAreaStrategy.PreserveShapes });
    var layoutData = new CompositeLayoutData<INode, IEdge, ILabel, ILabel>(resetToOriginalGraphStageData,
        new ClearAreaLayoutData<INode, IEdge, ILabel, ILabel> {
            AreaNodes = {Source = Component},
            ComponentIds = { MapperFunction = node => keepComponents ? (int?) node.Tag : null }
        });

    return new LayoutExecutor(graphControl, layout) {
        LayoutData = layoutData,
        AnimationDuration = TimeSpan.FromMilliseconds(150),
        RunInThread = false,
        AnimateViewport = false
    };
  }

  public void RunLayout() {
    if (layoutIsRunning) {
      layoutPending = true;
      return;
    }
    _ = RunLayoutCore();
  }

  private async Task RunLayoutCore() {
    do {
      layoutIsRunning = true;
      layoutPending = false;

      if (canceled) {
        executor = CreateCanceledLayoutExecutor();
      } else if (finished) {
        executor = CreateFinishedLayoutExecutor();
      } else {
        UpdateOutline();
      }
      await executor!.Start();
      layoutIsRunning = false;
    } while (layoutPending);
  }

  private void UpdateOutline() {
    if (Location != oldLocation) {
      var delta = Location - oldLocation;
      clearAreaLayout?.MoveAreaOutline(delta);
      oldLocation = Location;
    }
  }

  public void CancelLayout() {
    executor?.Stop();
    canceled = true;
    RunLayout();
  }

  public void FinishLayout() {
    executor?.Stop();
    finished = true;
    RunLayout();
  }
}
