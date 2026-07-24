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
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.DataBinding;
using yWorks.Graph.LabelModels;
using yWorks.Graph.PortLocationModels;
using yWorks.Graph.Styles;
using yWorks.Layout.Hierarchical;
using yWorks.Utils;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;
using PointerEventArgs = yWorks.Controls.PointerEventArgs;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.View.Events;

[Demo("Graph Events", "Demos/View")]
public sealed class GraphEventsDemo : DemoAppDemoBase
{
  private GraphEditorInputMode? editorMode;
  private FoldingManager? manager;
  private GraphViewerInputMode? viewerMode;

  protected override async Task OnRunAsync() {
    EnableFolding();
    InitializeGraph();
    InitializeInputModes();
    SetupToolTips();
    SetupContextMenu();
    InitializeUI();
    BuildGraph();
    await LayoutGraph();
    EnableUndo();
  }

  #region Initialization

  private void EnableFolding() {
    manager = new FoldingManager(graphControl.Graph);
    graphControl.Graph = manager.CreateFoldingView().Graph;
  }

  private void InitializeGraph() {
    DemoStyles.InitDemoStyles(graphControl.Graph, foldingEnabled : true, orthogonalEdgeEditing : true);
    graphControl.Graph.NodeDefaults.Size = new SizeD(60, 40);
    graphControl.Graph.EdgeDefaults.Labels.Style = new LabelStyle {
        BackgroundBrush = Brushes.White, Padding = new InsetsD(3, 5, 3, 5)
    };
  }

  private void InitializeInputModes() {
    editorMode = new GraphEditorInputMode {
        OrthogonalEdgeEditingContext = new OrthogonalEdgeEditingContext { Enabled = false, MovePorts = true },
        ItemHoverInputMode = { HoverItems = GraphItemTypes.All },
        NodeDropInputMode = { Enabled = true },
        LabelDropInputMode = { Enabled = true, UseLocationForParameter = true },
        ClickInputMode = { SwallowFocusClick = true }
    };

    viewerMode = new GraphViewerInputMode { ItemHoverInputMode = { HoverItems = GraphItemTypes.All } };

    graphControl.InputMode = editorMode;
  }

  private void SetupToolTips() {
    editorMode?.ToolTipItems = GraphItemTypes.All;
    editorMode?.QueryItemToolTip += QueryItemToolTipHandler;

    viewerMode?.ToolTipItems = GraphItemTypes.All;
    viewerMode?.QueryItemToolTip += QueryItemToolTipHandler;
  }

  private void QueryItemToolTipHandler(object? sender, QueryItemToolTipEventArgs<IModelItem> args) {
    args.ToolTip = "ToolTip for " + GraphItemTypesSupport.GetItemType(args.Item);
    args.Handled = true;
  }

  private void SetupContextMenu() {
    editorMode?.ContextMenuItems = GraphItemTypes.All;
    editorMode?.PopulateItemContextMenu += PopulateContextMenuHandler;

    viewerMode?.ContextMenuItems = GraphItemTypes.All;
    viewerMode?.PopulateItemContextMenu += PopulateContextMenuHandler;
  }

  private void PopulateContextMenuHandler(object? sender, PopulateItemContextMenuEventArgs<IModelItem> args) {
    var type = GraphItemTypesSupport.GetItemType(args.Item);
    args.Menu.Items.Add(new MenuItem { Header = "Menu Item for " + type });
    args.ShowMenu = true;
    args.Handled = true;
  }

  private void EnableUndo() {
    manager?.MasterGraph.SetUndoEngineEnabled(true);
  }

  private void BuildGraph() {
    var graphData = new {
        NodeList = new[] {
            new NodeData { ID = 0, Label = "N1" }, new NodeData { ID = 1, Label = "N2" },
            new NodeData { ID = 2, Label = "N3", ParentId = 5 }, new NodeData { ID = 3, Label = "N4", ParentId = 5 },
            new NodeData { ID = 4, Label = "N5" }, new NodeData { ID = 5, Label = "GN1", IsGroup = true }
        },
        EdgeList = new[] {
            new EdgeData { Id = 0, Source = 0, Target = 1, Label = "E1" },
            new EdgeData { Id = 1, Source = 0, Target = 2, Label = "E2" },
            new EdgeData { Id = 2, Source = 1, Target = 4, Label = "E3" },
            new EdgeData { Id = 3, Source = 2, Target = 3, Label = "E4" },
            new EdgeData { Id = 4, Source = 3, Target = 4, Label = "E5" }
        }
    };

    var graphBuilder = new GraphBuilder(graphControl.Graph);

    var nodes = graphBuilder.CreateNodesSource(graphData.NodeList.Where(item => !item.IsGroup), item => item.ID);
    nodes.ParentIdProvider = item => item.ParentId;
    nodes.NodeCreator.CreateLabelBinding(item => item.Label);

    var groups = graphBuilder.CreateGroupNodesSource(graphData.NodeList.Where(item => item.IsGroup), item => item.ID);
    groups.NodeCreator.CreateLabelBinding(item => item.Label);

    var edges = graphBuilder.CreateEdgesSource(graphData.EdgeList, item => item.Source, item => item.Target);
    edges.EdgeCreator.CreateLabelBinding(item => item.Label);

    graphBuilder.BuildGraph();
  }

  private async Task LayoutGraph() {
    graphControl.Graph.ApplyLayout(new HierarchicalLayout {
        DefaultEdgeDescriptor = new HierarchicalLayoutEdgeDescriptor {
            MinimumFirstSegmentLength = 50, MinimumLastSegmentLength = 50
        },
        MinimumLayerDistance = 70
    });

    await graphControl.FitGraphBounds();
  }

  #endregion

  #region UI

  private CheckBox? groupEvents;

  private void InitializeUI() {
    Toolbar.AddButton("Undo", () => GraphCommands.Undo.Execute(null));
    Toolbar.AddButton("Redo", () => GraphCommands.Redo.Execute(null));

    Toolbar.AddToggleButton("Toggle Editing", enabled => {
      if (enabled) {
        InstallEditorMode();
      } else {
        InstallViewerMode();
      }
    }, true);
    Toolbar.AddToggleButton("Orthogonal Edges", enabled => {
      if (enabled) {
        EnableOrthogonalEdges();
      } else {
        DisableOrthogonalEdges();
      }
    });
    Toolbar.AddToggleButton("Wait for Second Click", enabled => {
      if (enabled) {
        EnableWaitForSecondClick();
      } else {
        DisableWaitForSecondClick();
      }
    });

    if (Sidebar.Container is Panel sidebarPanel) {
      sidebarPanel.Children.Add(CreateDnDPanel());
      sidebarPanel.Children.Add(CreateEventOptionsPanel());
      sidebarPanel.Children.Add(CreateEventLogPanel());
    }
  }

  private Panel CreateDnDPanel() {
    var panel = new StackPanel {
        Orientation = Orientation.Vertical, HorizontalAlignment = HorizontalAlignment.Stretch
    };

    panel.Children.Add(new TextBlock {
        Text = "Drag And Drop Panel",
        FontWeight = FontWeight.Bold,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(8, 8, 8, 4)
    });

    var dndPanel = new StackPanel {
        Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Stretch
    };

    panel.Children.Add(dndPanel);

    var dndGraph = new DefaultGraph();
    DemoStyles.InitDemoStyles(dndGraph);

    var node = dndGraph.CreateNode(new RectD(0, 0, 60, 40));
    var nodeVisual = CreateGraphVisual(dndGraph);
    var paletteNode = CreatePaletteItem(nodeVisual, "Node", 50);
    dndPanel.Children.Add(paletteNode);

    paletteNode.AddHandler(InputElement.PointerPressedEvent,
        (_, _) => DropInputMode.DoDragDropAsync(NodeDropInputMode.NodeDataFormat, node, nodeVisual));

    dndGraph.Clear();

    var owner = dndGraph.CreateNode(new RectD(0, 10, 0, 0), VoidNodeStyle.Instance);
    var label = dndGraph.AddLabel(owner, "Label", FreeNodeLabelModel.Center);
    var labelVisual = CreateGraphVisual(dndGraph);
    var paletteLabel = CreatePaletteItem(labelVisual, "Label", 30);
    dndPanel.Children.Add(paletteLabel);

    paletteLabel.AddHandler(InputElement.PointerPressedEvent,
        (_, _) => DropInputMode.DoDragDropAsync(LabelDropInputMode.LabelDataFormat, label, labelVisual));

    return panel;
  }

  private Control CreatePaletteItem(Control visual, string tooltip, double height) {
    var border = new Border {
        Child = new Viewbox {
            Child = visual,
            ClipToBounds = false,
            Margin = new Thickness(4),
            Height = height,
            Stretch = Stretch.Uniform
        },
        Background = Brushes.Transparent,
        Cursor = new Cursor(StandardCursorType.Hand)
    };
    ToolTip.SetTip(border, new TextBlock { Text = tooltip });
    return border;
  }

  private static Control CreateGraphVisual(IGraph graph) {
    var graphControl = new GraphControl { Graph = graph };
    graphControl.UpdateContentBounds();
    var bounds = graphControl.ContentBounds;

    var cc = new ContextConfigurator(bounds);
    var renderContext = cc.CreateRenderContext(graphControl);
    var visualContent = graphControl.ExportContent(renderContext);

    return new VisualGroup {
        RenderTransformOrigin = RelativePoint.TopLeft,
        RenderTransform = new TranslateTransform(1 - bounds.X, 1 - bounds.Y),
        Children = { visualContent },
        Width = bounds.Width + 2,
        Height = bounds.Height + 2
    };
  }

  private Panel CreateEventOptionsPanel() {
    var panel = new StackPanel {
        Orientation = Orientation.Vertical, HorizontalAlignment = HorizontalAlignment.Stretch
    };

    panel.Children.Add(new TextBlock {
        Text = "Event Log Options",
        FontWeight = FontWeight.Bold,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(8, 8, 8, 4)
    });

    var logInputModeEvents = CreateCheckBox("Viewer/Editor Events",
        "Events dispatched by GraphViewerInputMode or GraphEditorInputMode.", RegisterInputModeEvents,
        DeregisterInputModeEvents);
    logInputModeEvents.IsChecked = true;

    var logNavigationModeEvents = CreateCheckBox("Navigation Events",
        "Events dispatched by NavigationInputMode when a group node was collapsed, expanded, entered or exited.",
        RegisterNavigationModeEvents, DeregisterNavigationModeEvents);
    logNavigationModeEvents.IsChecked = true;

    var logClickModeEvents = CreateCheckBox("Click Events", "Events dispatched by ClickInputMode.",
        RegisterClickModeEvents, DeregisterClickModeEvents);

    var logMoveModeEvents = CreateCheckBox("Move Events", "Events dispatched by MoveInputMode when an item was moved.",
        RegisterMoveModeEvents, DeregisterMoveModeEvents);

    var logMoveViewportModeEvents = CreateCheckBox("Move Viewport Events",
        "Events dispatched by MoveViewportInputMode when the graph was panned or zoomed.",
        RegisterMoveViewportModeEvents, DeregisterMoveViewportModeEvents);

    var logHandleModeEvents = CreateCheckBox("Handle Move Events",
        "Events dispatched by HandleInputMode when a node was resized or another handle was moved.",
        RegisterHandleModeEvents, DeregisterHandleModeEvents);

    var logItemHoverModeEvents = CreateCheckBox("Item Hover Events",
        "Events dispatched by ItemHoverInputMode when the mouse enters or leaves an item.", RegisterItemHoverModeEvents,
        DeregisterItemHoverModeEvents);

    var logTextEditorModeEvents = CreateCheckBox("Text Editor Events",
        "Events dispatched by TextEditorInputMode during Label Editing.", RegisterTextEditorModeEvents,
        DeregisterTextEditorModeEvents);

    var logContextMenuModeEvents = CreateCheckBox("Context Menu Events", "Events dispatched by ContextMenuInputMode.",
        RegisterContextMenuModeEvents, DeregisterContextMenuModeEvents);

    var logCreateBendModeEvents = CreateCheckBox("Create Bend Events",
        "Events dispatched by CreateBendInputMode during bend creation.", RegisterCreateBendModeEvents,
        DeregisterCreateBendModeEvents);

    var logCreateEdgeModeEvents = CreateCheckBox("Create Edge Events",
        "Events dispatched by CreateEdgeInputMode during edge creation.", RegisterCreateEdgeModeEvents,
        DeregisterCreateEdgeModeEvents);

    var logItemDropModeEvents = CreateCheckBox("Drag and Drop Events",
        "Events dispatched by ItemDropInputMode during a drag and drop gesture.", RegisterItemDropModeEvents,
        DeregisterItemDropModeEvents);

    var logEditLabelModeEvents = CreateCheckBox("Label Edit Events",
        "Events dispatched by EditLabelInputMode when adding/editing labels.", RegisterEditLabelModeEvents,
        DeregisterEditLabelModeEvents);

    panel.Children.Add(CreateExpander("Input Mode Events", true, new Thickness(5), true, logInputModeEvents,
        logNavigationModeEvents, logClickModeEvents, logMoveModeEvents, logMoveViewportModeEvents, logHandleModeEvents,
        logItemHoverModeEvents, logTextEditorModeEvents, logContextMenuModeEvents, logCreateBendModeEvents,
        logCreateEdgeModeEvents, logItemDropModeEvents, logEditLabelModeEvents));

    var logClipboardEvents = CreateCheckBox("Clipboard Events",
        "Events dispatched by the Clipboard and its copiers when a Cut, Copy, Paste, or Duplicate operation occured.",
        RegisterClipboardAndClipboardCopierEvents, DeregisterClipboardAndClipboardCopierEvents);

    var logMouseEvents = CreateCheckBox("Pointer Events",
        "Dispatched when a pointer device is moved or device buttons are pressed.", RegisterGraphControlPointerEvents,
        DeregisterGraphControlPointerEvents);

    var logKeyEvents = CreateCheckBox("Key Events", "Dispatched when a key is pressed or released.",
        RegisterGraphControlKeyEvents, DeregisterGraphControlKeyEvents);

    var logSelectionEvents = CreateCheckBox("Selection Events",
        "Dispatched by GraphControl.Selection when graph items are selected or deselected.", RegisterSelectionEvents,
        DeregisterSelectionEvents);

    var logViewportEvents = CreateCheckBox("Viewport Events", "Report changes of the view port and zoom level.",
        RegisterGraphControlViewportEvents, DeregisterGraphControlViewportEvents);

    var logRenderEvents = CreateCheckBox("Render Events", "Dispatched when the GraphControl is rendered.",
        RegisterGraphControlRenderEvents, DeregisterGraphControlRenderEvents);

    var logGraphControl = CreateCheckBox("Other Events",
        "Logs changes of the Current Item, the complete graph or the input mode.", RegisterGraphControlEvents,
        DeregisterGraphControlEvents);

    panel.Children.Add(CreateExpander("GraphControl Events", true, new Thickness(5, 0, 5, 5), false, logClipboardEvents,
        logMouseEvents, logKeyEvents, logSelectionEvents, logViewportEvents, logRenderEvents, logGraphControl));

    var logNodeEvents = CreateCheckBox("Node Events", "Dispatched when a node is created, removed, or changed.",
        RegisterNodeEvents, DeregisterNodeEvents);

    var logEdgeEvents = CreateCheckBox("Edge Events", "Dispatched when an edge is created, removed, or changed.",
        RegisterEdgeEvents, DeregisterEdgeEvents);

    var logLabelEvents = CreateCheckBox("Label Events", "Dispatched when a label is created, removed, or changed.",
        RegisterLabelEvents, DeregisterLabelEvents);

    var logPortEvents = CreateCheckBox("Port Events", "Dispatched when a port is created, removed, or changed.",
        RegisterPortEvents, DeregisterPortEvents);

    var logBendEvents = CreateCheckBox("Bend Events", "Dispatched when a bend is created, removed, or changed.",
        RegisterBendEvents, DeregisterBendEvents);

    var logHierarchyEvents = CreateCheckBox("Hierarchy Events",
        "Dispatched when the group state or the parent of a node is changed.", RegisterHierarchyEvents,
        DeregisterHierarchyEvents);

    var logFoldingEvents = CreateCheckBox("Folding Events",
        "Dispatched when a group is expanded, collapsed or a property is changed.", RegisterFoldingEvents,
        DeregisterFoldingEvents);

    var logGraphRenderEvents = CreateCheckBox("Graph Render Events",
        "Reports events that occur when the graph is rendered within a control.", RegisterGraphRenderEvents,
        DeregisterGraphRenderEvents);

    var logUndoEvents = CreateCheckBox("Undo Events",
        "Events dispatched by UndoEngine when an operation was undone or redone.", RegisterUndoEvents,
        DeregisterUndoEvents);

    panel.Children.Add(CreateExpander("Graph Events", true, new Thickness(5, 0, 5, 5), false, logNodeEvents,
        logEdgeEvents, logLabelEvents, logPortEvents, logBendEvents, logHierarchyEvents, logFoldingEvents,
        logGraphRenderEvents, logUndoEvents));

    return panel;
  }

  private Panel CreateEventLogPanel() {
    var panel = new StackPanel {
        Orientation = Orientation.Vertical,
        Margin = new Thickness(5, 4, 5, 4),
        VerticalAlignment = VerticalAlignment.Center,
        HorizontalAlignment = HorizontalAlignment.Stretch,
        Spacing = 8
    };

    panel.Children.Add(new TextBlock {
        Text = "Event Log",
        FontWeight = FontWeight.Bold,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(8, 8, 8, 4)
    });

    var logOptionsPanel = new StackPanel {
        Orientation = Orientation.Horizontal,
        Margin = new Thickness(5, 4, 5, 4),
        VerticalAlignment = VerticalAlignment.Center,
        Spacing = 8
    };

    panel.Children.Add(logOptionsPanel);

    groupEvents = new CheckBox {
        Content = "Group identical events",
        IsChecked = true,
        VerticalAlignment = VerticalAlignment.Center,
        Margin = new Thickness(0, 0, 10, 0)
    };

    var clearButton = new Button {
        Content = "Clear",
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        Padding = new Thickness(10, 1)
    };

    clearButton.Click += (_, _) => ClearLog();

    logOptionsPanel.Children.Add(groupEvents);
    logOptionsPanel.Children.Add(clearButton);

    var eventLogListBox = new ListBox {
        ItemsSource = messages,
        ItemTemplate = new FuncDataTemplate<ILogEntry>((entry, _) => {
          return entry switch {
              Message message => CreateMessageControl(message),
              MessageGroup group => CreateGroupControl(group),
              _ => null
          };
        }),
        Margin = new Thickness(5)
    };

    var eventLogScrollViewer = new ScrollViewer {
        Content = eventLogListBox,
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
    };

    panel.Children.Add(eventLogScrollViewer);

    return panel;
  }

  private static CheckBox CreateCheckBox(string text, string tooltip, Action register, Action deregister) {
    var checkBox = new CheckBox { Content = text, Margin = new Thickness(0, 1) };

    ToolTip.SetTip(checkBox, tooltip);

    checkBox.IsCheckedChanged += (_, _) => {
      if (checkBox.IsChecked == true) {
        register();
      } else {
        deregister();
      }
    };

    return checkBox;
  }

  private static Control CreateExpander(
      string header,
      bool isExpanded,
      Thickness margin,
      bool expanded,
      params Control[] children) {
    var contentPanel = new StackPanel {
        Orientation = Orientation.Vertical, Margin = new Thickness(5), HorizontalAlignment = HorizontalAlignment.Stretch
    };

    foreach (var child in children) {
      child.HorizontalAlignment = HorizontalAlignment.Stretch;
      contentPanel.Children.Add(child);
    }

    var expander = new Expander {
        Header = header,
        IsExpanded = expanded,
        Content = contentPanel,
        HorizontalAlignment = HorizontalAlignment.Stretch
    };

    return new Border {
        Margin = margin,
        BorderBrush = Brushes.LightGray,
        BorderThickness = new Thickness(1),
        Child = expander,
        HorizontalAlignment = HorizontalAlignment.Stretch
    };
  }

  private static Control CreateMessageControl(Message message) {
    var panel = new StackPanel { Orientation = Orientation.Vertical, Spacing = 6, Margin = new Thickness(2) };

    panel.Children.Add(new TextBlock {
        Text = message.TimeStamp.ToString("HH:mm:ss.fff"), Foreground = Brushes.Gray, MinWidth = 90
    });

    panel.Children.Add(new TextBlock { Text = message.Text, TextWrapping = TextWrapping.Wrap });

    return panel;
  }

  private static Control CreateGroupControl(MessageGroup group) {
    var outerPanel = new StackPanel { Orientation = Orientation.Vertical, Margin = new Thickness(2) };

    outerPanel.Children.Add(new TextBlock {
        [!TextBlock.TextProperty] = CompiledBinding.Create<MessageGroup, int>(g => g.RepeatCount, group, stringFormat: "Repeated {0} times"),
        FontWeight = FontWeight.Bold,
        Foreground = Brushes.Gray
    });

    foreach (var message in group.RepeatedMessages) {
      outerPanel.Children.Add(CreateMessageControl(message));
    }

    return outerPanel;
  }

  #endregion

  #region Event Registration

  private void RegisterGraphControlKeyEvents() {
    graphControl.CompoundKeyDown += ControlOnCompoundKeyDown;
    graphControl.CompoundKeyUp += ControlOnCompoundKeyUp;
    graphControl.CompoundKeyTextInput += ControlOnCompoundKeyTextInput;
  }

  private void DeregisterGraphControlKeyEvents() {
    graphControl.CompoundKeyDown -= ControlOnCompoundKeyDown;
    graphControl.CompoundKeyUp -= ControlOnCompoundKeyUp;
    graphControl.CompoundKeyTextInput -= ControlOnCompoundKeyTextInput;
  }

  private void RegisterClipboardAndClipboardCopierEvents() {
    RegisterClipboardEvents();
    RegisterClipboardCopierEvents();
  }

  private void DeregisterClipboardAndClipboardCopierEvents() {
    DeregisterClipboardEvents();
    DeregisterClipboardCopierEvents();
  }

  private void RegisterClipboardCopierEvents() {
    graphControl.Clipboard.ToClipboardCopier.GraphCopied += ClipboardOnGraphCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.NodeCopied += ClipboardOnNodeCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.EdgeCopied += ClipboardOnEdgeCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.PortCopied += ClipboardOnPortCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.LabelCopied += ClipboardOnLabelCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.ObjectCopied += ClipboardOnObjectCopiedToClipboard;

    graphControl.Clipboard.FromClipboardCopier.GraphCopied += ClipboardOnGraphCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.NodeCopied += ClipboardOnNodeCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.EdgeCopied += ClipboardOnEdgeCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.PortCopied += ClipboardOnPortCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.LabelCopied += ClipboardOnLabelCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.ObjectCopied += ClipboardOnObjectCopiedFromClipboard;

    graphControl.Clipboard.DuplicateCopier.GraphCopied += ClipboardOnGraphDuplicated;
    graphControl.Clipboard.DuplicateCopier.NodeCopied += ClipboardOnNodeDuplicated;
    graphControl.Clipboard.DuplicateCopier.EdgeCopied += ClipboardOnEdgeDuplicated;
    graphControl.Clipboard.DuplicateCopier.PortCopied += ClipboardOnPortDuplicated;
    graphControl.Clipboard.DuplicateCopier.LabelCopied += ClipboardOnLabelDuplicated;
    graphControl.Clipboard.DuplicateCopier.ObjectCopied += ClipboardOnObjectDuplicated;
  }

  private void DeregisterClipboardCopierEvents() {
    graphControl.Clipboard.ToClipboardCopier.GraphCopied -= ClipboardOnGraphCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.NodeCopied -= ClipboardOnNodeCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.EdgeCopied -= ClipboardOnEdgeCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.PortCopied -= ClipboardOnPortCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.LabelCopied -= ClipboardOnLabelCopiedToClipboard;
    graphControl.Clipboard.ToClipboardCopier.ObjectCopied -= ClipboardOnObjectCopiedToClipboard;

    graphControl.Clipboard.FromClipboardCopier.GraphCopied -= ClipboardOnGraphCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.NodeCopied -= ClipboardOnNodeCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.EdgeCopied -= ClipboardOnEdgeCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.PortCopied -= ClipboardOnPortCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.LabelCopied -= ClipboardOnLabelCopiedFromClipboard;
    graphControl.Clipboard.FromClipboardCopier.ObjectCopied -= ClipboardOnObjectCopiedFromClipboard;

    graphControl.Clipboard.DuplicateCopier.GraphCopied -= ClipboardOnGraphDuplicated;
    graphControl.Clipboard.DuplicateCopier.NodeCopied -= ClipboardOnNodeDuplicated;
    graphControl.Clipboard.DuplicateCopier.EdgeCopied -= ClipboardOnEdgeDuplicated;
    graphControl.Clipboard.DuplicateCopier.PortCopied -= ClipboardOnPortDuplicated;
    graphControl.Clipboard.DuplicateCopier.LabelCopied -= ClipboardOnLabelDuplicated;
    graphControl.Clipboard.DuplicateCopier.ObjectCopied -= ClipboardOnObjectDuplicated;
  }

  private void RegisterClipboardEvents() {
    graphControl.Clipboard.ItemsCutting += ClipboardOnItemsCutting;
    graphControl.Clipboard.ItemsCut += ClipboardOnItemsCut;
    graphControl.Clipboard.ItemsCopying += ClipboardOnItemsCopying;
    graphControl.Clipboard.ItemsCopied += ClipboardOnItemsCopied;
    graphControl.Clipboard.ItemsPasting += ClipboardOnItemsPasting;
    graphControl.Clipboard.ItemsPasted += ClipboardOnItemsPasted;
    graphControl.Clipboard.ItemsDuplicating += ClipboardOnItemsDuplicating;
    graphControl.Clipboard.ItemsDuplicated += ClipboardOnItemsDuplicated;
  }

  private void DeregisterClipboardEvents() {
    graphControl.Clipboard.ItemsCutting -= ClipboardOnItemsCutting;
    graphControl.Clipboard.ItemsCut -= ClipboardOnItemsCut;
    graphControl.Clipboard.ItemsCopying -= ClipboardOnItemsCopying;
    graphControl.Clipboard.ItemsCopied -= ClipboardOnItemsCopied;
    graphControl.Clipboard.ItemsPasting -= ClipboardOnItemsPasting;
    graphControl.Clipboard.ItemsPasted -= ClipboardOnItemsPasted;
    graphControl.Clipboard.ItemsDuplicating -= ClipboardOnItemsDuplicating;
    graphControl.Clipboard.ItemsDuplicated -= ClipboardOnItemsDuplicated;
  }

  private void RegisterUndoEvents() {
    var undoEngine = graphControl.Graph.GetUndoEngine()!;
    undoEngine.PropertyChanged += UndoEngineOnPropertyChanged;
    undoEngine.UnitUndone += UndoEngineOnUnitUndone;
    undoEngine.UnitRedone += UndoEngineOnUnitRedone;
  }

  private void DeregisterUndoEvents() {
    var undoEngine = graphControl.Graph.GetUndoEngine()!;
    undoEngine.PropertyChanged -= UndoEngineOnPropertyChanged;
    undoEngine.UnitUndone -= UndoEngineOnUnitUndone;
    undoEngine.UnitRedone -= UndoEngineOnUnitRedone;
  }

  private void RegisterGraphControlPointerEvents() {
    graphControl.PointerClick += ControlOnPointerClick;
    graphControl.PointerEnter += ControlOnPointerEntered;
    graphControl.PointerLeave += ControlOnPointerLeave;
    graphControl.LostPointerCapture += ControlOnLostPointerCapture;
    graphControl.PointerDown += ControlOnPointerDown;
    graphControl.PointerUp += ControlOnPointerUp;
    graphControl.Wheel += ControlOnWheel;
    graphControl.PointerDrag += ControlOnPointerDrag;
    graphControl.PointerMove += ControlOnPointerMoved;
    graphControl.PointerLongPress += ControlOnPointerLongPress;
    graphControl.PointerLongRest += ControlOnPointerLongRest;
  }

  private void DeregisterGraphControlPointerEvents() {
    graphControl.PointerClick -= ControlOnPointerClick;
    graphControl.PointerEnter -= ControlOnPointerEntered;
    graphControl.PointerLeave -= ControlOnPointerLeave;
    graphControl.LostPointerCapture -= ControlOnLostPointerCapture;
    graphControl.PointerDown -= ControlOnPointerDown;
    graphControl.PointerUp -= ControlOnPointerUp;
    graphControl.Wheel -= ControlOnWheel;
    graphControl.PointerDrag -= ControlOnPointerDrag;
    graphControl.PointerMove -= ControlOnPointerMoved;
    graphControl.PointerLongPress -= ControlOnPointerLongPress;
    graphControl.PointerLongRest -= ControlOnPointerLongRest;
  }

  private void RegisterGraphControlRenderEvents() {
    graphControl.PrepareRenderContext += ControlOnPrepareRenderContext;
    graphControl.UpdatedVisual += ControlOnUpdatedVisual;
    graphControl.UpdatingVisual += ControlOnUpdatingVisual;
  }

  private void DeregisterGraphControlRenderEvents() {
    graphControl.PrepareRenderContext -= ControlOnPrepareRenderContext;
    graphControl.UpdatedVisual -= ControlOnUpdatedVisual;
    graphControl.UpdatingVisual -= ControlOnUpdatingVisual;
  }

  private void RegisterGraphControlViewportEvents() {
    graphControl.ViewportChanged += ControlOnViewportChanged;
    graphControl.ZoomChanged += ControlOnZoomChanged;
  }

  private void DeregisterGraphControlViewportEvents() {
    graphControl.ViewportChanged -= ControlOnViewportChanged;
    graphControl.ZoomChanged -= ControlOnZoomChanged;
  }

  private void RegisterNodeEvents() {
    graphControl.Graph.NodeLayoutChanged += OnNodeLayoutChanged;
    graphControl.Graph.NodeStyleChanged += OnNodeStyleChanged;
    graphControl.Graph.NodeTagChanged += OnNodeTagChanged;
    graphControl.Graph.NodeCreated += OnNodeCreated;
    graphControl.Graph.NodeRemoved += OnNodeRemoved;
  }

  private void DeregisterNodeEvents() {
    graphControl.Graph.NodeLayoutChanged -= OnNodeLayoutChanged;
    graphControl.Graph.NodeStyleChanged -= OnNodeStyleChanged;
    graphControl.Graph.NodeTagChanged -= OnNodeTagChanged;
    graphControl.Graph.NodeCreated -= OnNodeCreated;
    graphControl.Graph.NodeRemoved -= OnNodeRemoved;
  }

  private void RegisterEdgeEvents() {
    graphControl.Graph.EdgeStyleChanged += OnEdgeStyleChanged;
    graphControl.Graph.EdgePortsChanged += OnEdgePortsChanged;
    graphControl.Graph.EdgeTagChanged += OnEdgeTagChanged;
    graphControl.Graph.EdgeCreated += OnEdgeCreated;
    graphControl.Graph.EdgeRemoved += OnEdgeRemoved;
  }

  private void DeregisterEdgeEvents() {
    graphControl.Graph.EdgeStyleChanged -= OnEdgeStyleChanged;
    graphControl.Graph.EdgePortsChanged -= OnEdgePortsChanged;
    graphControl.Graph.EdgeTagChanged -= OnEdgeTagChanged;
    graphControl.Graph.EdgeCreated -= OnEdgeCreated;
    graphControl.Graph.EdgeRemoved -= OnEdgeRemoved;
  }

  private void RegisterBendEvents() {
    graphControl.Graph.BendAdded += OnBendAdded;
    graphControl.Graph.BendLocationChanged += OnBendLocationChanged;
    graphControl.Graph.BendTagChanged += OnBendTagChanged;
    graphControl.Graph.BendRemoved += OnBendRemoved;
  }

  private void DeregisterBendEvents() {
    graphControl.Graph.BendAdded -= OnBendAdded;
    graphControl.Graph.BendLocationChanged -= OnBendLocationChanged;
    graphControl.Graph.BendTagChanged -= OnBendTagChanged;
    graphControl.Graph.BendRemoved -= OnBendRemoved;
  }

  private void RegisterPortEvents() {
    graphControl.Graph.PortAdded += OnPortAdded;
    graphControl.Graph.PortLocationParameterChanged += OnPortLocationParameterChanged;
    graphControl.Graph.PortStyleChanged += OnPortStyleChanged;
    graphControl.Graph.PortTagChanged += OnPortTagChanged;
    graphControl.Graph.PortRemoved += OnPortRemoved;
  }

  private void DeregisterPortEvents() {
    graphControl.Graph.PortAdded -= OnPortAdded;
    graphControl.Graph.PortLocationParameterChanged -= OnPortLocationParameterChanged;
    graphControl.Graph.PortStyleChanged -= OnPortStyleChanged;
    graphControl.Graph.PortTagChanged -= OnPortTagChanged;
    graphControl.Graph.PortRemoved -= OnPortRemoved;
  }

  private void RegisterLabelEvents() {
    graphControl.Graph.LabelAdded += OnLabelAdded;
    graphControl.Graph.LabelRemoved += OnLabelRemoved;
    graphControl.Graph.LabelLayoutParameterChanged += OnLabelLayoutParameterChanged;
    graphControl.Graph.LabelStyleChanged += OnLabelStyleChanged;
    graphControl.Graph.LabelPreferredSizeChanged += OnLabelPreferredSizeChanged;
    graphControl.Graph.LabelTagChanged += OnLabelTagChanged;
    graphControl.Graph.LabelTextChanged += OnLabelTextChanged;
  }

  private void DeregisterLabelEvents() {
    graphControl.Graph.LabelAdded -= OnLabelAdded;
    graphControl.Graph.LabelRemoved -= OnLabelRemoved;
    graphControl.Graph.LabelLayoutParameterChanged -= OnLabelLayoutParameterChanged;
    graphControl.Graph.LabelStyleChanged -= OnLabelStyleChanged;
    graphControl.Graph.LabelPreferredSizeChanged -= OnLabelPreferredSizeChanged;
    graphControl.Graph.LabelTagChanged -= OnLabelTagChanged;
    graphControl.Graph.LabelTextChanged -= OnLabelTextChanged;
  }

  private void RegisterHierarchyEvents() {
    graphControl.Graph.IsGroupNodeChanged += OnIsGroupNodeChanged;
    graphControl.Graph.ParentChanged += OnParentChanged;
  }

  private void DeregisterHierarchyEvents() {
    graphControl.Graph.IsGroupNodeChanged -= OnIsGroupNodeChanged;
    graphControl.Graph.ParentChanged -= OnParentChanged;
  }

  private void RegisterFoldingEvents() {
    var foldingView = graphControl.Graph.Lookup<IFoldingView>()!;
    foldingView.GroupCollapsed += FoldingOnGroupCollapsed;
    foldingView.GroupExpanded += FoldingOnGroupExpanded;
    foldingView.PropertyChanged += FoldingOnPropertyChanged;
  }

  private void DeregisterFoldingEvents() {
    var foldingView = graphControl.Graph.Lookup<IFoldingView>()!;
    foldingView.GroupCollapsed -= FoldingOnGroupCollapsed;
    foldingView.GroupExpanded -= FoldingOnGroupExpanded;
    foldingView.PropertyChanged -= FoldingOnPropertyChanged;
  }

  private void RegisterGraphRenderEvents() {
    graphControl.Graph.DisplaysInvalidated += OnDisplaysInvalidated;
  }

  private void DeregisterGraphRenderEvents() {
    graphControl.Graph.DisplaysInvalidated -= OnDisplaysInvalidated;
  }

  private void RegisterGraphControlEvents() {
    graphControl.CurrentItemChanged += ControlOnCurrentItemChanged;
  }

  private void DeregisterGraphControlEvents() {
    graphControl.CurrentItemChanged -= ControlOnCurrentItemChanged;
  }

  private void RegisterInputModeEvents() {
    editorMode?.CanvasClicked += GeimOnCanvasClicked;
    editorMode?.DeletedItem += GeimOnDeletedItem;
    editorMode?.DeletedSelection += GeimOnDeletedSelection;
    editorMode?.DeletingSelection += GeimOnDeletingSelection;
    editorMode?.ItemClicked += GeimOnItemClicked;
    editorMode?.ItemDoubleClicked += GeimOnItemDoubleClicked;
    editorMode?.ItemLeftClicked += GeimOnItemLeftClicked;
    editorMode?.ItemLeftDoubleClicked += GeimOnItemLeftDoubleClicked;
    editorMode?.ItemRightClicked += GeimOnItemRightClicked;
    editorMode?.ItemRightDoubleClicked += GeimOnItemRightDoubleClicked;
    editorMode?.ItemsCopied += GeimOnItemsCopied;
    editorMode?.ItemsCut += GeimOnItemsCut;
    editorMode?.ItemsDuplicated += GeimOnItemsDuplicated;
    editorMode?.ItemsPasted += GeimOnItemsPasted;
    editorMode?.MultiSelectionFinished += GeimOnMultiSelectionFinished;
    editorMode?.MultiSelectionStarted += GeimOnMultiSelectionStarted;
    editorMode?.NodeCreated += GeimOnNodeCreated;
    editorMode?.NodeReparented += GeimOnNodeReparented;
    editorMode?.EdgePortsChanged += GeimOnEdgePortsChanged;
    editorMode?.PopulateItemContextMenu += GeimOnPopulateItemContextMenu;
    editorMode?.QueryItemToolTip += GeimOnQueryItemToolTip;

    viewerMode?.CanvasClicked += GvimOnCanvasClicked;
    viewerMode?.ItemClicked += GvimOnItemClicked;
    viewerMode?.ItemDoubleClicked += GvimOnItemDoubleClicked;
    viewerMode?.ItemLeftClicked += GvimOnItemLeftClicked;
    viewerMode?.ItemLeftDoubleClicked += GvimOnItemLeftDoubleClicked;
    viewerMode?.ItemRightClicked += GvimOnItemRightClicked;
    viewerMode?.ItemRightDoubleClicked += GvimOnItemRightDoubleClicked;
    viewerMode?.ItemsCopied += GvimOnItemsCopied;
    viewerMode?.MultiSelectionFinished += GvimOnMultiSelectionFinished;
    viewerMode?.MultiSelectionStarted += GvimOnMultiSelectionStarted;
    viewerMode?.PopulateItemContextMenu += GvimOnPopulateItemContextMenu;
    viewerMode?.QueryItemToolTip += GvimOnQueryItemToolTip;
  }

  private void DeregisterInputModeEvents() {
    editorMode?.CanvasClicked -= GeimOnCanvasClicked;
    editorMode?.DeletedItem -= GeimOnDeletedItem;
    editorMode?.DeletedSelection -= GeimOnDeletedSelection;
    editorMode?.DeletingSelection -= GeimOnDeletingSelection;
    editorMode?.ItemClicked -= GeimOnItemClicked;
    editorMode?.ItemDoubleClicked -= GeimOnItemDoubleClicked;
    editorMode?.ItemLeftClicked -= GeimOnItemLeftClicked;
    editorMode?.ItemLeftDoubleClicked -= GeimOnItemLeftDoubleClicked;
    editorMode?.ItemRightClicked -= GeimOnItemRightClicked;
    editorMode?.ItemRightDoubleClicked -= GeimOnItemRightDoubleClicked;
    editorMode?.ItemsCopied -= GeimOnItemsCopied;
    editorMode?.ItemsCut -= GeimOnItemsCut;
    editorMode?.ItemsPasted -= GeimOnItemsPasted;
    editorMode?.ItemsDuplicated -= GeimOnItemsDuplicated;
    editorMode?.MultiSelectionFinished -= GeimOnMultiSelectionFinished;
    editorMode?.MultiSelectionStarted -= GeimOnMultiSelectionStarted;
    editorMode?.NodeCreated -= GeimOnNodeCreated;
    editorMode?.NodeReparented -= GeimOnNodeReparented;
    editorMode?.EdgePortsChanged -= GeimOnEdgePortsChanged;
    editorMode?.PopulateItemContextMenu -= GeimOnPopulateItemContextMenu;
    editorMode?.QueryItemToolTip -= GeimOnQueryItemToolTip;

    viewerMode?.CanvasClicked -= GvimOnCanvasClicked;
    viewerMode?.ItemClicked -= GvimOnItemClicked;
    viewerMode?.ItemDoubleClicked -= GvimOnItemDoubleClicked;
    viewerMode?.ItemLeftClicked -= GvimOnItemLeftClicked;
    viewerMode?.ItemLeftDoubleClicked -= GvimOnItemLeftDoubleClicked;
    viewerMode?.ItemRightClicked -= GvimOnItemRightClicked;
    viewerMode?.ItemRightDoubleClicked -= GvimOnItemRightDoubleClicked;
    viewerMode?.ItemsCopied -= GvimOnItemsCopied;
    viewerMode?.MultiSelectionFinished -= GvimOnMultiSelectionFinished;
    viewerMode?.MultiSelectionStarted -= GvimOnMultiSelectionStarted;
    viewerMode?.PopulateItemContextMenu -= GvimOnPopulateItemContextMenu;
    viewerMode?.QueryItemToolTip -= GvimOnQueryItemToolTip;
  }

  private void RegisterItemDropModeEvents() {
    editorMode?.NodeDropInputMode.DragDropped += ItemDropModeDragDropped;
    editorMode?.NodeDropInputMode.DragEntered += ItemDropModeDragEntered;
    editorMode?.NodeDropInputMode.DragLeft += ItemDropModeDragLeft;
    editorMode?.NodeDropInputMode.DragOver += ItemDropModeDragOver;
    editorMode?.NodeDropInputMode.ItemCreated += ItemDropModeItemCreated;
    editorMode?.LabelDropInputMode.DragDropped += ItemDropModeDragDropped;
    editorMode?.LabelDropInputMode.DragEntered += ItemDropModeDragEntered;
    editorMode?.LabelDropInputMode.DragLeft += ItemDropModeDragLeft;
    editorMode?.LabelDropInputMode.DragOver += ItemDropModeDragOver;
    editorMode?.LabelDropInputMode.ItemCreated += ItemDropModeItemCreated;
    // PortDropInputMode inherits DragDropped, DragEntered, DragLeft, DragOver, ItemCreated events from
    // ItemDropInputMode, too
  }

  private void DeregisterItemDropModeEvents() {
    editorMode?.NodeDropInputMode.DragDropped -= ItemDropModeDragDropped;
    editorMode?.NodeDropInputMode.DragEntered -= ItemDropModeDragEntered;
    editorMode?.NodeDropInputMode.DragLeft -= ItemDropModeDragLeft;
    editorMode?.NodeDropInputMode.DragOver -= ItemDropModeDragOver;
    editorMode?.NodeDropInputMode.ItemCreated -= ItemDropModeItemCreated;
    editorMode?.LabelDropInputMode.DragDropped -= ItemDropModeDragDropped;
    editorMode?.LabelDropInputMode.DragEntered -= ItemDropModeDragEntered;
    editorMode?.LabelDropInputMode.DragLeft -= ItemDropModeDragLeft;
    editorMode?.LabelDropInputMode.DragOver -= ItemDropModeDragOver;
    editorMode?.LabelDropInputMode.ItemCreated -= ItemDropModeItemCreated;
  }

  private void RegisterEditLabelModeEvents() {
    editorMode?.EditLabelInputMode.QueryLabelAdding += EditLabelInputModeOnQueryLabelAdding;
    editorMode?.EditLabelInputMode.QueryLabelEditing += EditLabelInputModeOnQueryLabelEditing;
    editorMode?.EditLabelInputMode.LabelAdded += EditLabelInputModeOnLabelAdded;
    editorMode?.EditLabelInputMode.LabelDeleted += EditLabelInputModeOnLabelDeleted;
    editorMode?.EditLabelInputMode.LabelEdited += EditLabelInputModeOnLabelEdited;
    editorMode?.EditLabelInputMode.LabelEditingCanceled += EditLabelInputModeOnLabelEditingCanceled;
    editorMode?.EditLabelInputMode.LabelEditingStarted += EditLabelInputModeOnLabelEditingStarted;
    editorMode?.EditLabelInputMode.ValidateLabelText += EditLabelInputModeOnValidateLabelText;
  }

  private void DeregisterEditLabelModeEvents() {
    editorMode?.EditLabelInputMode.QueryLabelAdding -= EditLabelInputModeOnQueryLabelAdding;
    editorMode?.EditLabelInputMode.QueryLabelEditing -= EditLabelInputModeOnQueryLabelEditing;
    editorMode?.EditLabelInputMode.LabelAdded -= EditLabelInputModeOnLabelAdded;
    editorMode?.EditLabelInputMode.LabelDeleted -= EditLabelInputModeOnLabelDeleted;
    editorMode?.EditLabelInputMode.LabelEdited -= EditLabelInputModeOnLabelEdited;
    editorMode?.EditLabelInputMode.LabelEditingCanceled -= EditLabelInputModeOnLabelEditingCanceled;
    editorMode?.EditLabelInputMode.LabelEditingStarted -= EditLabelInputModeOnLabelEditingStarted;
    editorMode?.EditLabelInputMode.ValidateLabelText -= EditLabelInputModeOnValidateLabelText;
  }

  private void RegisterMoveModeEvents() {
    editorMode?.MoveSelectedItemsInputMode.DragCanceled += InputModeOnDragCanceled;
    editorMode?.MoveSelectedItemsInputMode.DragCanceling += InputModeOnDragCanceling;
    editorMode?.MoveSelectedItemsInputMode.DragFinished += InputModeOnDragFinished;
    editorMode?.MoveSelectedItemsInputMode.DragFinishing += InputModeOnDragFinishing;
    editorMode?.MoveSelectedItemsInputMode.DragStarted += InputModeOnDragStarted;
    editorMode?.MoveSelectedItemsInputMode.DragStarting += InputModeOnDragStarting;

    editorMode?.MoveSelectedItemsInputMode.Dragged += InputModeOnDragged;
    editorMode?.MoveSelectedItemsInputMode.Dragging += InputModeOnDragging;
  }

  private void DeregisterMoveModeEvents() {
    editorMode?.MoveSelectedItemsInputMode.DragCanceled -= InputModeOnDragCanceled;
    editorMode?.MoveSelectedItemsInputMode.DragCanceling -= InputModeOnDragCanceling;
    editorMode?.MoveSelectedItemsInputMode.DragFinished -= InputModeOnDragFinished;
    editorMode?.MoveSelectedItemsInputMode.DragFinishing -= InputModeOnDragFinishing;
    editorMode?.MoveSelectedItemsInputMode.DragStarted -= InputModeOnDragStarted;
    editorMode?.MoveSelectedItemsInputMode.DragStarting -= InputModeOnDragStarting;

    editorMode?.MoveSelectedItemsInputMode.Dragged -= InputModeOnDragged;
    editorMode?.MoveSelectedItemsInputMode.Dragging -= InputModeOnDragging;
  }

  private void RegisterItemHoverModeEvents() {
    editorMode?.ItemHoverInputMode.HoveredItemChanged += ItemHoverInputModeOnHoveredItemChanged;
    viewerMode?.ItemHoverInputMode.HoveredItemChanged += ItemHoverInputModeOnHoveredItemChanged;
  }

  private void DeregisterItemHoverModeEvents() {
    editorMode?.ItemHoverInputMode.HoveredItemChanged -= ItemHoverInputModeOnHoveredItemChanged;
    viewerMode?.ItemHoverInputMode.HoveredItemChanged -= ItemHoverInputModeOnHoveredItemChanged;
  }

  private void RegisterCreateBendModeEvents() {
    editorMode?.CreateBendInputMode.BendCreated += CreateBendInputModeOnBendCreated;
    editorMode?.CreateBendInputMode.DragCanceled += InputModeOnDragCanceled;

    editorMode?.CreateBendInputMode.Dragged += InputModeOnDragged;
    editorMode?.CreateBendInputMode.Dragging += InputModeOnDragging;
  }

  private void DeregisterCreateBendModeEvents() {
    editorMode?.CreateBendInputMode.BendCreated -= CreateBendInputModeOnBendCreated;
    editorMode?.CreateBendInputMode.DragCanceled -= InputModeOnDragCanceled;

    editorMode?.CreateBendInputMode.Dragged -= InputModeOnDragged;
    editorMode?.CreateBendInputMode.Dragging -= InputModeOnDragging;
  }

  private void RegisterContextMenuModeEvents() {
    editorMode?.ContextMenuInputMode.PopulateMenu += ContextMenuInputModeOnPopulateMenu;
    viewerMode?.ContextMenuInputMode.PopulateMenu += ContextMenuInputModeOnPopulateMenu;
  }

  private void DeregisterContextMenuModeEvents() {
    editorMode?.ContextMenuInputMode.PopulateMenu -= ContextMenuInputModeOnPopulateMenu;
    viewerMode?.ContextMenuInputMode.PopulateMenu -= ContextMenuInputModeOnPopulateMenu;
  }

  private void RegisterTextEditorModeEvents() {
    editorMode?.EditLabelInputMode.TextEditorInputMode.EditingCanceled += TextEditorInputModeOnEditingCanceled;
    editorMode?.EditLabelInputMode.TextEditorInputMode.EditingStarted += TextEditorInputModeOnEditingStarted;
    editorMode?.EditLabelInputMode.TextEditorInputMode.TextEdited += TextEditorInputModeOnTextEdited;
  }

  private void DeregisterTextEditorModeEvents() {
    editorMode?.EditLabelInputMode.TextEditorInputMode.EditingCanceled -= TextEditorInputModeOnEditingCanceled;
    editorMode?.EditLabelInputMode.TextEditorInputMode.EditingStarted -= TextEditorInputModeOnEditingStarted;
    editorMode?.EditLabelInputMode.TextEditorInputMode.TextEdited -= TextEditorInputModeOnTextEdited;
  }

  private void RegisterNavigationModeEvents() {
    editorMode?.NavigationInputMode.GroupCollapsed += NavigationInputModeOnGroupCollapsed;
    editorMode?.NavigationInputMode.GroupCollapsing += NavigationInputModeOnGroupCollapsing;
    editorMode?.NavigationInputMode.GroupEntered += NavigationInputModeOnGroupEntered;
    editorMode?.NavigationInputMode.GroupEntering += NavigationInputModeOnGroupEntering;
    editorMode?.NavigationInputMode.GroupExited += NavigationInputModeOnGroupExited;
    editorMode?.NavigationInputMode.GroupExiting += NavigationInputModeOnGroupExiting;
    editorMode?.NavigationInputMode.GroupExpanded += NavigationInputModeOnGroupExpanded;
    editorMode?.NavigationInputMode.GroupExpanding += NavigationInputModeOnGroupExpanding;

    viewerMode?.NavigationInputMode.GroupCollapsed += NavigationInputModeOnGroupCollapsed;
    viewerMode?.NavigationInputMode.GroupCollapsing += NavigationInputModeOnGroupCollapsing;
    viewerMode?.NavigationInputMode.GroupEntered += NavigationInputModeOnGroupEntered;
    viewerMode?.NavigationInputMode.GroupEntering += NavigationInputModeOnGroupEntering;
    viewerMode?.NavigationInputMode.GroupExited += NavigationInputModeOnGroupExited;
    viewerMode?.NavigationInputMode.GroupExiting += NavigationInputModeOnGroupExiting;
    viewerMode?.NavigationInputMode.GroupExpanded += NavigationInputModeOnGroupExpanded;
    viewerMode?.NavigationInputMode.GroupExpanding += NavigationInputModeOnGroupExpanding;
  }

  private void DeregisterNavigationModeEvents() {
    editorMode?.NavigationInputMode.GroupCollapsed -= NavigationInputModeOnGroupCollapsed;
    editorMode?.NavigationInputMode.GroupCollapsing -= NavigationInputModeOnGroupCollapsing;
    editorMode?.NavigationInputMode.GroupEntered -= NavigationInputModeOnGroupEntered;
    editorMode?.NavigationInputMode.GroupEntering -= NavigationInputModeOnGroupEntering;
    editorMode?.NavigationInputMode.GroupExited -= NavigationInputModeOnGroupExited;
    editorMode?.NavigationInputMode.GroupExiting -= NavigationInputModeOnGroupExiting;
    editorMode?.NavigationInputMode.GroupExpanded -= NavigationInputModeOnGroupExpanded;
    editorMode?.NavigationInputMode.GroupExpanding -= NavigationInputModeOnGroupExpanding;

    viewerMode?.NavigationInputMode.GroupCollapsed -= NavigationInputModeOnGroupCollapsed;
    viewerMode?.NavigationInputMode.GroupCollapsing -= NavigationInputModeOnGroupCollapsing;
    viewerMode?.NavigationInputMode.GroupEntered -= NavigationInputModeOnGroupEntered;
    viewerMode?.NavigationInputMode.GroupEntering -= NavigationInputModeOnGroupEntering;
    viewerMode?.NavigationInputMode.GroupExited -= NavigationInputModeOnGroupExited;
    viewerMode?.NavigationInputMode.GroupExiting -= NavigationInputModeOnGroupExiting;
    viewerMode?.NavigationInputMode.GroupExpanded -= NavigationInputModeOnGroupExpanded;
    viewerMode?.NavigationInputMode.GroupExpanding -= NavigationInputModeOnGroupExpanding;
  }

  private void RegisterClickModeEvents() {
    editorMode?.ClickInputMode.Clicked += ClickInputModeOnClicked;
    viewerMode?.ClickInputMode.Clicked += ClickInputModeOnClicked;
  }

  private void DeregisterClickModeEvents() {
    editorMode?.ClickInputMode.Clicked -= ClickInputModeOnClicked;
    viewerMode?.ClickInputMode.Clicked -= ClickInputModeOnClicked;
  }

  private void RegisterHandleModeEvents() {
    editorMode?.HandleInputMode.DragCanceled += InputModeOnDragCanceled;
    editorMode?.HandleInputMode.DragCanceling += InputModeOnDragCanceling;
    editorMode?.HandleInputMode.DragFinished += InputModeOnDragFinished;
    editorMode?.HandleInputMode.DragFinishing += InputModeOnDragFinishing;
    editorMode?.HandleInputMode.DragStarted += InputModeOnDragStarted;
    editorMode?.HandleInputMode.DragStarting += InputModeOnDragStarting;

    editorMode?.HandleInputMode.Dragged += InputModeOnDragged;
    editorMode?.HandleInputMode.Dragging += InputModeOnDragging;
    editorMode?.HandleInputMode.Clicked += InputModeOnClick;
  }

  private void DeregisterHandleModeEvents() {
    editorMode?.HandleInputMode.DragCanceled -= InputModeOnDragCanceled;
    editorMode?.HandleInputMode.DragCanceling -= InputModeOnDragCanceling;
    editorMode?.HandleInputMode.DragFinished -= InputModeOnDragFinished;
    editorMode?.HandleInputMode.DragFinishing -= InputModeOnDragFinishing;
    editorMode?.HandleInputMode.DragStarted -= InputModeOnDragStarted;
    editorMode?.HandleInputMode.DragStarting -= InputModeOnDragStarting;

    editorMode?.HandleInputMode.Dragged -= InputModeOnDragged;
    editorMode?.HandleInputMode.Dragging -= InputModeOnDragging;
    editorMode?.HandleInputMode.Clicked -= InputModeOnClick;
  }

  private void RegisterMoveViewportModeEvents() {
    editorMode?.MoveViewportInputMode.DragCanceled += InputModeOnDragCanceled;
    editorMode?.MoveViewportInputMode.DragCanceling += InputModeOnDragCanceling;
    editorMode?.MoveViewportInputMode.DragFinished += InputModeOnDragFinished;
    editorMode?.MoveViewportInputMode.DragFinishing += InputModeOnDragFinishing;
    editorMode?.MoveViewportInputMode.DragStarted += InputModeOnDragStarted;
    editorMode?.MoveViewportInputMode.DragStarting += InputModeOnDragStarting;

    editorMode?.MoveViewportInputMode.Dragged += InputModeOnDragged;
    editorMode?.MoveViewportInputMode.Dragging += InputModeOnDragging;

    viewerMode?.MoveViewportInputMode.DragCanceled += InputModeOnDragCanceled;
    viewerMode?.MoveViewportInputMode.DragCanceling += InputModeOnDragCanceling;
    viewerMode?.MoveViewportInputMode.DragFinished += InputModeOnDragFinished;
    viewerMode?.MoveViewportInputMode.DragFinishing += InputModeOnDragFinishing;
    viewerMode?.MoveViewportInputMode.DragStarted += InputModeOnDragStarted;
    viewerMode?.MoveViewportInputMode.DragStarting += InputModeOnDragStarting;

    viewerMode?.MoveViewportInputMode.Dragged += InputModeOnDragged;
    viewerMode?.MoveViewportInputMode.Dragging += InputModeOnDragging;
  }

  private void DeregisterMoveViewportModeEvents() {
    editorMode?.MoveViewportInputMode.DragCanceled -= InputModeOnDragCanceled;
    editorMode?.MoveViewportInputMode.DragCanceling -= InputModeOnDragCanceling;
    editorMode?.MoveViewportInputMode.DragFinished -= InputModeOnDragFinished;
    editorMode?.MoveViewportInputMode.DragFinishing -= InputModeOnDragFinishing;
    editorMode?.MoveViewportInputMode.DragStarted -= InputModeOnDragStarted;
    editorMode?.MoveViewportInputMode.DragStarting -= InputModeOnDragStarting;

    editorMode?.MoveViewportInputMode.Dragged -= InputModeOnDragged;
    editorMode?.MoveViewportInputMode.Dragging -= InputModeOnDragging;

    viewerMode?.MoveViewportInputMode.DragCanceled -= InputModeOnDragCanceled;
    viewerMode?.MoveViewportInputMode.DragCanceling -= InputModeOnDragCanceling;
    viewerMode?.MoveViewportInputMode.DragFinished -= InputModeOnDragFinished;
    viewerMode?.MoveViewportInputMode.DragFinishing -= InputModeOnDragFinishing;
    viewerMode?.MoveViewportInputMode.DragStarted -= InputModeOnDragStarted;
    viewerMode?.MoveViewportInputMode.DragStarting -= InputModeOnDragStarting;

    viewerMode?.MoveViewportInputMode.Dragged -= InputModeOnDragged;
    viewerMode?.MoveViewportInputMode.Dragging -= InputModeOnDragging;
  }

  private void RegisterCreateEdgeModeEvents() {
    editorMode?.CreateEdgeInputMode.EdgeCreated += CreateEdgeInputModeOnEdgeCreated;
    editorMode?.CreateEdgeInputMode.EdgeCreationStarted += CreateEdgeInputModeOnEdgeCreationStarted;
    editorMode?.CreateEdgeInputMode.GestureCanceled += CreateEdgeInputModeOnGestureCanceled;
    editorMode?.CreateEdgeInputMode.GestureCanceling += CreateEdgeInputModeOnGestureCanceling;
    editorMode?.CreateEdgeInputMode.GestureFinished += CreateEdgeInputModeOnGestureFinished;
    editorMode?.CreateEdgeInputMode.GestureFinishing += CreateEdgeInputModeOnGestureFinishing;
    editorMode?.CreateEdgeInputMode.GestureStarted += CreateEdgeInputModeOnGestureStarted;
    editorMode?.CreateEdgeInputMode.GestureStarting += CreateEdgeInputModeOnGestureStarting;
    editorMode?.CreateEdgeInputMode.Moved += CreateEdgeInputModeOnMoved;
    editorMode?.CreateEdgeInputMode.Moving += CreateEdgeInputModeOnMoving;
    editorMode?.CreateEdgeInputMode.PortAdded += CreateEdgeInputModeOnPortAdded;
    editorMode?.CreateEdgeInputMode.StartPortCandidateChanged += CreateEdgeInputModeOnStartPortCandidateChanged;
    editorMode?.CreateEdgeInputMode.EndPortCandidateChanged += CreateEdgeInputModeOnEndPortCandidateChanged;
    editorMode?.CreateEdgeInputMode.EdgeDirectionReversed += CreateEdgeInputModeOnEdgeDirectionReversed;
  }

  private void DeregisterCreateEdgeModeEvents() {
    editorMode?.CreateEdgeInputMode.EdgeCreated -= CreateEdgeInputModeOnEdgeCreated;
    editorMode?.CreateEdgeInputMode.EdgeCreationStarted -= CreateEdgeInputModeOnEdgeCreationStarted;
    editorMode?.CreateEdgeInputMode.GestureCanceled -= CreateEdgeInputModeOnGestureCanceled;
    editorMode?.CreateEdgeInputMode.GestureCanceling -= CreateEdgeInputModeOnGestureCanceling;
    editorMode?.CreateEdgeInputMode.GestureFinished -= CreateEdgeInputModeOnGestureFinished;
    editorMode?.CreateEdgeInputMode.GestureFinishing -= CreateEdgeInputModeOnGestureFinishing;
    editorMode?.CreateEdgeInputMode.GestureStarted -= CreateEdgeInputModeOnGestureStarted;
    editorMode?.CreateEdgeInputMode.GestureStarting -= CreateEdgeInputModeOnGestureStarting;
    editorMode?.CreateEdgeInputMode.Moved -= CreateEdgeInputModeOnMoved;
    editorMode?.CreateEdgeInputMode.Moving -= CreateEdgeInputModeOnMoving;
    editorMode?.CreateEdgeInputMode.PortAdded -= CreateEdgeInputModeOnPortAdded;
    editorMode?.CreateEdgeInputMode.StartPortCandidateChanged -= CreateEdgeInputModeOnStartPortCandidateChanged;
    editorMode?.CreateEdgeInputMode.EndPortCandidateChanged -= CreateEdgeInputModeOnEndPortCandidateChanged;
    editorMode?.CreateEdgeInputMode.EdgeDirectionReversed -= CreateEdgeInputModeOnEdgeDirectionReversed;
  }

  private void RegisterSelectionEvents() {
    graphControl.Selection.ItemAdded += SelectionOnItemAdded;
    graphControl.Selection.ItemRemoved += SelectionOnItemRemoved;
  }

  private void DeregisterSelectionEvents() {
    graphControl.Selection.ItemAdded -= SelectionOnItemAdded;
    graphControl.Selection.ItemRemoved -= SelectionOnItemRemoved;
  }

  #endregion


  #region InputMode Installing

  private void InstallEditorMode() {
    graphControl.InputMode = editorMode;
  }

  private void InstallViewerMode() {
    graphControl.InputMode = viewerMode;
  }

  private void EnableOrthogonalEdges() {
    editorMode?.OrthogonalEdgeEditingContext.Enabled = true;
  }

  private void EnableWaitForSecondClick() {
    editorMode?.ClickInputMode.ClickReportingPolicy = ClickReportingPolicy.WaitForDoubleClick;
    viewerMode?.ClickInputMode.ClickReportingPolicy = ClickReportingPolicy.WaitForDoubleClick;
  }

  private void DisableWaitForSecondClick() {
    editorMode?.ClickInputMode.ClickReportingPolicy = ClickReportingPolicy.Instant;
    viewerMode?.ClickInputMode.ClickReportingPolicy = ClickReportingPolicy.Instant;
  }

  private void DisableOrthogonalEdges() {
    editorMode?.OrthogonalEdgeEditingContext.Enabled = false;
  }

  #endregion

  #region Graph Events

  private void OnDisplaysInvalidated(object? sender, EventArgs args) {
    Log("Displays Invalidated");
  }

  private void OnEdgeStyleChanged(object? sender, ItemChangedEventArgs<IEdge, IEdgeStyle> args) {
    Log("Edge Style Changed: " + args.Item, "EdgeStyleChanged");
  }

  private void OnEdgePortsChanged(object? sender, EdgeEventArgs args) {
    Log("Edge Ports Changed: " + args.Item, "EdgePortsChanged");
  }

  private void OnEdgeTagChanged(object? sender, ItemChangedEventArgs<IEdge, object> args) {
    Log("Edge Tag Changed: " + args.Item, "EdgeTagChanged");
  }

  private void OnEdgeCreated(object? sender, ItemEventArgs<IEdge> args) {
    Log("Edge Created: " + args.Item, "EdgeCreated");
  }

  private void OnEdgeRemoved(object? sender, ItemEventArgs<IEdge> args) {
    Log("Edge Removed: " + args.Item, "EdgeRemoved");
  }

  private void OnLabelAdded(object? sender, ItemEventArgs<ILabel> args) {
    Log("Label Added: " + args.Item, "LabelAdded");
  }

  private void OnLabelLayoutParameterChanged(object? sender, ItemChangedEventArgs<ILabel, ILabelModelParameter> args) {
    Log("Label Layout Parameter Changed: " + args.Item, "LabelLayoutParameterChanged");
  }

  private void OnLabelStyleChanged(object? sender, ItemChangedEventArgs<ILabel, ILabelStyle> args) {
    Log("Label Style Changed: " + args.Item, "LabelStyleChanged");
  }

  private void OnLabelPreferredSizeChanged(object? sender, ItemChangedEventArgs<ILabel, SizeD> args) {
    Log("Label Preferred Size Changed: " + args.Item, "LabelPreferredSizeChanged");
  }

  private void OnLabelTagChanged(object? sender, ItemChangedEventArgs<ILabel, object> args) {
    Log("Label Tag Changed: " + args.Item, "LabelTagChanged");
  }

  private void OnLabelTextChanged(object? sender, ItemChangedEventArgs<ILabel, string> args) {
    Log("Label Text Changed: " + args.Item, "LabelTextChanged");
  }

  private void OnLabelRemoved(object? sender, ItemEventArgs<ILabel> args) {
    Log("Label Removed: " + args.Item, "LabelRemoved");
  }

  private void OnNodeStyleChanged(object? sender, ItemChangedEventArgs<INode, INodeStyle> args) {
    Log("Node Style Changed: " + args.Item, "NodeStyleChanged");
  }

  private void OnNodeTagChanged(object? sender, ItemChangedEventArgs<INode, object> args) {
    Log("Node Tag Changed: " + args.Item, "NodeTagChanged");
  }

  private void OnNodeCreated(object? sender, ItemEventArgs<INode> args) {
    Log("Node Created: " + args.Item, "NodeCreated");
  }

  private void OnNodeRemoved(object? sender, ItemEventArgs<INode> args) {
    Log("Node Removed: " + args.Item, "NodeRemoved");
  }

  private void OnIsGroupNodeChanged(object? sender, NodeEventArgs args) {
    Log("Group State Changed: " + args.IsGroupNode, "IsGroupNodeChanged");
  }

  private void OnParentChanged(object? sender, NodeEventArgs args) {
    var newParent = graphControl.Graph.GetParent(args.Item);
    Log("Parent Changed: " + args.Parent + " -> " + newParent, "ParentChanged");
  }

  private void OnPortAdded(object? sender, ItemEventArgs<IPort> args) {
    Log("Port Added: " + args.Item, "PortAdded");
  }

  private void OnPortLocationParameterChanged(
      object? sender,
      ItemChangedEventArgs<IPort, IPortLocationModelParameter> args) {
    Log("Port Location Parameter Changed: " + args.Item, "PortLocationParameterChanged");
  }

  private void OnPortStyleChanged(object? sender, ItemChangedEventArgs<IPort, IPortStyle> args) {
    Log("Port Style Changed: " + args.Item, "PortStyleChanged");
  }

  private void OnPortTagChanged(object? sender, ItemChangedEventArgs<IPort, object> args) {
    Log("Port Tag Changed: " + args.Item, "PortTagChanged");
  }

  private void OnPortRemoved(object? sender, ItemEventArgs<IPort> args) {
    Log("Port Removed: " + args.Item, "PortRemoved");
  }

  private void OnBendAdded(object? sender, ItemEventArgs<IBend> args) {
    Log("Bend Added: " + args.Item, "BendAdded");
  }

  private void OnBendLocationChanged(object? sender, IBend bend, PointD oldLocation) {
    Log("Bend Location Changed: " + bend + "; " + oldLocation, "BendLocationChanged");
  }

  private void OnBendTagChanged(object? sender, ItemChangedEventArgs<IBend, object> args) {
    Log("Bend Tag Changed: " + args.Item, "BendTagChanged");
  }

  private void OnBendRemoved(object? sender, ItemEventArgs<IBend> args) {
    Log("Bend Removed: " + args.Item, "BendRemoved");
  }

  private void FoldingOnPropertyChanged(object? sender, PropertyChangedEventArgs args) {
    Log("PropertyChanged: " + args.PropertyName, "PropertyChanged");
  }

  private void FoldingOnGroupExpanded(object? sender, ItemEventArgs<INode> args) {
    Log("Group Expanded: " + args.Item, "GroupExpanded");
  }

  private void FoldingOnGroupCollapsed(object? sender, ItemEventArgs<INode> args) {
    Log("Group Collapsed: " + args.Item, "GroupCollapsed");
  }

  #endregion

  #region Clipboard Events

  private void ClipboardOnGraphCopiedToClipboard(object? sender, ItemCopiedEventArgs<IGraph> args) {
    Log("Graph copied to Clipboard");
  }

  private void ClipboardOnNodeCopiedToClipboard(object? sender, ItemCopiedEventArgs<INode> args) {
    Log("Node copied to Clipboard");
  }

  private void ClipboardOnEdgeCopiedToClipboard(object? sender, ItemCopiedEventArgs<IEdge> args) {
    Log("Edge copied to Clipboard");
  }

  private void ClipboardOnPortCopiedToClipboard(object? sender, ItemCopiedEventArgs<IPort> args) {
    Log("Port copied to Clipboard");
  }

  private void ClipboardOnLabelCopiedToClipboard(object? sender, ItemCopiedEventArgs<ILabel> args) {
    Log("Label copied to Clipboard");
  }

  private void ClipboardOnObjectCopiedToClipboard(object? sender, ItemCopiedEventArgs<object> args) {
    Log("Object copied to Clipboard");
  }

  private void ClipboardOnGraphCopiedFromClipboard(object? sender, ItemCopiedEventArgs<IGraph> args) {
    Log("Graph copied from Clipboard");
  }

  private void ClipboardOnNodeCopiedFromClipboard(object? sender, ItemCopiedEventArgs<INode> args) {
    Log("Node copied from Clipboard");
  }

  private void ClipboardOnEdgeCopiedFromClipboard(object? sender, ItemCopiedEventArgs<IEdge> args) {
    Log("Edge  copied from Clipboard");
  }

  private void ClipboardOnPortCopiedFromClipboard(object? sender, ItemCopiedEventArgs<IPort> args) {
    Log("Port  copied from Clipboard");
  }

  private void ClipboardOnLabelCopiedFromClipboard(object? sender, ItemCopiedEventArgs<ILabel> args) {
    Log("Label copied from Clipboard");
  }

  private void ClipboardOnObjectCopiedFromClipboard(object? sender, ItemCopiedEventArgs<object> args) {
    Log("Object copied from Clipboard");
  }

  private void ClipboardOnGraphDuplicated(object? sender, ItemCopiedEventArgs<IGraph> args) {
    Log("Graph duplicated.");
  }

  private void ClipboardOnNodeDuplicated(object? sender, ItemCopiedEventArgs<INode> args) {
    Log("Node duplicated");
  }

  private void ClipboardOnEdgeDuplicated(object? sender, ItemCopiedEventArgs<IEdge> args) {
    Log("Edge duplicated");
  }

  private void ClipboardOnPortDuplicated(object? sender, ItemCopiedEventArgs<IPort> args) {
    Log("Port duplicated");
  }

  private void ClipboardOnLabelDuplicated(object? sender, ItemCopiedEventArgs<ILabel> args) {
    Log("Label duplicated");
  }

  private void ClipboardOnObjectDuplicated(object? sender, ItemCopiedEventArgs<object> args) {
    Log("Object duplicated");
  }

  private void ClipboardOnItemsCutting(object? sender, EventArgs args) {
    Log("Clipboard operation: Cutting");
  }

  private void ClipboardOnItemsCut(object? sender, EventArgs args) {
    Log("Clipboard operation: Cut");
  }

  private void ClipboardOnItemsCopying(object? sender, EventArgs args) {
    Log("Clipboard operation: Copying");
  }

  private void ClipboardOnItemsCopied(object? sender, EventArgs args) {
    Log("Clipboard operation: Copied");
  }

  private void ClipboardOnItemsPasting(object? sender, EventArgs args) {
    Log("Clipboard operation: Pasting");
  }

  private void ClipboardOnItemsPasted(object? sender, EventArgs args) {
    Log("Clipboard operation: Pasted");
  }

  private void ClipboardOnItemsDuplicating(object? sender, EventArgs args) {
    Log("Clipboard operation: Duplicating");
  }

  private void ClipboardOnItemsDuplicated(object? sender, EventArgs args) {
    Log("Clipboard operation: Duplicated");
  }

  #endregion

  #region Undo Events

  private void UndoEngineOnPropertyChanged(object? sender, PropertyChangedEventArgs args) {
    Log("PropertyChanged: " + args.PropertyName, "PropertyChanged");
  }

  private void UndoEngineOnUnitUndone(object? sender, EventArgs args) {
    Log("Undo performed");
  }

  private void UndoEngineOnUnitRedone(object? sender, EventArgs args) {
    Log("Redo performed");
  }

  #endregion

  #region GraphControl Events

  private void ControlOnCurrentItemChanged(
      object? sender,
      AvaloniaPropertyChangedEventArgs<IModelItem> avaloniaPropertyChangedEventArgs) {
    Log("GraphControl CurrentItemChanged");
  }

  #endregion

  #region GraphControl Key Events

  private void ControlOnCompoundKeyDown(object? sender, CompoundKeyEventArgs args) {
    Log("GraphControl CompoundKeyPressed: " + args.KeyCode, "GraphControlKeyPressed");
  }

  private void ControlOnCompoundKeyUp(object? sender, CompoundKeyEventArgs args) {
    Log("GraphControl CompoundKeyReleased: " + args.KeyCode, "GraphControlKeyReleased");
  }

  private void ControlOnCompoundKeyTextInput(object? sender, CompoundKeyEventArgs args) {
    Log("GraphControl CompoundKeyTyped: " + args.KeyCode, "GraphControlKeyTyped");
  }

  #endregion

  #region GraphControl Pointer Events

  private void ControlOnPointerClick(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerClicked ({me.PointerType} {me.PointerId}, location: ({me.Location.X}, {me.Location.Y}), button: {me.ChangedButtons}, ClickCount: {me.ClickCount})", "PointerClick");
  }

  private void ControlOnPointerDrag(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerDragged ({me.PointerType} {me.PointerId}, location: ({me.Location.X}, {me.Location.Y}))", "PointerDrag");
  }

  private void ControlOnPointerEntered(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerEntered ({me.PointerType} {me.PointerId})", "PointerEnter");
  }

  private void ControlOnPointerLeave(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerExited ({me.PointerType} {me.PointerId})", "PointerExit");
  }

  private void ControlOnLostPointerCapture(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerLostCapture ({me.PointerType} {me.PointerId})", "PointerCapture");
  }

  private void ControlOnPointerMoved(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerMoved ({me.PointerType} {me.PointerId}, location: ({me.Location.X}, {me.Location.Y}))", "PointerMove");
  }

  private void ControlOnPointerDown(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerDown ({me.PointerType} {me.PointerId}, location: ({me.Location.X}, {me.Location.Y}), button: {me.ChangedButtons})", "PointerDown");
  }

  private void ControlOnPointerUp(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerUp ({me.PointerType} {me.PointerId}, location: ({me.Location.X}, {me.Location.Y}), button: {me.ChangedButtons})", "PointerUp");
  }

  private void ControlOnWheel(object? sender, PointerEventArgs me) {
    var direction = me switch {
        { WheelDeltaY: < 0 } => "🞃",
        { WheelDeltaY: > 0 } => "🞁",
        { WheelDeltaX: < 0 } => "🞀",
        { WheelDeltaX: > 0 } => "🞂",
        _ => null
    };
    Log($"GraphControl Wheel ({direction} {(me.WheelDeltaX != 0 ? me.WheelDeltaX : me.WheelDeltaY)})", "Wheel");
  }

  private void ControlOnPointerLongPress(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerLongPressed ({me.PointerType} {me.PointerId})", "PointerLongPress");
  }

  private void ControlOnPointerLongRest(object? sender, PointerEventArgs me) {
    Log($"GraphControl PointerLongRest ({me.PointerType} {me.PointerId})", "PointerLongRest");
  }

  #endregion

  #region GraphControl Render Events

  private void ControlOnPrepareRenderContext(object? sender, PrepareRenderContextEventArgs args) {
    Log("GraphControl PrepareRenderContext");
  }

  private void ControlOnUpdatedVisual(object? sender, RoutedEventArgs routedEventArgs) {
    Log("GraphControl UpdatedVisual");
  }

  private void ControlOnUpdatingVisual(object? sender, RoutedEventArgs routedEventArgs) {
    Log("GraphControl UpdatingVisual");
  }

  #endregion

  #region GraphControl Navigation Events

  private void ControlOnViewportChanged(object? sender, PropertyChangedEventArgs args) {
    Log("GraphControl ViewportChanged");
  }

  private void ControlOnZoomChanged(object? sender, AvaloniaPropertyChangedEventArgs avaloniaPropertyChangedEventArgs) {
    Log("GraphControl ZoomChanged");
  }

  #endregion

  #region Node Layout Changed Event

  private void OnNodeLayoutChanged(object? source, INode node, RectD oldLayout) {
    Log("Node Layout Changed");
  }

  #endregion

  #region ItemDropInputMode Events

  private void ItemDropModeDragDropped(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragDropped", "DragDropped");
  }

  private void ItemDropModeDragEntered(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragEntered", "DragEntered");
  }

  private void ItemDropModeDragLeft(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragLeft", "DragLeft");
  }

  private void ItemDropModeDragOver(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragOver", "DragOver");
  }

  private void ItemDropModeItemCreated(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " ItemCreated", "ItemCreated");
  }

  #endregion

  #region EditLabelInputMode Events

  private void EditLabelInputModeOnQueryLabelAdding(object? sender, LabelEditingEventArgs e) {
    Log("EditLabelInputMode QueryLabelAdding");
  }

  private void EditLabelInputModeOnLabelAdded(object? sender, InputModeItemEventArgs<ILabel> args) {
    Log("EditLabelInputMode LabelAdded");
  }

  private void EditLabelInputModeOnLabelDeleted(object? sender, InputModeItemEventArgs<ILabel> args) {
    Log("EditLabelInputMode LabelDeleted");
  }

  private void EditLabelInputModeOnQueryLabelEditing(object? sender, LabelEditingEventArgs e) {
    Log("EditLabelInputMode QueryLabelEditing");
  }

  private void EditLabelInputModeOnLabelEdited(object? sender, InputModeItemEventArgs<ILabel> args) {
    Log("EditLabelInputMode LabelEdited");
  }

  private void EditLabelInputModeOnLabelEditingStarted(object? sender, InputModeItemEventArgs<ILabel> args) {
    Log("EditLabelInputMode LabelEditingStarted");
  }

  private void EditLabelInputModeOnLabelEditingCanceled(object? sender, InputModeItemEventArgs<ILabel> args) {
    Log("EditLabelInputMode LabelEditingCanceled");
  }

  private void EditLabelInputModeOnValidateLabelText(object? sender, LabelTextValidatingEventArgs args) {
    Log("EditLabelInputMode ValidateLabelText");
  }

  #endregion

  #region GraphEditorInputMode Events

  private void GeimOnCanvasClicked(object? sender, ClickEventArgs args) {
    Log("GraphEditorInputMode CanvasClicked");
  }

  private void GeimOnDeletedItem(object? sender, InputModeItemChangedEventArgs<IModelItem, EventArgs> args) {
    Log("GraphEditorInputMode DeletedItem");
  }

  private void GeimOnDeletedSelection(object? sender, ItemsEventArgs args) {
    Log("GraphEditorInputMode DeletedSelection");
  }

  private void GeimOnDeletingSelection(object? sender, SelectionEventArgs<IModelItem> args) {
    Log("GraphEditorInputMode DeletingSelection");
  }

  private void GeimOnItemClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphEditorInputMode ItemClicked" + (args.Handled ? "(Handled)" : "(Unhandled)"));
  }

  private void GeimOnItemDoubleClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphEditorInputMode ItemDoubleClicked" + (args.Handled ? "(Handled)" : "(Unhandled)"));
  }

  private void GeimOnItemLeftClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphEditorInputMode ItemLeftClicked" + (args.Handled ? "(Handled)" : "(Unhandled)"));
  }

  private void GeimOnItemLeftDoubleClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphEditorInputMode ItemLeftDoubleClicked" + (args.Handled ? "(Handled)" : "(Unhandled)"));
  }

  private void GeimOnItemRightClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphEditorInputMode ItemRightClicked" + (args.Handled ? "(Handled)" : "(Unhandled)"));
  }

  private void GeimOnItemRightDoubleClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphEditorInputMode ItemRightDoubleClicked" + (args.Handled ? "(Handled)" : "(Unhandled)"));
  }

  private void GeimOnMultiSelectionFinished(object? sender, SelectionEventArgs<IModelItem> args) {
    Log("GraphEditorInputMode MultiSelectionFinished");
  }

  private void GeimOnMultiSelectionStarted(object? sender, SelectionEventArgs<IModelItem> args) {
    Log("GraphEditorInputMode MultiSelectionStarted");
  }

  private void GeimOnNodeCreated(object? sender, InputModeItemEventArgs<INode> args) {
    Log("GraphEditorInputMode NodeCreated");
  }

  private void GeimOnNodeReparented(object? sender, InputModeItemChangedEventArgs<INode, NodeEventArgs> args) {
    Log("GraphEditorInputMode NodeReparented");
  }

  private void GeimOnEdgePortsChanged(object? sender, InputModeItemChangedEventArgs<IEdge, EdgeEventArgs> args) {
    var detail = args.Details;
    Log("GraphEditorInputMode Edge " + args.Item + " Ports Changed from " + detail.SourcePort + "->" +
        detail.TargetPort + " to " + detail.Item.SourcePort + "->" + detail.Item.TargetPort);
  }

  private void GeimOnPopulateItemContextMenu(object? sender, PopulateItemContextMenuEventArgs<IModelItem> args) {
    var type = GraphItemTypesSupport.GetItemType(args.Item);
    Log("GraphEditorInputMode PopulateItemContextMenu for " + type + " " +
        (args.Handled ? "(Handled)" : "(Unhandled)"));
  }

  private void GeimOnQueryItemToolTip(object? sender, QueryItemToolTipEventArgs<IModelItem> args) {
    var type = GraphItemTypesSupport.GetItemType(args.Item);
    Log("GraphEditorInputMode QueryItemToolTip for " + type + " " + (args.Handled ? "(Handled)" : "(Unhandled)"));
  }

  private void GeimOnItemsCopied(object? sender, EventArgs e) {
    Log("GraphEditorInputMode ItemsCopied");
  }

  private void GeimOnItemsCut(object? sender, EventArgs e) {
    Log("GraphEditorInputMode ItemsCut");
  }

  private void GeimOnItemsPasted(object? sender, EventArgs e) {
    Log("GraphEditorInputMode ItemsPasted");
  }

  private void GeimOnItemsDuplicated(object? sender, EventArgs e) {
    Log("GraphEditorInputMode ItemsDuplicated");
  }

  #endregion

  #region GraphViewerInputMode Events

  private void GvimOnCanvasClicked(object? sender, ClickEventArgs args) {
    Log("GraphViewerInputMode CanvasClicked");
  }

  private void GvimOnItemClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphViewerInputMode ItemClicked");
  }

  private void GvimOnItemDoubleClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphViewerInputMode ItemDoubleClicked");
  }

  private void GvimOnItemLeftClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphViewerInputMode ItemLeftClicked");
  }

  private void GvimOnItemLeftDoubleClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphViewerInputMode ItemLeftDoubleClicked");
  }

  private void GvimOnItemRightClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphViewerInputMode ItemRightClicked");
  }

  private void GvimOnItemRightDoubleClicked(object? sender, ItemClickedEventArgs<IModelItem> args) {
    Log("GraphViewerInputMode ItemRightDoubleClicked");
  }

  private void GvimOnMultiSelectionFinished(object? sender, SelectionEventArgs<IModelItem> args) {
    Log("GraphViewerInputMode MultiSelectionFinished");
  }

  private void GvimOnMultiSelectionStarted(object? sender, SelectionEventArgs<IModelItem> args) {
    Log("GraphViewerInputMode MultiSelectionStarted");
  }

  private void GvimOnPopulateItemContextMenu(
      object? sender,
      PopulateItemContextMenuEventArgs<IModelItem> populateItemContextMenuEventArgs) {
    Log("GraphViewerInputMode PopulateItemContextMenu");
  }

  private void GvimOnQueryItemToolTip(object? sender, QueryItemToolTipEventArgs<IModelItem> queryItemToolTipEventArgs) {
    Log("GraphViewerInputMode QueryItemToolTip");
  }

  private void GvimOnItemsCopied(object? sender, EventArgs e) {
    Log("GraphViewerInputMode ItemsCopied");
  }

  #endregion

  #region Drag Events

  private void InputModeOnDragCanceled(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragCanceled", "DragCanceled");
  }

  private void InputModeOnDragCanceling(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragCanceling", "DragCanceling");
  }

  private void InputModeOnDragFinished(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragFinished", "DragFinished");
  }

  private void InputModeOnDragFinishing(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragFinishing" + GetAffectedItems(sender), "DragFinishing");
  }

  private void InputModeOnDragged(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " Dragged", "Dragged");
  }

  private void InputModeOnDragging(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " Dragging", "Dragging");
  }

  private void InputModeOnDragStarted(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragStarted" + GetAffectedItems(sender), "DragStarted");
  }

  private void InputModeOnClick(object? sender, ClickEventArgs args) {
    Log(sender?.GetType().Name + " Clicked Handle", "HandleClicked");
  }

  private static string GetAffectedItems(object? sender) {
    IEnumerable<IModelItem>? items = null;
    if (sender is MoveInputMode mim) {
      items = mim.AffectedItems;
    }
    if (sender is HandleInputMode him) {
      items = him.AffectedItems;
    }
    if (items != null) {
      var modelItems = items as IModelItem[] ?? items.ToArray();
      var nodeCount = modelItems.OfType<INode>().Count();
      var edgeCount = modelItems.OfType<IEdge>().Count();
      var bendCount = modelItems.OfType<IBend>().Count();
      var labelCount = modelItems.OfType<ILabel>().Count();
      var portCount = modelItems.OfType<IPort>().Count();
      return string.Format(" ({0} items: {1} nodes, {2} bends, {3} edges, {4} labels, {5} ports)", modelItems.Length,
          nodeCount, bendCount, edgeCount, labelCount, portCount);
    }
    return "";
  }

  private void InputModeOnDragStarting(object? sender, InputModeEventArgs args) {
    Log(sender?.GetType().Name + " DragStarting", "DragStarting");
  }

  #endregion

  #region ItemHoverInputMode Events

  private void ItemHoverInputModeOnHoveredItemChanged(object? sender, HoveredItemChangedEventArgs args) {
    var oldType = GraphItemTypesSupport.GetItemType(args.OldItem);
    var newType = GraphItemTypesSupport.GetItemType(args.Item);
    Log("HoverInputMode Item changed from " + oldType + " to " + newType, "HoveredItemChanged");
  }

  #endregion

  #region CreateBendInputMode Events

  private void CreateBendInputModeOnBendCreated(object? sender, InputModeItemEventArgs<IBend> args) {
    Log("CreateBendInputMode Bend Created");
  }

  #endregion

  #region ContextMenuInputMode Events

  private void ContextMenuInputModeOnPopulateMenu(object? sender, PopulateMenuEventArgs args) {
    Log("ContextMenuInputMode Populate Menu");
  }

  #endregion

  #region TextEditorInputMode Events

  private void TextEditorInputModeOnEditingCanceled(object? sender, EventArgs args) {
    Log("TextEditorInputMode Editing Canceled");
  }

  private void TextEditorInputModeOnEditingStarted(object? sender, EventArgs args) {
    Log("TextEditorInputMode Editing Started");
  }

  private void TextEditorInputModeOnTextEdited(object? sender, EventArgs args) {
    Log("TextEditorInputMode Text Edited");
  }

  #endregion

  #region ClickInputMode Events

  private void ClickInputModeOnClicked(object? sender, ClickEventArgs args) {
    Log($"ClickInputMode Clicked (buttons: {args.PointerButtons.ToString()}, clicks: {args.ClickCount})");
  }

  #endregion

  #region NavigationInputMode Events

  private void NavigationInputModeOnGroupCollapsed(object? source, InputModeItemEventArgs<INode> args) {
    Log("NavigationInputMode Group Collapsed: " + args.Item, "GroupCollapsed");
  }

  private void NavigationInputModeOnGroupCollapsing(object? source, InputModeItemEventArgs<INode> args) {
    Log("NavigationInputMode Group Collapsing: " + args.Item, "Group Collapsing");
  }

  private void NavigationInputModeOnGroupEntered(object? source, InputModeItemEventArgs<INode> args) {
    Log("NavigationInputMode Group Entered: " + args.Item, "Group Entered");
  }

  private void NavigationInputModeOnGroupEntering(object? source, InputModeItemEventArgs<INode> args) {
    Log("NavigationInputMode Group Entering: " + args.Item, "Group Entering");
  }

  private void NavigationInputModeOnGroupExited(object? source, InputModeItemEventArgs<INode> args) {
    Log("NavigationInputMode Group Exited: " + args.Item, "Group Exited");
  }

  private void NavigationInputModeOnGroupExiting(object? source, InputModeItemEventArgs<INode> args) {
    Log("NavigationInputMode Group Exiting: " + args.Item, "Group Exiting");
  }

  private void NavigationInputModeOnGroupExpanded(object? source, InputModeItemEventArgs<INode> args) {
    Log("NavigationInputMode Group Expanded: " + args.Item, "Group Expanded");
  }

  private void NavigationInputModeOnGroupExpanding(object? source, InputModeItemEventArgs<INode> args) {
    Log("NavigationInputMode Group Expanding: " + args.Item, "Group Expanding");
  }

  #endregion

  #region CreateEdgeInputMode Events

  private void CreateEdgeInputModeOnEdgeCreated(object? sender, InputModeItemEventArgs<IEdge> args) {
    Log("CreateEdgeInputMode Edge Created");
  }

  private void CreateEdgeInputModeOnEdgeCreationStarted(object? sender, InputModeItemEventArgs<IEdge> args) {
    Log("CreateEdgeInputMode Edge Creation Started");
  }

  private void CreateEdgeInputModeOnGestureCanceled(object? sender, InputModeEventArgs args) {
    Log("CreateEdgeInputMode Gesture Canceled");
  }

  private void CreateEdgeInputModeOnGestureCanceling(object? sender, InputModeEventArgs args) {
    Log("CreateEdgeInputMode Gesture Canceling");
  }

  private void CreateEdgeInputModeOnGestureFinished(object? sender, InputModeEventArgs args) {
    Log("CreateEdgeInputMode Gesture Finished");
  }

  private void CreateEdgeInputModeOnGestureFinishing(object? sender, InputModeEventArgs args) {
    Log("CreateEdgeInputMode Gesture Finishing");
  }

  private void CreateEdgeInputModeOnGestureStarted(object? sender, InputModeEventArgs args) {
    Log("CreateEdgeInputMode Gesture Started");
  }

  private void CreateEdgeInputModeOnGestureStarting(object? sender, InputModeEventArgs args) {
    Log("CreateEdgeInputMode Gesture Starting");
  }

  private void CreateEdgeInputModeOnEdgeDirectionReversed(object? sender, InputModeEventArgs args) {
    Log("CreateEdgeInputMode Edge Direction Reversed");
  }

  private void CreateEdgeInputModeOnMoved(object? sender, InputModeEventArgs args) {
    Log("CreateEdgeInputMode Moved");
  }

  private void CreateEdgeInputModeOnMoving(object? sender, InputModeEventArgs args) {
    Log("CreateEdgeInputMode Moving");
  }

  private void CreateEdgeInputModeOnPortAdded(object? source, InputModeItemEventArgs<IPort> args) {
    Log("CreateEdgeInputMode Port Added");
  }

  private void CreateEdgeInputModeOnStartPortCandidateChanged(
      object? sender,
      InputModeItemEventArgs<IPortCandidate> args) {
    Log("CreateEdgeInputMode Start Port Candidate Changed");
  }

  private void CreateEdgeInputModeOnEndPortCandidateChanged(
      object? sender,
      InputModeItemEventArgs<IPortCandidate> args) {
    Log("CreateEdgeInputMode End Port Candidate Changed");
  }

  #endregion

  #region Selection Events

  private void SelectionOnItemAdded(object? source, ItemEventArgs<IModelItem> args) {
    Log("GraphControl Item Selected: " + args.Item, "ItemSelected");
  }

  private void SelectionOnItemRemoved(object? source, ItemEventArgs<IModelItem> args) {
    Log("GraphControl Item Deselected: " + args.Item, "ItemDeselected");
  }

  #endregion

  #region Logging

  private readonly System.Collections.ObjectModel.ObservableCollection<ILogEntry> messages = new();

  private void Log(string message, string? type = null) {
    type ??= message;

    var msg = new Message { Text = message, TimeStamp = DateTime.Now, Type = type };

    messages.Insert(0, msg);

    if (groupEvents?.IsChecked == true) {
      MergeEvents();
    }
  }

  private void MergeEvents() {
    MergeWithLatestGroup();
    CreateNewGroup();
  }

  private void MergeWithLatestGroup() {
    var latestGroup = messages.FirstOrDefault(m => m is MessageGroup) as MessageGroup;
    if (latestGroup == null) {
      return;
    }

    var precedingEvents = messages.TakeWhile(m => m is Message).Cast<Message>().ToList();
    var groupCount = latestGroup.RepeatedMessages.Count;
    if (precedingEvents.Count < groupCount) {
      return;
    }

    var precedingTypes = precedingEvents.Select(m => m.Type);
    var groupTypes = latestGroup.RepeatedMessages.Select(m => m.Type);

    if (groupTypes.SequenceEqual(precedingTypes)) {
      latestGroup.RepeatedMessages.Clear();

      foreach (var m in precedingEvents) {
        latestGroup.RepeatedMessages.Add(m);
      }

      latestGroup.RepeatCount++;

      for (var i = messages.IndexOf(latestGroup) - 1; i >= 0; i--) {
        messages.RemoveAt(i);
      }
    }
  }

  private void CreateNewGroup() {
    var ungroupedEvents = messages.TakeWhile(m => m is Message).Cast<Message>().ToList();

    for (var start = ungroupedEvents.Count - 1; start >= 1; start--) {
      for (var length = 1; start - (2 * length) + 1 >= 0; length++) {
        var types = ungroupedEvents.GetRange(start - length + 1, length).Select(m => m.Type);
        var preceding = ungroupedEvents.GetRange(start - (2 * length) + 1, length);
        var precedingTypes = preceding.Select(m => m.Type);

        if (types.SequenceEqual(precedingTypes)) {
          var group = new MessageGroup { RepeatCount = 2 };

          foreach (var m in preceding) {
            group.RepeatedMessages.Add(m);
          }

          messages.Insert(start + 1, group);

          for (var i = start; i >= start - (2 * length) + 1; i--) {
            messages.RemoveAt(i);
          }

          return;
        }
      }
    }
  }

  private void ClearLog() {
    messages.Clear();
  }

  #endregion

  #region Logging classes

  public interface ILogEntry { }

  public sealed class Message : ILogEntry
  {
    public DateTime TimeStamp { get; init; }

    public string Text { get; init; } = string.Empty;

    public string Type { get; init; } = string.Empty;
  }

  public sealed class MessageGroup : ILogEntry, INotifyPropertyChanged
  {
    public MessageGroup() {
      RepeatedMessages.ItemAdded += (_, _) => OnPropertyChanged(nameof(RepeatedMessages));
      RepeatedMessages.ItemRemoved += (_, _) => OnPropertyChanged(nameof(RepeatedMessages));
    }

    public ObservableCollection<Message> RepeatedMessages { get; } = [];

    public int RepeatCount {
      get;
      set {
        if (field == value) {
          return;
        }

        field = value;
        OnPropertyChanged(nameof(RepeatCount));
      }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName) {
      PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
  }

  #endregion
}

public sealed class NodeData
{
  public int ID { get; init; }

  public int? ParentId { get; init; }

  public string? Label { get; init; }

  public bool IsGroup { get; init; }
}

public sealed class EdgeData
{
  public int Id { get; init; }

  public int Source { get; init; }

  public int Target { get; init; }

  public string? Label { get; init; }
}
