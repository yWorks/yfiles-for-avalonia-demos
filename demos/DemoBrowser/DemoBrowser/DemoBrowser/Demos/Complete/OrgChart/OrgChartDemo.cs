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
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.DataBinding;
using yWorks.Graph.Styles;
using yWorks.Layout;
using yWorks.Layout.Tree;
using yWorks.yFilesAvalonia.DemoBrowser.Commands;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.Layout;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.Model;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.Style;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.View;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.ViewModel
{
  [Demo("Organization Chart", "Demos/Complete")]
  public class OrgChartDemo : DemoAppDemoBase
  {
    static OrgChartDemo() {
      // Hack to keep the view when building for browser
      new OrgChartDemoView();
    }

    private const string ResourceName =
        "yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.Model.orgchart-data.json";

    /// <summary>
    ///   The filtered graph instance that hides nodes from the view to create smaller graphs for easier navigation.
    /// </summary>
    private FilteredGraphWrapper filteredGraphWrapper = null!;

    /// <summary>
    ///   Used by the predicate function to determine which nodes should not be shown.
    /// </summary>
    private readonly HashSet<INode> hiddenNodesSet = new();

    protected override async Task OnRunAsync() {
      InitializeInputMode();
      InitializeDefaultStyle(graphControl.Graph);
      graphControl.HorizontalScrollBarPolicy = graphControl.VerticalScrollBarPolicy = ScrollBarVisibility.Visible;
      await BuildGraph(graphControl.Graph);

      // we wrap the graph instance by a filtered graph wrapper
      filteredGraphWrapper = new FilteredGraphWrapper(graphControl.Graph, ShouldShowNode);
      graphControl.Graph = filteredGraphWrapper;

      InitializeCommands();
      InitializeToolBar();

      DoLayout(graphControl);
      await graphControl.FitGraphBounds();
      LimitViewport();
    }

    private void InitializeInputMode() {
      var gvim = new GraphViewerInputMode {
          ClickableItems = GraphItemTypes.Node,
          SelectableItems = GraphItemTypes.None,
          MarqueeSelectableItems = GraphItemTypes.None,
          ToolTipItems = GraphItemTypes.None,
          ContextMenuItems = GraphItemTypes.None,
          FocusableItems = GraphItemTypes.Node
      };
      gvim.ItemDoubleClicked += OnItemDoubleClicked;
      graphControl.InputMode = gvim;
    }

    private static void InitializeDefaultStyle(IGraph graph) {
      var nodeSize = new SizeD(285, 100);
      graph.NodeDefaults.Style = new OrgChartNodeStyle();
      graph.NodeDefaults.Size = nodeSize;
      graph.EdgeDefaults.Style = new PolylineEdgeStyle {
          Pen = new Pen(new SolidColorBrush(Color.FromRgb(170, 170, 170)).ToImmutable(), 2), TargetArrow = Arrow.None
      };
    }

    private static async Task BuildGraph(IGraph graph) {
      var orgChartDataJson = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName);
      if (orgChartDataJson != null) {
        var jsonData = (await JsonDocument.ParseAsync(orgChartDataJson)).RootElement;
        var data = ParseEmployee(jsonData[0]);

        AddParentReferences(data);

        var treeBuilder = new TreeBuilder(graph);
        // configure the root nodes
        var rootSource = treeBuilder.CreateRootNodesSource([data]);
        // configure the recursive structure of the children
        rootSource.AddChildNodesSource((dataItem) => dataItem.Subordinates, rootSource);
        treeBuilder.BuildGraph();
      }
    }

    private static Employee ParseEmployee(JsonElement element) {
      var employee = new Employee();
      employee.Name = element.TryGetProperty("name", out var name) ? name.GetString() : null;
      employee.Position = element.TryGetProperty("position", out var position) ? position.GetString() : null;
      employee.Status = element.TryGetProperty("status", out var status) ? status.GetString() : null;
      employee.Email = element.TryGetProperty("email", out var email) ? email.GetString() : null;
      employee.Phone = element.TryGetProperty("phone", out var phone) ? phone.GetString() : null;
      employee.Fax = element.TryGetProperty("fax", out var fax) ? fax.GetString() : null;
      employee.BusinessUnit =
          element.TryGetProperty("businessUnit", out var businessUnit) ? businessUnit.GetString() : null;
      employee.Icon = element.TryGetProperty("icon", out var icon) ? icon.GetString() : null;
      employee.Assistant = element.TryGetProperty("assistant", out var assistant) ? assistant.GetBoolean() : null;

      employee.Subordinates = element.TryGetProperty("subordinates", out var subordinates)
          ? subordinates.EnumerateArray().Select(ParseEmployee).ToList()
          : null;

      return employee;
    }

    /// <summary>
    ///   Adds a "parent" reference to all subordinates contained in the source data.
    ///   The parent reference is needed to create the colleague and parent links
    ///   in the properties-view.
    /// </summary>
    /// <param name="nodesSourceItem">The source data in JSON format</param>
    private static void AddParentReferences(Employee nodesSourceItem) {
      var subs = nodesSourceItem.Subordinates;
      if (subs != null) {
        foreach (var sub in subs) {
          sub.Parent = nodesSourceItem;
          AddParentReferences(sub);
        }
      }
    }

    /// <summary>
    ///   Adds additional functionality to the toolbar.
    /// </summary>
    public void InitializeToolBar() {
      // add a button to the toolbar that un-hides all previously hidden employees
      var showAllButtonHandle = Toolbar.AddButton("Show all", () => ShowAllCommand?.Execute(null));

      // enable the button depending on whether anything can be un-hidden
      ShowAllCommand?.CanExecuteChanged += delegate {
        showAllButtonHandle.IsEnabled = ShowAllCommand.CanExecute(null);
      };
      showAllButtonHandle.IsEnabled = ShowAllCommand?.CanExecute(null) ?? false;
    }

    private void DoLayout(GraphControl graphControl) {
      graphControl.Graph.ApplyLayout(CreateConfiguredLayout(), CreateConfiguredLayoutData(graphControl.Graph, null));
    }

    private ILayoutAlgorithm CreateConfiguredLayout() {
      var treeLayout = new TreeLayout();
      treeLayout.DefaultPortAssigner = new OrgChartPortAssigner();
      treeLayout.LayoutStages.Append(new PlaceNodesAtBarycenterStage());
      return treeLayout;
    }

    private LayoutData<INode, IEdge, ILabel, ILabel> CreateConfiguredLayoutData(IGraph graph, INode? centerNode) {
      var hasIncrementalParent = false;
      var data = new TreeLayoutData<INode, IEdge, ILabel, ILabel> {
          AssistantNodes = {
              Predicate = node => IsAssistantNode(node) && graph.InDegree(node) > 0 && !hasIncrementalParent
          },
          SubtreePlacers = {
              MapperFunction = localRoot => {
                // place leaf nodes using LeftRightSubtreePlacer
                if (graph.OutEdgesAt(localRoot).All(e => graph.OutDegree(e.GetTargetNode()) == 0)) {
                  return new AssistantSubtreePlacer {
                      ChildSubtreePlacer = new LeftRightSubtreePlacer { PlaceLastOnBottom = false }
                  };
                }
                // place all other nodes using CompactSubtreePlacer
                return new CompactSubtreePlacer {
                    PreferredAspectRatio = 3, HorizontalDistance = 60, VerticalDistance = 50
                };
              }
          },
          NodeTypes = { MapperFunction = node => GetEmployee(node)?.Status ?? null },
          ChildOrder = { OutEdgeComparisons = { Constant = CompareOutEdges } }
      };

      if (centerNode == null) {
        return data;
      }

      var layoutAnchoringStageData = new LayoutAnchoringStageData<INode, IEdge, ILabel, ILabel>();
      layoutAnchoringStageData.NodeAnchoringPolicies.Mapper[centerNode] = LayoutAnchoringPolicy.Center;
      return data.CombineWith(layoutAnchoringStageData);
    }

    private static readonly string[] BusinessUnitOrder =
        new[] { "Engineering", "Production", "Accounting", "Sales", "Marketing" };

    private static int CompareOutEdges(IEdge edge1, IEdge edge2) {
      var employee1 = GetEmployee(edge1.GetTargetNode());
      var employee2 = GetEmployee(edge2.GetTargetNode());
      if (employee1 is { BusinessUnit: { } bu1 } && employee2 is { BusinessUnit: { } bu2 }) {
        var index1 = Array.IndexOf(BusinessUnitOrder, bu1);
        var index2 = Array.IndexOf(BusinessUnitOrder, bu2);
        if (index1 is not -1 && index2 is not -1) {
          return index1 - index2;
        }
      }
      return 0;
    }

    private static bool IsAssistantNode(INode node) => GetEmployee(node)?.Assistant ?? false;

    private static Employee? GetEmployee(INode node) => node.Tag as Employee;

    /// <summary>
    ///   Called when an item has been double-clicked.
    /// </summary>
    /// <param name="o">The source of the event.</param>
    /// <param name="itemClickedEventArgs">The event argument instance containing the event data.</param>
    public void OnItemDoubleClicked(object? o, ItemClickedEventArgs<IModelItem> itemClickedEventArgs) {
      if (itemClickedEventArgs.Item is INode node && graphControl.Graph.Contains(node)) {
        GraphCommands.ZoomToCurrentItem.Execute(node);
      }
    }

    /// <summary>
    ///   The predicate used for the FilterGraphWrapper
    /// </summary>
    private bool ShouldShowNode(INode node) {
      return !hiddenNodesSet.Contains(node);
    }

    private void LimitViewport() {
      graphControl.UpdateContentBounds();
      graphControl.ViewportLimiter.Policy = ViewportLimitingPolicy.TowardsLimit;
    }

    #region Commands

    /// <summary>
    ///   The command that can be used by the buttons to show the parent node.
    /// </summary>
    /// <remarks>
    ///   This command requires the corresponding <see cref="INode"/> as the parameter.
    /// </remarks>
    public DemoCommand? ShowParentCommand  { get; private set; }

    /// <summary>
    ///   The command that can be used by the buttons to hide the parent node.
    /// </summary>
    /// <remarks>
    ///   This command requires the corresponding <see cref="INode"/> as the parameter.
    /// </remarks>
    public DemoCommand? HideParentCommand { get; private set; }

    /// <summary>
    ///   The command that can be used by the buttons to show the child nodes.
    /// </summary>
    /// <remarks>
    ///   This command requires the corresponding <see cref="INode"/> as the parameter.
    /// </remarks>
    public DemoCommand? ShowChildrenCommand  { get; private set; }

    /// <summary>
    ///   The command that can be used by the buttons to hide the child nodes.
    /// </summary>
    /// <remarks>
    ///   This command requires the corresponding <see cref="INode"/> as the parameter.
    /// </remarks>
    public DemoCommand? HideChildrenCommand { get; private set; }

    /// <summary>
    ///   The command that can be used by the buttons to expand all collapsed nodes.
    /// </summary>
    public DemoCommand? ShowAllCommand { get; private set; }

    private void InitializeCommands() {
      ShowParentCommand = new DemoCommand(ShowParentExecuted, CanExecuteShowParent);
      HideParentCommand = new DemoCommand(HideParentExecuted, CanExecuteHideParent);
      ShowChildrenCommand = new DemoCommand(ShowChildrenExecuted, CanExecuteShowChildren);
      HideChildrenCommand = new DemoCommand(HideChildrenExecuted, CanExecuteHideChildren);
      ShowAllCommand = new DemoCommand(ShowAllExecuted, CanExecuteShowAll);
    }

    #region Command Binding Helper methods

    private void InvalidateCanExecute() {
      ShowParentCommand?.RaiseCanExecuteChanged();
      HideParentCommand?.RaiseCanExecuteChanged();
      ShowChildrenCommand?.RaiseCanExecuteChanged();
      HideChildrenCommand?.RaiseCanExecuteChanged();
      ShowAllCommand?.RaiseCanExecuteChanged();
    }

    /// <summary>
    ///   Helper method that determines whether the <see cref="ShowParentCommand"/> can be executed.
    /// </summary>
    public bool CanExecuteShowChildren(object? parameter) {
      if (parameter is INode node && !doingLayout && filteredGraphWrapper != null) {
        return filteredGraphWrapper.OutDegree(node) != filteredGraphWrapper.WrappedGraph!.OutDegree(node);
      } else {
        return false;
      }
    }

    /// <summary>
    ///   Handler for the <see cref="ShowChildrenCommand"/>
    /// </summary>
    public async void ShowChildrenExecuted(object? parameter) {
      if (parameter is INode node && !doingLayout) {
        var count = hiddenNodesSet.Count;
        foreach (var childEdge in filteredGraphWrapper.WrappedGraph!.OutEdgesAt(node)) {
          var child = childEdge.GetTargetNode();
          if (hiddenNodesSet.Remove(child)) {
            filteredGraphWrapper.WrappedGraph!.SetNodeCenter(child, node.Layout.GetCenter());
            filteredGraphWrapper.WrappedGraph!.ClearBends(childEdge);
          }
        }
        await RefreshLayout(count, node);
      }
    }

    /// <summary>
    ///   Helper method that determines whether the <see cref="ShowParentCommand"/> can be executed.
    /// </summary>
    public bool CanExecuteShowParent(object? parameter) {
      if (parameter is INode node && !doingLayout && filteredGraphWrapper != null) {
        return filteredGraphWrapper.InDegree(node) == 0 && filteredGraphWrapper.WrappedGraph!.InDegree(node) > 0;
      } else {
        return false;
      }
    }

    /// <summary>
    ///   Handler for the <see cref="ShowParentCommand"/>
    /// </summary>
    public async void ShowParentExecuted(object? parameter) {
      if (parameter is INode node && !doingLayout) {
        var count = hiddenNodesSet.Count;
        foreach (var parentEdge in filteredGraphWrapper.WrappedGraph!.InEdgesAt(node)) {
          var parent = parentEdge.GetSourceNode();
          if (hiddenNodesSet.Remove(parent)) {
            filteredGraphWrapper.WrappedGraph!.SetNodeCenter(parent, node.Layout.GetCenter());
            filteredGraphWrapper.WrappedGraph!.ClearBends(parentEdge);
          }
        }
        await RefreshLayout(count, node);
      }
    }

    /// <summary>
    ///   Helper method that determines whether the <see cref="HideParentCommand"/> can be executed.
    /// </summary>
    public bool CanExecuteHideParent(object? parameter) {
      if (parameter is INode node && !doingLayout && filteredGraphWrapper != null) {
        return filteredGraphWrapper.InDegree(node) > 0;
      } else {
        return false;
      }
    }

    /// <summary>
    ///   Handler for the <see cref="HideParentCommand"/>
    /// </summary>
    public async void HideParentExecuted(object? parameter) {
      if (parameter is INode node && !doingLayout) {
        var count = hiddenNodesSet.Count;

        foreach (var testNode in filteredGraphWrapper.WrappedGraph!.Nodes) {
          if (testNode != node && filteredGraphWrapper.Contains(testNode) &&
              filteredGraphWrapper.InDegree(testNode) == 0) {
            // this is a root node - remove it and all children unless
            HideAllExcept(testNode, node);
          }
        }
        await RefreshLayout(count, node);
      }
    }

    /// <summary>
    ///   Helper method that determines whether the <see cref="HideChildrenCommand"/> can be executed.
    /// </summary>
    public bool CanExecuteHideChildren(object? parameter) {
      if (parameter is INode node && !doingLayout && filteredGraphWrapper != null) {
        return filteredGraphWrapper.OutDegree(node) > 0;
      } else {
        return false;
      }
    }

    /// <summary>
    ///   Handler for the <see cref="HideChildrenCommand"/>
    /// </summary>
    public async void HideChildrenExecuted(object? parameter) {
      if (parameter is INode node && !doingLayout) {
        var count = hiddenNodesSet.Count;
        foreach (var child in filteredGraphWrapper.Successors(node)) {
          HideAllExcept(child, node);
        }
        await RefreshLayout(count, node);
      }
    }

    /// <summary>
    ///   Helper method that determines whether the <see cref="ShowParentCommand"/> can be executed.
    /// </summary>
    public bool CanExecuteShowAll(object? parameter) {
      return filteredGraphWrapper != null && hiddenNodesSet.Count != 0 && !doingLayout;
    }

    /// <summary>
    ///   Handler for the <see cref="ShowAllCommand"/>
    /// </summary>
    public async void ShowAllExecuted(object? parameter) {
      if (!doingLayout) {
        hiddenNodesSet.Clear();
        await RefreshLayout(-1, parameter as INode ?? graphControl.CurrentItem as INode);
      }
    }

    #endregion

    /// <summary>
    ///   Help method that hides all nodes and its descendants except for a given node.
    /// </summary>
    private void HideAllExcept(INode nodeToHide, INode exceptNode) {
      hiddenNodesSet.Add(nodeToHide);
      foreach (var child in filteredGraphWrapper.WrappedGraph!.Successors(nodeToHide)) {
        if (exceptNode != child) {
          HideAllExcept(child, exceptNode);
        }
      }
    }

    // indicates whether a layout is calculated at the moment
    private bool doingLayout;

    /// <summary>
    ///   Helper method that refreshes the layout after children or parent nodes have been added or removed.
    /// </summary>
    private async Task RefreshLayout(int count, INode? centerNode) {
      if (doingLayout) {
        return;
      }
      if (count != hiddenNodesSet.Count) {
        doingLayout = true;
        // tell our filter to refresh the graph
        filteredGraphWrapper.NodePredicateChanged();

        // the commands CanExecute state might have changed
        InvalidateCanExecute();

        // now layout the graph in animated fashion
        var tree = graphControl.Graph;

        // configure the layout data
        var layoutData = CreateConfiguredLayoutData(tree, centerNode);

        // create the layout algorithm (with a stage that fixes the center node in the coordinate system
        var layout = new LayoutAnchoringStage(new TreeLayout());

        // configure a LayoutExecutor
        var executor = new LayoutExecutor(graphControl, layout) {
            AnimateViewport = centerNode == null,
            EasedAnimation = true,
            UpdateContentBounds = true,
            LayoutData = layoutData,
            AnimationDuration = TimeSpan.FromMilliseconds(500)
        };
        await executor.Start();
        doingLayout = false;

        // the commands CanExecute state might have changed
        InvalidateCanExecute();

        LimitViewport();
      }
    }

    #endregion

    protected override void OnCancelled() {
      base.OnCancelled();
      hiddenNodesSet.Clear();
      filteredGraphWrapper = null!;
    }
  }
}
