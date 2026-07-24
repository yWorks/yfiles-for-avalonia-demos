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

using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.PortLocationModels;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.TouchCustomization;

[Demo("Touch Interaction", "Demos/Input")]
public class TouchCustomizationDemo : DemoAppDemoBase
{
  private GraphEditorInputMode mode = null!;

  protected override async Task OnRunAsync() {
    // Enable folding
    var foldingManager = new FoldingManager();
    var foldingView = foldingManager.CreateFoldingView();
    graphControl.Graph = foldingView.Graph;

    var graph = graphControl.Graph;
    InitializeGraph(graph);

    mode = CreateEditorMode();
    ConfigureCustomHandles(graph);
    ConfigurePortInteraction(graph);
    ConfigureSelectionIndication(graph);
    graphControl.InputMode = mode;

    PopulateGraph(graph);

    // Enable undo on the master graph
    foldingManager.MasterGraph.SetUndoEngineEnabled(true);

    await graphControl.FitGraphBounds();

    InitializeUI();
  }

  private void InitializeGraph(IGraph graph) {
    graph.NodeDefaults.Size = new SizeD(100, 60);
    DemoStyles.InitDemoStyles(graph);

    var brush = new SolidColorBrush(Color.Parse("#662b00"));
    graph.EdgeDefaults.Style = new PolylineEdgeStyle {
        Pen = new Pen(brush, 4).ToImmutable(), TargetArrow = new Arrow(ArrowType.Triangle, brush)
    };
  }

  private GraphEditorInputMode CreateEditorMode() {
    var geim = new GraphEditorInputMode {
        ContextMenuItems = GraphItemTypes.Node | GraphItemTypes.Edge | GraphItemTypes.Label | GraphItemTypes.Bend,
        AllowCreateNode = false,
        AllowCreateBend = false,
        AllowCreateEdge = false
    };

    // Disable default edge creation and marquee selection for touch usage
    geim.CreateEdgeInputMode.Enabled = false;
    geim.MarqueeSelectionInputMode.Enabled = false;

    // Auto-commit label edits when focus is lost (common on touch)
    geim.EditLabelInputMode.TextEditorInputMode.AutoCommitOnFocusLost = true;

    // Configure touch start gestures to begin on primary touch down
    geim.HandleInputMode.BeginRecognizerTouch = EventRecognizers.TouchPrimaryDown;
    geim.MoveSelectedItemsInputMode.BeginRecognizerTouch = EventRecognizers.TouchPrimaryDown;

    // Enable lasso selection
    geim.LassoSelectionInputMode.Enabled = true;
    // Configure touch finish gesture for lasso selection
    geim.LassoSelectionInputMode.FinishRecognizerTouch = EventRecognizers.TouchPrimaryUp;
    geim.LassoSelectionInputMode.FinishRecognizer = EventRecognizers.MouseLeftUp;

    // Fix group node alignment when collapsing/expanding
    geim.NavigationInputMode.AutoGroupNodeAlignmentPolicy = NodeAlignmentPolicy.TopRight;

    // Enable drag and drop from palette
    geim.NodeDropInputMode.Enabled = true;
    geim.NodeDropInputMode.IsGroupNodePredicate = node => node.Style is GroupNodeStyle;
    geim.NodeDropInputMode.ShowPreview = true;

    // Context menu
    geim.PopulateItemContextMenu += (_, args) => PopulateContextMenu(args);

    return geim;
  }

  private void PopulateContextMenu(PopulateItemContextMenuEventArgs<IModelItem> args) {
    if (args.Handled) {
      return;
    }

    var item = args.Item;

    // Ensure the item is selected
    if (item != null && !graphControl.Selection.Contains(item)) {
      graphControl.Selection.Clear();
      graphControl.Selection.Add(item);
      graphControl.CurrentItem = item;
    } else if (item == null) {
      graphControl.Selection.Clear();
    }

    var menu = args.Menu;

    if (item is INode) {
      var editLabelItem = new MenuItem { Header = "Edit Label" };
      editLabelItem.Click += (_, _) => {
        var node = (INode) item;
        if (node.Labels.Count > 0) {
          _ = mode.EditLabelInputMode.StartLabelEditing(node.Labels.ElementAt(0));
        } else {
          _ = mode.EditLabelInputMode.StartLabelAddition(node);
        }
      };
      menu.Items.Add(editLabelItem);

      var groupItem = new MenuItem { Header = "Group Selection" };
      groupItem.Click += (_, _) => mode.GroupSelection();
      menu.Items.Add(groupItem);

      var deleteNodesItem = new MenuItem { Header = "Delete Selected Nodes" };
      deleteNodesItem.Click += (_, _) => {
        foreach (var n in graphControl.Selection.Nodes.ToList()) {
          graphControl.Graph.Remove(n);
        }
      };
      menu.Items.Add(deleteNodesItem);

      var createEdgeItem = new MenuItem { Header = "Create Edge from Node" };
      createEdgeItem.Click += (_, _) => {
        mode.CreateEdgeInputMode.Enabled = true;
        var candidate = new PortCandidate((INode) item, FreeNodePortLocationModel.Center);
        _ = mode.CreateEdgeInputMode.StartEdgeCreation(candidate);

        void OnFinish(object? s, InputModeEventArgs e) {
          mode.CreateEdgeInputMode.Enabled = false;
          mode.CreateEdgeInputMode.GestureFinished -= OnFinish;
          mode.CreateEdgeInputMode.GestureCanceled -= OnFinish;
        }

        mode.CreateEdgeInputMode.GestureFinished += OnFinish;
        mode.CreateEdgeInputMode.GestureCanceled += OnFinish;
      };
      menu.Items.Add(createEdgeItem);
    } else if (item is IEdge) {
      var editLabelItem = new MenuItem { Header = "Edit Label" };
      editLabelItem.Click += (_, _) => {
        var edge = (IEdge) item;
        if (edge.Labels.Count > 0) {
          _ = mode.EditLabelInputMode.StartLabelEditing(edge.Labels.ElementAt(0));
        } else {
          _ = mode.EditLabelInputMode.StartLabelAddition(edge);
        }
      };
      menu.Items.Add(editLabelItem);

      var deleteEdgesItem = new MenuItem { Header = "Delete Selected Edges" };
      deleteEdgesItem.Click += (_, _) => {
        foreach (var e in graphControl.Selection.Edges.ToList()) {
          graphControl.Graph.Remove(e);
        }
      };
      menu.Items.Add(deleteEdgesItem);
    } else if (item is ILabel) {
      var editLabelItem = new MenuItem { Header = "Edit Label" };
      editLabelItem.Click += (_, _) => _ = mode.StartLabelEditing((ILabel) item);
      menu.Items.Add(editLabelItem);

      var deleteLabelsItem = new MenuItem { Header = "Delete Selected Labels" };
      deleteLabelsItem.Click += (_, _) => {
        foreach (var l in graphControl.Selection.Labels.ToList()) {
          graphControl.Graph.Remove(l);
        }
      };
      menu.Items.Add(deleteLabelsItem);
    } else if (item is IBend) {
      var deleteBendsItem = new MenuItem { Header = "Delete Selected Bends" };
      deleteBendsItem.Click += (_, _) => {
        foreach (var b in graphControl.Selection.Bends.ToList()) {
          graphControl.Graph.Remove(b);
        }
      };
      menu.Items.Add(deleteBendsItem);
    } else if (item == null) {
      var fitContentItem = new MenuItem { Header = "Fit Content" };
      fitContentItem.Click += (_, _) => graphControl.FitGraphBounds();
      menu.Items.Add(fitContentItem);

      var undoItem = new MenuItem { Header = "Undo" };
      undoItem.Click += (_, _) => graphControl.Graph.GetUndoEngine()?.Undo();
      menu.Items.Add(undoItem);

      var redoItem = new MenuItem { Header = "Redo" };
      redoItem.Click += (_, _) => graphControl.Graph.GetUndoEngine()?.Redo();
      menu.Items.Add(redoItem);

      var createNodeItem = new MenuItem { Header = "Create Node" };
      createNodeItem.Click += (_, _) => graphControl.Graph.CreateNode(args.QueryLocation);
      menu.Items.Add(createNodeItem);
    }

    args.Handled = true;

    args.Handled = true;
  }

  private void ConfigureCustomHandles(IGraph graph) {
    // handles rendered on the canvas. This requires implementing IHandleRenderer for Avalonia.
    mode.HandleInputMode.HandlesRenderer = new TouchHandlesRenderer();

    // Use variant MOVE handle type for bend handles (for larger tap targets on touch)
    graph.GetDecorator().Bends.Handle.AddWrapperFactory((_, handle) =>
        handle != null ? new WrappingHandle(handle, HandleType.Move, null) : null);
  }

  private void ConfigurePortInteraction(IGraph graph) {
    // Implement IPortCandidateRenderer to display larger port candidates on touch screens.
    mode.CreateEdgeInputMode.PortCandidateRenderer = new TouchPortCandidateRenderer();

    graph.GetDecorator().Edges.PortHandleProvider.AddFactory(edge => {
      var provider = new PortRelocationHandleProvider(graph, edge);
      provider.PortCandidateRenderer = new TouchPortCandidateRenderer();
      return provider;
    });
    graph.GetDecorator().Nodes.PortCandidateProvider.AddFactory(node => new NodePortCandidateProvider(node));
    graph.GetDecorator().Edges.ReconnectionPortCandidateProvider
        .AddFactory(edge => new EdgeReconnectionPortCandidateProvider(edge));
  }

  private void ConfigureSelectionIndication(IGraph graph) {
    graph.GetDecorator().Nodes.FocusRenderer.Hide();
    graph.GetDecorator().Nodes.HighlightRenderer.Hide();
    graph.GetDecorator().Edges.HighlightRenderer.AddConstant(new EdgeStyleIndicatorRenderer {
        EdgeStyle = new PolylineEdgeStyle {
            Pen = new Pen(new SolidColorBrush(Color.Parse("#2C4B52")), 4).ToImmutable()
        }
    });

    // Also select all bends of a selected edge
    graphControl.Selection.ItemAdded += (_, args) => {
      if (args.Item is IEdge selectedEdge) {
        foreach (var bend in selectedEdge.Bends) {
          graphControl.Selection.Add(bend);
        }
      }
    };
  }

  private static void PopulateGraph(IGraph graph) {
    var node1 = graph.CreateNode(new PointD(30, 30));
    var node2 = graph.CreateNode(new PointD(30, 250));
    graph.CreateEdge(node1, node2);
    var e = graph.CreateEdge(node1, node2);
    graph.AddBend(e, new PointD(200, 30));
    graph.AddBend(e, new PointD(200, 250));
  }

  private void InitializeUI() {
    // Snap panning behavior dropdown
    Sidebar.AddSelect("Snap Touch Panning", [
        new SelectOption<SnapPanningBehaviors>(SnapPanningBehaviors.None, "None"),
        new SelectOption<SnapPanningBehaviors>(SnapPanningBehaviors.Horizontal, "Horizontal"),
        new SelectOption<SnapPanningBehaviors>(SnapPanningBehaviors.Vertical, "Vertical"),
        new SelectOption<SnapPanningBehaviors>(SnapPanningBehaviors.Both, "Both"),
    ], value => { mode.MoveViewportInputMode.SnapPanning = value; }, initialValue : SnapPanningBehaviors.None);

    // Pan start gesture dropdown (one finger vs two fingers)
    Sidebar.AddSelect("Start Touch Panning", [
        new SelectOption<bool>(false, "Two Fingers"),
        new SelectOption<bool>(true, "One Finger"),
    ], value => ConfigurePanStartGesture(value), initialValue : false);
    // Initialize with two-finger panning
    ConfigurePanStartGesture(useSinglePointer : false);

  }

  private void ConfigurePanStartGesture(bool useSinglePointer) {
    mode.MoveViewportInputMode.AllowSinglePointerMovement = useSinglePointer;
    // With one-finger panning, use long press for editing; otherwise use immediate touch down
    var recognizer = useSinglePointer ? EventRecognizers.TouchPrimaryLongPress : EventRecognizers.TouchPrimaryDown;
    mode.MoveSelectedItemsInputMode.BeginRecognizerTouch = recognizer;
    mode.CreateEdgeInputMode.BeginRecognizerTouch = recognizer;
    mode.CreateBendInputMode.BeginRecognizerTouch = recognizer;
    mode.HandleInputMode.BeginRecognizerTouch = recognizer;
    mode.MarqueeSelectionInputMode.BeginRecognizerTouch = recognizer;
    mode.MoveUnselectedItemsInputMode.BeginRecognizerTouch = recognizer;
  }

  protected override void OnCancelled() {
    base.OnCancelled();
    mode = null!;
  }
}
