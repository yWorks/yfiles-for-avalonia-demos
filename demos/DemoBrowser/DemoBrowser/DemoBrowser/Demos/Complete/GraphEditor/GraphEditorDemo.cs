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
using Avalonia.Controls;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.DataBinding;
using yWorks.Graph.LabelModels;
using yWorks.Layout;
using yWorks.Layout.Hierarchical;
using yWorks.Layout.Organic;
using yWorks.Layout.Orthogonal;
using yWorks.Layout.Router;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.GraphEditor;

public class GraphEditorDemo : DemoAppDemoBase
{
  private GraphMLSupport? graphMLSupport;

  protected override async Task OnRunAsync() {
    // Configure and enable folding
    var foldingManager = new FoldingManager();
    var foldingView = foldingManager.CreateFoldingView();
    foldingView.EnqueueNavigationalUndoUnits = true;
    var graph = foldingView.Graph;
    graphControl.Graph = graph;

    // Set up the default styles for the graph
    SetDefaultStyles(graph);

    // Specify a configured input mode that enables graph editing
    graphControl.InputMode = CreateEditorMode();

    // use two finger panning to allow easier editing with touch gestures
    ConfigureTwoPointerPanning(graphControl);

    //Configure serialization
    ConfigureGraphML(graphControl);

    // build the graph from the given data set
    BuildGraph(graphControl.Graph);

    // layout and center the graph
    graphControl.Graph.ApplyLayout(new HierarchicalLayout());
    await graphControl.FitGraphBounds();

    // Enable the undo engine on the master graph
    foldingManager.MasterGraph.SetUndoEngineEnabled(true);

    // Register functionality for the buttons in this demo
    InitializeUI(graphControl);
  }

  private void ConfigureGraphML(GraphControl graphControl) {
    graphMLSupport = new GraphMLSupport(graphControl);
    const string demoNS = "demos:Demos.Complete.GraphEditor";
    var ioh = graphMLSupport.GraphMLIOHandler;
    ioh.AddXamlNamespaceMapping(demoNS, typeof(NodeData));
    ioh.AddXamlNamespaceMapping(demoNS, typeof(EdgeData));
  }

  private void BuildGraph(IGraph graph) {
    var graphData = new {
        NodeList =
            new[] {
                new NodeData { ID = 0, ParentId = -1 },
                new NodeData { ID = 1, ParentId = 11 },
                new NodeData { ID = 2, ParentId = 11 },
                new NodeData { ID = 3, ParentId = 11 },
                new NodeData { ID = 4, ParentId = 12 },
                new NodeData { ID = 5, ParentId = 12 },
                new NodeData { ID = 6, ParentId = 12 },
                new NodeData { ID = 7, ParentId = 12 },
                new NodeData { ID = 8, ParentId = 11 },
                new NodeData { ID = 9, ParentId = 11 },
                new NodeData { ID = 10, ParentId = -1 },
                new NodeData { ID = 11, ParentId = -1, Label = "Group 1", IsGroup = true },
                new NodeData { ID = 12, ParentId = 11, Label = "Group 2", IsGroup = true },
                new NodeData { ID = 13, ParentId = -1, Label = "Group 3", IsGroup = true },
                new NodeData { ID = 14, ParentId = 13 },
                new NodeData { ID = 15, ParentId = 13 },
                new NodeData { ID = 16, ParentId = 13 },
                new NodeData { ID = 17, ParentId = 13 },
                new NodeData { ID = 18, ParentId = 13 }
            },
        EdgeList = new[] {
            new EdgeData { Id = 0, Source = 0, Target = 1 },
            new EdgeData { Id = 1, Source = 1, Target = 2 },
            new EdgeData { Id = 2, Source = 1, Target = 3 },
            new EdgeData { Id = 3, Source = 2, Target = 4 },
            new EdgeData { Id = 4, Source = 2, Target = 9 },
            new EdgeData { Id = 5, Source = 4, Target = 6 },
            new EdgeData { Id = 6, Source = 6, Target = 8 },
            new EdgeData { Id = 7, Source = 3, Target = 5 },
            new EdgeData { Id = 8, Source = 5, Target = 7 },
            new EdgeData { Id = 9, Source = 17, Target = 14 },
            new EdgeData { Id = 10, Source = 17, Target = 15 },
            new EdgeData { Id = 11, Source = 18, Target = 16 },
            new EdgeData { Id = 12, Source = 16, Target = 10 },
            new EdgeData { Id = 13, Source = 9, Target = 17 },
            new EdgeData { Id = 14, Source = 9, Target = 18 }
        }
    };

    var graphBuilder = new GraphBuilder(graph);
    var nodes = graphBuilder.CreateNodesSource(graphData.NodeList.Where(item => !item.IsGroup), item => item.ID);
    nodes.ParentIdProvider = item => item.ParentId;
    var groups = graphBuilder.CreateGroupNodesSource(graphData.NodeList.Where(item => item.IsGroup), item => item.ID);
    groups.ParentIdProvider = item => item.ParentId;
    groups.NodeCreator.CreateLabelBinding(item => item.Label);
    var edges = graphBuilder.CreateEdgesSource(graphData.EdgeList, item => item.Source, item => item.Target);

    graphBuilder.BuildGraph();
  }

  private GraphEditorInputMode CreateEditorMode() {
    var mode = new GraphEditorInputMode { OrthogonalEdgeEditingContext = { Enabled = false } };
    mode.EditLabelInputMode.TextEditorInputMode.TextBoxPlacementPolicy = TextBoxPlacementPolicy.MoveTextBox;
    // Fix the top right location of a group node when toggling collapse/expand
    mode.NavigationInputMode.AutoGroupNodeAlignmentPolicy = NodeAlignmentPolicy.TopRight;

    // Make bend creation more important than moving of selected edges.
    // As a result, dragging a selected edge (not its bends) will create a new bend instead of moving all bends.
    // This is especially nicer in conjunction with orthogonal edge editing because this would create additional bends
    // every time the edge is moved otherwise
    mode.CreateBendInputMode.Priority = mode.MoveSelectedItemsInputMode.Priority - 1;

    return mode;
  }

  /// <summary>
  ///   Sets default styles to the graph.
  /// </summary>
  private void SetDefaultStyles(IGraph graph) {
    // Assign the default demo styles
    DemoStyles.InitDemoStyles(graph, foldingEnabled : true, orthogonalEdgeEditing : true);

    // Set the default node label position to centered below the node with the FreeNodeLabelModel that supports label
    // snapping
    graph.NodeDefaults.Labels.LayoutParameter = FreeNodeLabelModel.Instance.CreateParameter(new PointD(0.5, 1.0),
        new PointD(0, 10), new PointD(0.5, 0.0), new PointD(0, 0));

    // Set the default edge label position with the SmartEdgeLabelModel that supports label snapping
    graph.EdgeDefaults.Labels.LayoutParameter = new SmartEdgeLabelModel().CreateParameterFromCenter();
  }

  /// <summary>
  ///   Binds various actions to buttons in the demo's toolbar.
  /// </summary>
  private void InitializeUI(GraphControl graphControl) {
    var geim = (GraphEditorInputMode) graphControl.InputMode!;
    Toolbar.AddToggleButton("Snapping", value => geim.SnapContext.Enabled = value);
    Toolbar.AddToggleButton("Orthogonal", value => geim.OrthogonalEdgeEditingContext.Enabled = value);
    Toolbar.AddButton("Save", () => graphMLSupport?.Save(true));
    Toolbar.AddButton("Load", () => graphMLSupport?.Open());

    ((Panel) Toolbar.Container).Children.Add(new Button {
        Content = "Layout",
        Classes = { "menu-button" },
        Flyout = new MenuFlyout {
            Items = {
                CreateMenuItem("Hierarchical", graphControl, () => new HierarchicalLayout()),
                CreateMenuItem("Organic", graphControl, () => new OrganicLayout { DefaultPreferredEdgeLength = 120 }),
                CreateMenuItem("Orthogonal", graphControl, () => new OrthogonalLayout()),
                CreateMenuItem("Make edges orthogonal", graphControl, () => new EdgeRouter())
            }
        }
    });
  }

  private static MenuItem CreateMenuItem(string header, GraphControl graphControl, Func<ILayoutAlgorithm> newAlgorithm) {
    var menuItem = new MenuItem { Header = header };
    menuItem.Click += (_, _) => graphControl.ApplyLayoutAnimated(newAlgorithm(), TimeSpan.FromSeconds(1));
    return menuItem;
  }

  /// <summary>
  ///   Configures two-finger panning on the given input mode by disabling
  ///   <see cref="MoveViewportInputMode.AllowSinglePointerMovement"/>
  ///   and additionally re-configures gestures to immediately act upon touch-down instead of waiting for a long-press.
  /// </summary>
  private void ConfigureTwoPointerPanning(GraphControl graphControl) {
    var inputMode = graphControl.InputMode;
    if (inputMode is GraphEditorInputMode geim) {
      // start marquee selection on long press to allow other gestures to start on a simple single press
      geim.MarqueeSelectionInputMode.BeginRecognizerTouch = EventRecognizers.TouchPrimaryLongPress;

      // set gestures to an immediate touch-down recognizer instead of the long-press recognizer
      geim.MoveSelectedItemsInputMode.BeginRecognizerTouch = EventRecognizers.TouchPrimaryDown;
      geim.CreateEdgeInputMode.BeginRecognizerTouch = EventRecognizers.TouchPrimaryDown;
      geim.CreateBendInputMode.BeginRecognizerTouch = EventRecognizers.TouchPrimaryDown;
      geim.HandleInputMode.BeginRecognizerTouch = EventRecognizers.TouchPrimaryDown;
      geim.MoveUnselectedItemsInputMode.BeginRecognizerTouch = EventRecognizers.TouchPrimaryDown;

      // make sure that starting the input modes above has higher priority than moving the viewport
      geim.MoveViewportInputMode.Priority = geim.MarqueeSelectionInputMode.Priority - 1;
    }
  }
}

public sealed class NodeData
{
  public int ID { get; set; }

  public int ParentId { get; set; }

  public string? Label { get; set; }

  public bool IsGroup { get; set; }
}

public sealed class EdgeData
{
  public int Id { get; set; }

  public int Source { get; set; }

  public int Target { get; set; }
}
