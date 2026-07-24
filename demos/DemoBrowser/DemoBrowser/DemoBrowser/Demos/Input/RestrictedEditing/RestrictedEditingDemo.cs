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
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.DataBinding;
using yWorks.Utils;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.InteractiveGraphRestructuring;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.RestrictedEditing;

[Demo("Restricted Editing", "Demos/Input")]
public class RestrictedEditingDemo : DemoAppDemoBase
{
  private IContextLookupChainLink? edgePositionHandlerLink;

  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    var mode = ConfigureUserInteraction();

    CreateSampleGraph(graph);

    await graphControl.FitGraphBounds();

    graph.SetUndoEngineEnabled(true);

    InitializeUI(mode);
  }

  private GraphEditorInputMode ConfigureUserInteraction() {
    var mode = AllowEditing(new GraphEditorInputMode(), false);
    graphControl.InputMode = mode;
    return mode;
  }

  private void InitializeUI(GraphEditorInputMode mode) {
    Toolbar.AddSelect<string>("Editing Operations", [
        new SelectOption<string>("none", "None"),
        new SelectOption<string>("moving", "Moving Items"),
        new SelectOption<string>("all", "All")
    ], value => ConfigureEditing(mode, value), "none");
  }

  private void ConfigureEditing(GraphEditorInputMode mode, string operations) {
    if (edgePositionHandlerLink != null) {
      graph.GetDecorator().Edges.Remove(edgePositionHandlerLink);
    }
    if (operations == "none") {
      AllowEditing(mode, false);
    } else if (operations == "moving") {
      AllowEditing(mode, false);
      mode.ShowHandleItems = GraphItemTypes.Bend;
      mode.MoveSelectedItemsInputMode.Enabled = true;
      mode.MoveUnselectedItemsInputMode.Enabled = true;
      // add position handler to move edges
      edgePositionHandlerLink = graph.GetDecorator().Edges.PositionHandler.AddFactory(edge => new EdgePositionHandler(edge));
    } else {
      AllowEditing(mode, true);
    }
  }

  private GraphEditorInputMode AllowEditing(GraphEditorInputMode mode, bool enabled) {
    mode.AllowAddLabel = enabled;
    mode.AllowAdjustGroupNodeSize = enabled;
    mode.AllowClipboardOperations = enabled;
    mode.AllowCreateBend = enabled;
    mode.AllowCreateEdge = enabled;
    mode.AllowCreateNode = enabled;
    mode.AllowDuplicate = enabled;
    mode.AllowEditLabel = enabled;
    mode.AllowEditLabelOnDoubleClick = enabled;
    mode.AllowGroupingOperations = enabled;
    mode.AllowGroupSelection = enabled;
    mode.AllowPaste = enabled;
    mode.AllowReparentNodes = enabled;
    mode.AllowReparentToNonGroupNodes = enabled;
    mode.AllowReverseEdge = enabled;
    mode.AllowUndoOperations = enabled;
    mode.AllowUngroupSelection = enabled;
    mode.DeletableItems = enabled ? GraphItemTypes.All : GraphItemTypes.None;
    mode.ShowHandleItems = enabled ? GraphItemTypes.All : GraphItemTypes.None;
    mode.MoveSelectedItemsInputMode.Enabled = enabled;
    mode.MoveUnselectedItemsInputMode.Enabled = enabled;
    return mode;
  }

  private static void CreateSampleGraph(IGraph graph) {
    var graphBuilder = new GraphBuilder(graph);

    var nodesSource = graphBuilder.CreateNodesSource(SampleData.Nodes, data => data.Id);
    nodesSource.NodeCreator.LayoutProvider = data => new RectD(data.X, data.Y, data.Width, data.Height);
    nodesSource.ParentIdProvider = data => data.Parent;

    var groupsSource = graphBuilder.CreateGroupNodesSource(SampleData.Groups, data => data.Id);
    groupsSource.NodeCreator.LayoutProvider = data => new RectD(data.X, data.Y, data.Width, data.Height);
    groupsSource.ParentIdProvider = data => data.Parent;

    graphBuilder.CreateEdgesSource(SampleData.Edges, data => data.Src, data => data.Tgt);

    graphBuilder.BuildGraph();

    foreach (var edge in graph.Edges) {
      if (edge.Tag is RestrictedEdgeData edgeData) {
        foreach (var bend in edgeData.Bends) {
          graph.AddBend(edge, bend);
        }
      }
    }
  }
}
