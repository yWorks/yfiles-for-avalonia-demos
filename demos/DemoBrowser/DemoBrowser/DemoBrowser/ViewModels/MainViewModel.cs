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
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.Input;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.ComplexHighlightDecorator;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.Filtering;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.FilteringWithFolding;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.Folding;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.GraphCopy;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.GraphDecorator;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.GraphSearch;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.GridSnapping;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.OrthogonalEdges;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.Overview;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.SimpleHighlightDecorator;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.Snapping;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.Tooltips;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.GraphEditor;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.View;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.ViewModel;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.Sankey;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.BorderAlignedLabelModel;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CircleSnapping;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ComponentDragAndDrop;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ContextMenu;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomDragAndDrop;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomHandleProvider;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomPortModel;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.DragAndDrop;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.EdgeReconnection;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.GraphDragAndDrop;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.InteractiveGraphRestructuring;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.LabelEditing;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.LassoSelection;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.MarqueeNodeCreation;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.NodeSelectionResizing;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.OffsetWrapperLabelModel;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.PortCandidateProvider;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.PositionHandler;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReparentHandler;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReshapeHandleConfiguration;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReshapeHandleProvider;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.RestrictedEditing;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.SingleSelection;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.SizeConstraintProvider;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.TouchCustomization;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.CompactDiskGroups;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.CompactTabularLayout;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.EdgeRouterBuses;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.EdgeRouterBusesCustom;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.EdgeRouterFeature;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.EdgeRouterIncremental;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalCompactGroups;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalConstraints;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalEdgeGrouping;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalEdgeLabeling;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalFeature;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalGivenLayering;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalIncremental;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalLayerConstraints;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalNodeAlignment;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalNodePortCandidates;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalSequenceConstraints;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.Organic;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrganicConstraints;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrganicEdgeLabeling;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrganicIncremental;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrganicSubstructures;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrthogonalFeature;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.RadialGroup;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.RecursiveGroupLayout;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.TreeFeature;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.TreeNodePlacers;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.ArrowNodeStyle;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.ControlStyles;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.GroupNodeStyle;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.LabelStyle;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.ShapeNodeStyle;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.View.Events;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.View.LargeTree;
using yWorks.yFilesAvalonia.DemoBrowser.Models;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.ViewModels
{
  public class MainViewModel : ViewModelBase
  {
    public IList<DemoInfo> DemoList { get; } = new List<DemoInfo>();

    public IList<DemoCategory> Categories { get; } = new List<DemoCategory>();

    public DemoOverviewViewModel OverviewViewModel { get; }

    private DemoInfo? _selectedDemo;

    public DemoInfo? SelectedDemo {
      get => _selectedDemo;
      set {
        ((App) Application.Current!).StopCurrentDemo();
        SetProperty(ref _selectedDemo, value);
      }
    }

    private bool isOverviewVisible = true;

    public bool IsOverviewVisible {
      get => isOverviewVisible;
      set => SetProperty(ref isOverviewVisible, value);
    }

    public ICommand ShowOverviewCommand { get; }

    public ICommand OpenDemoCommand { get; }

    // Floating Toolbar Commands
    public ICommand ZoomInCommand { get; }

    public ICommand ResetZoomCommand { get; }

    public ICommand ZoomOutCommand { get; }

    public ICommand FitContentCommand { get; }

    public ICommand UndoGraphCommand { get; }

    public ICommand RedoGraphCommand { get; }

    public MainViewModel() : this(new Panel(), new Panel()) { }

    public MainViewModel(Panel toolbarPanel, Panel sidebarPanel) {
      var app = (App) Application.Current!;
      app.SetPanels(toolbarPanel, sidebarPanel);

      foreach (var demoInfo in LoadDemos()) {
        DemoList.Add(demoInfo);
      }

      SelectedDemo = DemoList.FirstOrDefault();
      BuildCategories(DemoList);

      OpenDemoCommand = new RelayCommand<DemoInfo>(OpenDemo);
      ShowOverviewCommand = new RelayCommand(() => OpenDemo());
      OverviewViewModel = new DemoOverviewViewModel(Categories, OpenDemoCommand);

      ZoomInCommand = new RelayCommand(app.ZoomIn);
      ResetZoomCommand = new RelayCommand(app.ResetZoom);
      ZoomOutCommand = new RelayCommand(app.ZoomOut);
      FitContentCommand = new RelayCommand(app.FitContent);
      UndoGraphCommand = new RelayCommand(app.Undo);
      RedoGraphCommand = new RelayCommand(app.Redo);
    }

    public void OpenDemo(DemoInfo? demo = null) {
      SelectedDemo = demo;
      IsOverviewVisible = demo == null;
    }

    private void BuildCategories(IEnumerable<DemoInfo> demos) {
      var groups = demos.GroupBy(demo => demo.FolderPath).OrderBy(group => {
        var index = System.Array.IndexOf(FolderOrder, group.Key);
        return index >= 0 ? index : int.MaxValue;
      }).ThenBy(group => group.Key);

      foreach (var group in groups) {
        var category = new DemoCategory(group.Key);
        foreach (var demo in group) {
          category.Demos.Add(demo);
        }
        Categories.Add(category);
      }
    }

    private static readonly string[] FolderOrder = [
        "Showcase demos",
        "Layout demos",
        "Style demos",
        "Analysis demos",
        "Application Feature demos",
        "Input demos",
        "View demos",
        "Data Binding demos",
        "Layout Feature demos"
    ];

    private static IEnumerable<DemoInfo> LoadDemos() {
      // Hardcoded here to allow for trimming (browser, mobile)
      var demos = new List<DemoInfo>() {
          new("Graph Editor", new DemoAppDemoViewModel(new GraphEditorDemo()), new GraphEditorDescription(),
              "Showcase demos", "Shows the graph editing features of the graph component.",
              "avares://DemoBrowser/Assets/DemoScreenshots/graph-editor.webp"),
          new("Organization Chart", new OrgChartViewModel(new OrgChartDemo()), new OrgChartDescription(), "Showcase demos",
              "An interactive viewer for organization charts with adaptive styles and automatic layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/organization-chart.webp"),
          new("Sankey Layout", new DemoAppDemoViewModel(new SankeyDemo()), new SankeyDescription(),
              "Showcase demos",
              "A diagram used for visualizing flow information in which the thickness of the edges is proportional to the flow quantity.",
              "avares://DemoBrowser/Assets/DemoScreenshots/sankey-diagram.webp"),
          new("Folding", new DemoAppDemoViewModel(new FoldingDemo()), new FoldingDescription(),
              "Application Feature demos", "Shows how to enable collapsing and expanding of group nodes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/folding.webp"),
          new("Simple Highlight Decorator", new DemoAppDemoViewModel(new SimpleHighlightDecoratorDemo()),
              new SimpleHighlightDecoratorDescription(), "Application Feature demos",
              "Shows how to highlight nodes and edges when the mouse hovers over them.",
              "avares://DemoBrowser/Assets/DemoScreenshots/simple-highlight.webp"),
          new("Graph Search", new DemoAppDemoViewModel(new GraphSearchDemo()), new GraphSearchDescription(),
              "Application Feature demos", "Shows how to search for specific nodes in a graph.",
              "avares://DemoBrowser/Assets/DemoScreenshots/graph-search.webp"),
          new("Arrow Node Style", new DemoAppDemoViewModel(new ArrowNodeStyleDemo()),
              new ArrowNodeStyleDescription(), "Style demos", "Shows the features of the ArrowNodeStyle class.",
              "avares://DemoBrowser/Assets/DemoScreenshots/arrow-node-style.webp"),
          new("Shape Node Style", new DemoAppDemoViewModel(new ShapeNodeStyleDemo()),
              new ShapeNodeStyleDescription(), "Style demos", "Shows the features of the ShapeNodeStyle class.",
              "avares://DemoBrowser/Assets/DemoScreenshots/shape-node-style.webp"),
          new("Group Node Style", new DemoAppDemoViewModel(new GroupNodeStyleDemo()),
              new GroupNodeStyleDescription(), "Style demos",
              "Shows the group and folder node visualization options offered by the GroupNodeStyle class.",
              "avares://DemoBrowser/Assets/DemoScreenshots/group-node-style.webp"),
          new("Label Style", new DemoAppDemoViewModel(new LabelStyleDemo()), new LabelStyleDescription(),
              "Style demos", "Shows the features of the LabelStyle class.",
              "avares://DemoBrowser/Assets/DemoScreenshots/label-style.webp"),
          new("Control Styles", new DemoAppDemoViewModel(new ControlStylesDemo()),
              new ControlStylesDescription(), "Style demos",
              "Shows how to use Control-based styles to create visualizations.",
              "avares://DemoBrowser/Assets/DemoScreenshots/control-styles.webp"),
          new("Port Candidate Provider", new DemoAppDemoViewModel(new PortCandidateProviderDemo()),
              new PortCandidateProviderDescription(), "Input demos", "Shows how edge creation can be customized.",
              "avares://DemoBrowser/Assets/DemoScreenshots/port-candidate-provider.webp"),
          new("Border-Aligned Label Model", new DemoAppDemoViewModel(new BorderAlignedLabelModelDemo()),
              new BorderAlignedLabelModelDescription(), "Input demos",
              "Shows how to implement a custom label model that positions labels around node borders.",
              "avares://DemoBrowser/Assets/DemoScreenshots/border-aligned-label-model.webp"),
          new("Circular Snapping", new DemoAppDemoViewModel(new CircleSnappingDemo()),
              new CircleSnappingDescription(), "Input demos",
              "Shows how to enable circular and angle snapping (guidelines) for interactive changes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/circle-snapping.webp"),
          new("Context Menu", new DemoAppDemoViewModel(new ContextMenuDemo()), new ContextMenuDescription(),
              "Input demos", "Shows how to add a context menu to the nodes of a graph and to the canvas background.",
              "avares://DemoBrowser/Assets/DemoScreenshots/context-menu.webp"),
          new("Custom Handle Provider", new DemoAppDemoViewModel(new CustomHandleProviderDemo()),
              new CustomHandleProviderDescription(), "Input demos",
              "Shows how to implement custom handles that allow to interactively change the shape of an ArrowNodeStyle.",
              "avares://DemoBrowser/Assets/DemoScreenshots/custom-handle-provider.webp"),
          new("Custom Port Model", new DemoAppDemoViewModel(new CustomPortModelDemo()),
              new CustomPortModelDescription(), "Input demos",
              "Shows how to implement and use a custom port location model.",
              "avares://DemoBrowser/Assets/DemoScreenshots/custom-port-location-model.webp"),
          new("Edge Reconnection", new DemoAppDemoViewModel(new EdgeReconnectionDemo()),
              new EdgeReconnectionDescription(), "Input demos",
              "Shows how the reconnection of edge ports can be customized and restricted.",
              "avares://DemoBrowser/Assets/DemoScreenshots/edge-reconnection.webp"),
          new("Interactive Graph Restructuring",
              new DemoAppDemoViewModel(new InteractiveGraphRestructuringDemo()),
              new InteractiveGraphRestructuringDescription(), "Input demos",
              "Shows how to interactively relocate subtrees from one parent to another.",
              "avares://DemoBrowser/Assets/DemoScreenshots/interactive-graph-restructuring.webp"),
          new("Label Editing", new DemoAppDemoViewModel(new LabelEditingDemo()), new LabelEditingDescription(),
              "Input demos", "Shows customizations of the interactive label editing.",
              "avares://DemoBrowser/Assets/DemoScreenshots/label-editing.webp"),
          new("Lasso Selection", new DemoAppDemoViewModel(new LassoSelectionDemo()),
              new LassoSelectionDescription(), "Input demos",
              "Shows how to configure a lasso tool for freeform selection.",
              "avares://DemoBrowser/Assets/DemoScreenshots/lasso-selection.webp"),
          new("Marquee Node Creation", new DemoAppDemoViewModel(new MarqueeNodeCreationDemo()),
              new MarqueeNodeCreationDescription(), "Input demos",
              "Shows how to customize the MarqueeSelectionInputMode class to create new nodes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/marquee-node-creation.webp"),
          new("Node Selection Resizing", new DemoAppDemoViewModel(new NodeSelectionResizingDemo()),
              new NodeSelectionResizingDescription(), "Input demos",
              "Shows how to reshape a selection of nodes as one unit.",
              "avares://DemoBrowser/Assets/DemoScreenshots/node-selection-resizing.webp"),
          new("Offset Wrapper Label Model", new DemoAppDemoViewModel(new OffsetWrapperLabelModelDemo()),
              new OffsetWrapperLabelModelDescription(), "Input demos",
              "Shows how to implement a custom label model that adds an adjustable offset to labels.",
              "avares://DemoBrowser/Assets/DemoScreenshots/offset-wrapper-label-model.webp"),
          new("Position Handler", new DemoAppDemoViewModel(new PositionHandlerDemo()),
              new PositionHandlerDescription(), "Input demos",
              "Shows how to customize and restrict the movement behavior of nodes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/position-handler.webp"),
          new("Reparent Handler", new DemoAppDemoViewModel(new ReparentHandlerDemo()),
              new ReparentHandlerDescription(), "Input demos", "Shows how reparenting of nodes can be customized.",
              "avares://DemoBrowser/Assets/DemoScreenshots/reparent-handler.webp"),
          new("Reshape Handle Configuration", new DemoAppDemoViewModel(new ReshapeHandleConfigurationDemo()),
              new ReshapeHandleConfigurationDescription(), "Input demos",
              "Shows how resizing of nodes can be customized.",
              "avares://DemoBrowser/Assets/DemoScreenshots/reshape-handle-provider-configuration.webp"),
          new("Reshape Handle Provider", new DemoAppDemoViewModel(new ReshapeHandleProviderDemo()),
              new ReshapeHandleProviderDescription(), "Input demos", "Shows how to add resize handles to ports.",
              "avares://DemoBrowser/Assets/DemoScreenshots/reshape-handle-provider.webp"),
          new("Restricted Editing", new DemoAppDemoViewModel(new RestrictedEditingDemo()),
              new RestrictedEditingDescription(), "Input demos",
              "Shows how to restrict interactive editing with GraphEditorInputMode.",
              "avares://DemoBrowser/Assets/DemoScreenshots/restricted-editing.webp"),
          new("Single Selection", new DemoAppDemoViewModel(new SingleSelectionDemo()),
              new SingleSelectionDescription(), "Input demos",
              "Shows how to configure GraphEditorInputMode for single selection mode.",
              "avares://DemoBrowser/Assets/DemoScreenshots/single-selection.webp"),
          new("Size Constraint Provider", new DemoAppDemoViewModel(new SizeConstraintProviderDemo()),
              new SizeConstraintProviderDescription(), "Input demos", "Shows how resizing of nodes can be restricted.",
              "avares://DemoBrowser/Assets/DemoScreenshots/size-constraint-provider.webp"),
          new("Component Drag and Drop", new DemoAppDemoViewModel(new ComponentDragAndDropDemo()),
              new ComponentDragAndDropDescription(), "Input demos",
              "A demo that shows how to clear space for a dropped component in an existing layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/component-drag-and-drop.webp"),
          new("Custom Drag and Drop", new DemoAppDemoViewModel(new CustomDragAndDropDemo()),
              new CustomDragAndDropDescription(), "Input demos",
              "Shows how to change the color of nodes and edges using drag and drop operations.",
              "avares://DemoBrowser/Assets/DemoScreenshots/custom-drag-and-drop.webp"),
          new("Drag and Drop", new DemoAppDemoViewModel(new DragAndDropDemo()), new DragAndDropDescription(),
              "Input demos", "A demo that shows how to clear space for a dropped component in an existing layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/drag-and-drop.webp"),
          new("Graph Drag and Drop", new DemoAppDemoViewModel(new GraphDragAndDropDemo()),
              new GraphDragAndDropDescription(), "Input demos",
              "Shows drag and drop of graphs consisting of multiple items.",
              "avares://DemoBrowser/Assets/DemoScreenshots/graph-drag-and-drop.webp"),
          new("Touch Interaction", new DemoAppDemoViewModel(new TouchCustomizationDemo()),
              new TouchCustomizationDescription(), "Input demos",
              "Shows how a graph editor application can be optimized for touch devices.",
              "avares://DemoBrowser/Assets/DemoScreenshots/touch-interaction.webp"),
          new("Complex Highlight Decorator", new DemoAppDemoViewModel(new ComplexHighlightDecoratorDemo()),
              new ComplexHighlightDecoratorDescription(), "Application Feature demos",
              "Shows how to highlight nodes with different effects based on data stored in their tags.",
              "avares://DemoBrowser/Assets/DemoScreenshots/complex-highlight.webp"),
          new("Filtering", new DemoAppDemoViewModel(new FilteringDemo()), new FilteringDescription(),
              "Application Feature demos", "Shows how to configure graph filtering.",
              "avares://DemoBrowser/Assets/DemoScreenshots/filtering.webp"),
          new("Filtering With Folding", new DemoAppDemoViewModel(new FilteringWithFoldingDemo()),
              new FilteringWithFoldingDescription(), "Application Feature demos",
              "Shows how to configure filtering and folding in the same application.",
              "avares://DemoBrowser/Assets/DemoScreenshots/filtering-with-folding.webp"),
          new("Graph Copy", new DemoAppDemoViewModel(new GraphCopyDemo()), new GraphCopyDescription(),
              "Application Feature demos", "Shows how to copy a graph or parts of a graph.",
              "avares://DemoBrowser/Assets/DemoScreenshots/graph-copy.webp"),
          new("Graph Decorator", new DemoAppDemoViewModel(new GraphDecoratorDemo()),
              new GraphDecoratorDescription(), "Application Feature demos",
              "Shows how to decorate graph items to change their behavior or visualization.",
              "avares://DemoBrowser/Assets/DemoScreenshots/graph-decorator.webp"),
          new("Grid Snapping", new DemoAppDemoViewModel(new GridSnappingDemo()), new GridSnappingDescription(),
              "Application Feature demos", "Shows how to enable grid snapping during interactive changes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/grid-snapping.webp"),
          new("Orthogonal Edges", new DemoAppDemoViewModel(new OrthogonalEdgesDemo()),
              new OrthogonalEdgesDescription(), "Application Feature demos",
              "Shows how to enable interactive orthogonal edge editing.",
              "avares://DemoBrowser/Assets/DemoScreenshots/orthogonal-edge-editing.webp"),
          new("Overview Component", new DemoAppDemoViewModel(new OverviewDemo()), new OverviewDescription(),
              "Application Feature demos", "Shows how to add an overview component to the application.",
              "avares://DemoBrowser/Assets/DemoScreenshots/overview.webp"),
          new("Snapping", new DemoAppDemoViewModel(new SnappingDemo()), new SnappingDescription(),
              "Application Feature demos", "Shows how to enable snapping (guide lines) for interactive changes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/snapping.webp"),
          new("Tooltips", new DemoAppDemoViewModel(new TooltipsDemo()), new TooltipsDescription(),
              "Application Feature demos", "Shows how to enable tooltips for graph items.",
              "avares://DemoBrowser/Assets/DemoScreenshots/tooltips.webp"),
          new("Compact Disk Groups", new DemoAppDemoViewModel(new CompactDiskGroupsDemo()),
              new CompactDiskGroupsDescription(), "Layout Feature demos",
              "Shows how to configure the compact disk layout to arrange children of group nodes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-compact-disk-groups.webp"),
          new("Compact Tabular Layout", new DemoAppDemoViewModel(new CompactTabularLayoutDemo()),
              new CompactTabularLayoutDescription(), "Layout Feature demos",
              "Shows how to configure the tabular layout to create compact drawings.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-compact-tabular-layout.webp"),
          new("Edge Router Buses", new DemoAppDemoViewModel(new EdgeRouterBusesDemo()),
              new EdgeRouterBusesDescription(), "Layout Feature demos",
              "Shows how to configure the edge routing algorithm to produce orthogonal bus-style paths.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-edge-router-buses.webp"),
          new("Edge Router Buses Custom", new DemoAppDemoViewModel(new EdgeRouterBusesCustomDemo()),
              new EdgeRouterBusesCustomDescription(), "Layout Feature demos",
              "Shows how to configure the edge routing algorithm to produce orthogonal bus-style paths with custom backbone points.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-edge-router-buses-custom.webp"),
          new("Edge Router Feature", new DemoAppDemoViewModel(new EdgeRouterFeatureDemo()),
              new EdgeRouterFeatureDescription(), "Layout Feature demos",
              "Shows common configuration options for the edge routing algorithm.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-edgerouter.webp"),
          new("Edge Router Incremental", new DemoAppDemoViewModel(new EdgeRouterIncrementalDemo()),
              new EdgeRouterIncrementalDescription(), "Layout Feature demos",
              "Shows how to run the edge router on a predefined set of edges.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-edge-router-incremental.webp"),
          new("Hierarchical Compact Groups", new DemoAppDemoViewModel(new HierarchicalCompactGroupsDemo()),
              new HierarchicalCompactGroupsDescription(), "Layout Feature demos",
              "Shows how to configure the hierarchical layout such that it yields maximally compact group nodes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-hierarchical-compact-groups.webp"),
          new("Hierarchical Constraints", new DemoAppDemoViewModel(new HierarchicalConstraintsDemo()),
              new HierarchicalConstraintsDescription(), "Layout Feature demos",
              "Shows how to use constraints to control layering and sequencing in hierarchical layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-constraints.webp"),
          new("Hierarchical Edge Grouping", new DemoAppDemoViewModel(new HierarchicalEdgeGroupingDemo()),
              new HierarchicalEdgeGroupingDescription(), "Layout Feature demos",
              "Shows how to configure edge grouping for hierarchical layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-hierarchical-edge-grouping.webp"),
          new("Hierarchical Edge Labeling", new DemoAppDemoViewModel(new HierarchicalEdgeLabelingDemo()),
              new HierarchicalEdgeLabelingDescription(), "Layout Feature demos",
              "Shows how to configure automatic label placement of hierarchical layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-hierarchical-edge-labeling.webp"),
          new("Hierarchical Feature", new DemoAppDemoViewModel(new HierarchicalFeatureDemo()),
              new HierarchicalFeatureDescription(), "Layout Feature demos",
              "Shows common configuration options for hierarchical layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-hierarchical.webp"),
          new("Hierarchical Given Layering", new DemoAppDemoViewModel(new HierarchicalGivenLayeringDemo()),
              new HierarchicalGivenLayeringDescription(), "Layout Feature demos",
              "Shows how to configure hierarchical layout with a given layering.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-hierarchical-with-given-layering.webp"),
          new("Hierarchical Incremental", new DemoAppDemoViewModel(new HierarchicalIncrementalDemo()),
              new HierarchicalIncrementalDescription(), "Layout Feature demos",
              "Shows how to run the hierarchical layout on a predefined set of nodes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-hierarchical-incremental.webp"),
          new("Hierarchical Layer Constraints", new DemoAppDemoViewModel(new HierarchicalLayerConstraintsDemo()),
              new HierarchicalLayerConstraintsDescription(), "Layout Feature demos",
              "Shows how to use constraints to control layering in the hierarchical layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-layer-constraints.webp"),
          new("Hierarchical Node Alignment", new DemoAppDemoViewModel(new HierarchicalNodeAlignmentDemo()),
              new HierarchicalNodeAlignmentDescription(), "Layout Feature demos",
              "Shows how to align a set of nodes with hierarchical layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-hierarchical-node-alignment.webp"),
          new("Hierarchical Node Port Candidates",
              new DemoAppDemoViewModel(new HierarchicalNodePortCandidatesDemo()),
              new HierarchicalNodePortCandidatesDescription(), "Layout Feature demos",
              "Shows how to use node port candidates with hierarchical layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-hierarchical-node-port-candidates.webp"),
          new("Hierarchical Sequence Constraints",
              new DemoAppDemoViewModel(new HierarchicalSequenceConstraintsDemo()),
              new HierarchicalSequenceConstraintsDescription(), "Layout Feature demos",
              "Shows how to use constraints to control sequencing in the hierarchical layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-sequence-constraints.webp"),
          new("Organic", new DemoAppDemoViewModel(new OrganicDemo()), new OrganicDescription(),
              "Layout Feature demos", "Shows common configuration options for organic layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-organic.webp"),
          new("Organic Constraints", new DemoAppDemoViewModel(new OrganicConstraintsDemo()),
              new OrganicConstraintsDescription(), "Layout Feature demos",
              "Shows how to configure constraints for the organic layout algorithm.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-organic-constraints.webp"),
          new("Organic Edge Labeling", new DemoAppDemoViewModel(new OrganicEdgeLabelingDemo()),
              new OrganicEdgeLabelingDescription(), "Layout Feature demos",
              "Shows how to configure automatic label placement of organic layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-organic-edge-labeling.webp"),
          new("Organic Incremental", new DemoAppDemoViewModel(new OrganicIncrementalDemo()),
              new OrganicIncrementalDescription(), "Layout Feature demos",
              "Shows how to run the organic layout on a predefined set of nodes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-organic-incremental.webp"),
          new("Organic Substructures", new DemoAppDemoViewModel(new OrganicSubstructuresDemo()),
              new OrganicSubstructuresDescription(), "Layout Feature demos",
              "Shows how to configure the layout of substructures in the organic layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-organic-substructures.webp"),
          new("Orthogonal Feature", new DemoAppDemoViewModel(new OrthogonalFeatureDemo()),
              new OrthogonalFeatureDescription(), "Layout Feature demos",
              "Shows common configuration options for the orthogonal layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-orthogonal.webp"),
          new("Radial Group", new DemoAppDemoViewModel(new RadialGroupDemo()), new RadialGroupDescription(),
              "Layout Feature demos", "Shows how to configure the radial group layout to arrange grouped graphs.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-radial-group-layout.webp"),
          new("Recursive Group Layout", new DemoAppDemoViewModel(new RecursiveGroupLayoutDemo()),
              new RecursiveGroupLayoutDescription(), "Layout Feature demos",
              "Shows how to use different layouts for group nodes using the recursive group layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-recursive-group-layout.webp"),
          new("Tree Feature", new DemoAppDemoViewModel(new TreeFeatureDemo()), new TreeFeatureDescription(),
              "Layout Feature demos", "Shows common configuration options for the tree layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-tree.webp"),
          new("Tree Node Placers", new DemoAppDemoViewModel(new TreeNodePlacersDemo()),
              new TreeNodePlacersDescription(), "Layout Feature demos",
              "Shows how to use different subtree placers in tree layout.",
              "avares://DemoBrowser/Assets/DemoScreenshots/layout-tree-node-placers.webp"),
          new("Large Tree", new DemoAppDemoViewModel(new LargeTreeDemo()),
              new LargeTreeDescription(), "View demos",
              "Shows a tree graph, where a large number of nodes can be added interactively",
              "avares://DemoBrowser/Assets/DemoScreenshots/large-tree.webp"),
          new("Events", new DemoAppDemoViewModel(new GraphEventsDemo()),
              new GraphEventsDescription(), "View demos",
              "Shows the multitude of events provided by the classes IGraph, GraphControl, and the Input Modes.",
              "avares://DemoBrowser/Assets/DemoScreenshots/events-viewer.webp"),
      };
      return demos;
    }
  }
}
