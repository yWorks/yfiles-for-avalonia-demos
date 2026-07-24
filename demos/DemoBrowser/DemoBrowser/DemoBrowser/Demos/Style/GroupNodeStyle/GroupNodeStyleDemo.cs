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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.GroupNodeStyle;

[Demo("Group Node Style", "Demos/Style")]
public class GroupNodeStyleDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    ConfigureFolding(graphControl);
    ConfigureInteraction(graphControl);
    ConfigureDefaultStyles(graphControl.Graph);
    CreateSampleGraph(graphControl.Graph);
    await graphControl.FitGraphBounds();
  }

  /// <summary>
  ///   Enables folding in the given graph control.
  /// </summary>
  private static void ConfigureFolding(GraphControl graphControl) {
    var folderConverter = new FolderNodeConverter();
    folderConverter.FolderNodeDefaults.CopyLabels = true;
    var foldingManager = new FoldingManager(graphControl.Graph) { FolderNodeConverter = folderConverter };
    graphControl.Graph = foldingManager.CreateFoldingView().Graph;
  }

  /// <summary>
  ///   Enables basic user interaction for the given graph control.
  /// </summary>
  private static void ConfigureInteraction(GraphControl graphControl) {
    var editorInputMode = new GraphEditorInputMode {
        AllowCreateNode = false,
        DeletableItems = GraphItemTypes.All & ~GraphItemTypes.Node,
        NavigationInputMode = { AutoGroupNodeAlignmentPolicy = NodeAlignmentPolicy.Center }
    };

    // Double-click on a group or folder node to collapse or expand it,
    // even if the style does not show an expansion state icon.
    editorInputMode.ItemLeftDoubleClicked += (_, evt) => {
      if (evt.Item is INode node) {
        var foldingView = graphControl.Graph.GetFoldingView();
        if (foldingView != null && foldingView.Manager.MasterGraph.IsGroupNode(foldingView.GetMasterItem(node))) {
          if (foldingView.IsExpanded(node)) {
            editorInputMode.NavigationInputMode.CollapseGroup(node);
          } else {
            editorInputMode.NavigationInputMode.ExpandGroup(node);
          }
          editorInputMode.RequeryHandles();
          evt.Handled = true;
        }
      }
    };

    ConfigureToolTips(editorInputMode);
    graphControl.InputMode = editorInputMode;
  }

  /// <summary>
  ///   Configures tooltips that display the style properties of hovered group nodes.
  /// </summary>
  private static void ConfigureToolTips(GraphEditorInputMode inputMode) {
    var toolTipInputMode = inputMode.ToolTipInputMode;
    toolTipInputMode.ToolTipLocationOffset = new PointD(30, 30);
    toolTipInputMode.Delay = TimeSpan.FromMilliseconds(500);
    toolTipInputMode.Duration = TimeSpan.FromSeconds(10);

    inputMode.QueryItemToolTip += (_, e) => {
      if (!e.Handled && e.Item is INode node && node.Style is Graph.Styles.GroupNodeStyle) {
        e.ToolTip = CreateToolTipContent(node);
        e.Handled = true;
      }
    };
  }

  /// <summary>
  ///   Creates an Avalonia control showing the key style properties of the given group node.
  /// </summary>
  private static Control CreateToolTipContent(INode node) {
    var style = (Graph.Styles.GroupNodeStyle) node.Style;

    var container = new StackPanel { Margin = new Thickness(8), Spacing = 2 };
    container.Children.Add(new TextBlock {
        Text = "GroupNodeStyle Properties", FontWeight = FontWeight.Bold, Margin = new Thickness(0, 0, 0, 8)
    });

    AddRow(container, "Folder Icon", style.FolderIcon.ToString());
    AddRow(container, "Group Icon", style.GroupIcon.ToString());
    AddRow(container, "Icon Position", style.IconPosition.ToString());
    AddBrushRow(container, "Tab Fill", style.TabBrush);
    AddBrushRow(container, "Tab Background Fill", style.TabBackgroundBrush);
    AddRow(container, "Tab Position", style.TabPosition.ToString());
    AddRow(container, "Tab Slope", $"{style.TabSlope}");
    AddRow(container, "Tab Width", $"{style.TabWidth}");
    AddRow(container, "Tab Height", $"{style.TabHeight}");
    AddBrushRow(container, "Content Area Fill", style.ContentAreaBrush);
    var insets = style.ContentAreaPadding;
    AddRow(container, "Content Area Insets", $"[{insets.Top} {insets.Right} {insets.Bottom} {insets.Left}]");
    AddRow(container, "Corner Radius", $"{style.CornerRadius}");

    return container;
  }

  private static void AddRow(StackPanel panel, string key, string value) {
    var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
    row.Children.Add(new TextBlock { Text = key + ":", Width = 160, TextAlignment = TextAlignment.Right });
    row.Children.Add(new TextBlock { Text = value });
    panel.Children.Add(row);
  }

  private static void AddBrushRow(StackPanel panel, string key, IBrush? brush) {
    var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
    row.Children.Add(new TextBlock { Text = key + ":", Width = 160, TextAlignment = TextAlignment.Right });
    if (brush != null) {
      row.Children.Add(new Border {
          Background = brush, Width = 80, Height = 16, VerticalAlignment = VerticalAlignment.Center
      });
    } else {
      row.Children.Add(new TextBlock { Text = "null", FontStyle = FontStyle.Italic });
    }
    panel.Children.Add(row);
  }

  /// <summary>
  ///   Configures default styles for child nodes and edges.
  /// </summary>
  private static void ConfigureDefaultStyles(IGraph graph) {
    DemoStyles.InitDemoStyles(graph, nodeTheme : Themes.Palette58, foldingEnabled : true);
  }

  /// <summary>
  ///   Creates a sample graph with group and folder nodes demonstrating various
  ///   tab configuration options of <see cref="GroupNodeStyle"/>.
  /// </summary>
  private static void CreateSampleGraph(IGraph graph) {
    var red = Themes.Palette59;
    var green = Themes.Palette53;
    var blue = Themes.Palette56;
    var orange = Themes.Palette51;
    var gold = Themes.Palette510;
    var gray = Themes.Palette58;
    var lightGreen = Themes.Palette54;
    var purple = Themes.Palette55;

    // Styles with tabs at the top
    Graph.Styles.GroupNodeStyle[] stylesWithTabAtTop = {
        // Red: flat top-leading tab, no folder icon
        new() {
            FolderIcon = GroupNodeStyleIconType.None,
            TabBrush = red.Fill,
            TabBackgroundBrush = red.Fill,
            TabPosition = GroupNodeStyleTabPosition.TopLeading,
            TabWidth = 0.0,
            TabHeight = 24.0,
            Pen = new Pen(red.Stroke, 1).ToImmutable()
        },
        // Green: square icon background, triangle icons, no slope
        new() {
            CornerRadius = 0.0,
            GroupIcon = GroupNodeStyleIconType.TriangleDown,
            FolderIcon = GroupNodeStyleIconType.TriangleUp,
            IconPosition = GroupNodeStyleIconPosition.Leading,
            IconBackgroundShape = GroupNodeStyleIconBackgroundShape.Square,
            IconForegroundBrush = Brushes.White,
            TabBrush = green.Fill,
            TabPosition = GroupNodeStyleTabPosition.TopLeading,
            TabSlope = 0.0,
            Pen = new Pen(green.Stroke, 1).ToImmutable()
        },
        // Blue: sloped tab, chevron icons, shadow
        new() {
            DrawShadow = true,
            GroupIcon = GroupNodeStyleIconType.ChevronDown,
            FolderIcon = GroupNodeStyleIconType.ChevronUp,
            IconForegroundBrush = blue.Stroke,
            IconPosition = GroupNodeStyleIconPosition.Trailing,
            TabPosition = GroupNodeStyleTabPosition.TopLeading,
            TabBrush = blue.Fill,
            TabBackgroundBrush = blue.Stroke,
            TabHeight = 22.0,
            TabSlope = 0.5,
            Pen = new Pen(blue.Stroke, 1).ToImmutable()
        },
        // Orange: rounded corners, circular icon background, shadow
        new() {
            CornerRadius = 8,
            ContentAreaBrush = orange.NodeLabelFill,
            DrawShadow = true,
            GroupIcon = GroupNodeStyleIconType.Minus,
            IconBackgroundBrush = orange.NodeLabelFill,
            IconForegroundBrush = orange.Stroke,
            IconBackgroundShape = GroupNodeStyleIconBackgroundShape.CircleSolid,
            TabBrush = orange.Fill,
            TabHeight = 22.0,
            TabPadding = 8.0,
            Pen = new Pen(orange.Stroke, 1).ToImmutable()
        }
    };

    // Styles with tabs at various other positions
    Graph.Styles.GroupNodeStyle[] stylesWithTabAtMiscPositions = {
        // Gold: transparent content area, default (top) tab position
        new() {
            GroupIcon = GroupNodeStyleIconType.Minus,
            ContentAreaBrush = null,
            HitTransparentContentArea = true,
            IconForegroundBrush = gold.Fill,
            TabBrush = gold.Fill
        },
        // Gray: right-leading tab, triangle icons
        new() {
            CornerRadius = 0.0,
            GroupIcon = GroupNodeStyleIconType.TriangleLeft,
            FolderIcon = GroupNodeStyleIconType.TriangleRight,
            IconPosition = GroupNodeStyleIconPosition.Leading,
            IconBackgroundShape = GroupNodeStyleIconBackgroundShape.Square,
            IconForegroundBrush = Brushes.White,
            TabBrush = gray.Fill,
            TabSlope = 0.0,
            TabPosition = GroupNodeStyleTabPosition.RightLeading,
            Pen = new Pen(gray.Stroke, 1).ToImmutable()
        },
        // Light green: bottom-trailing tab, chevron icons, shadow
        new() {
            DrawShadow = true,
            GroupIcon = GroupNodeStyleIconType.ChevronUp,
            FolderIcon = GroupNodeStyleIconType.ChevronDown,
            IconForegroundBrush = blue.Stroke,
            IconPosition = GroupNodeStyleIconPosition.Leading,
            TabPosition = GroupNodeStyleTabPosition.BottomTrailing,
            TabBrush = lightGreen.Fill,
            TabBackgroundBrush = green.Stroke,
            TabHeight = 22.0,
            TabSlope = 0.5,
            Pen = new Pen(lightGreen.Stroke, 1).ToImmutable()
        },
        // Purple: left tab, circular icon background, shadow
        new() {
            CornerRadius = 8,
            ContentAreaBrush = purple.NodeLabelFill,
            DrawShadow = true,
            GroupIcon = GroupNodeStyleIconType.Minus,
            IconPosition = GroupNodeStyleIconPosition.Leading,
            IconBackgroundBrush = purple.NodeLabelFill,
            IconForegroundBrush = purple.Stroke,
            IconBackgroundShape = GroupNodeStyleIconBackgroundShape.CircleSolid,
            TabPosition = GroupNodeStyleTabPosition.Left,
            TabBrush = purple.Fill,
            TabHeight = 22.0,
            TabPadding = 8.0,
            Pen = new Pen(purple.Stroke, 1).ToImmutable()
        }
    };

    // Label styles matching the group node color schemes (top-tab group)
    Graph.Styles.LabelStyle[] labelStyles = {
        new() {
            VerticalTextAlignment = VerticalAlignment.Top,
            TextWrapping = TextWrapping.Wrap,
            TextBrush = red.NodeLabelFill
        },
        new() {
            VerticalTextAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap, TextBrush = green.Text
        },
        new() {
            TextAlignment = TextAlignment.Center,
            VerticalTextAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            TextBrush = blue.NodeLabelFill
        },
        new() {
            VerticalTextAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            TextBrush = orange.NodeLabelFill
        }
    };

    // Label styles for misc-position tab group
    Graph.Styles.LabelStyle[] labelStylesWithTabAtMiscPositions = {
        new() {
            VerticalTextAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            TextBrush = gold.NodeLabelFill
        },
        new() { VerticalTextAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap },
        new() {
            VerticalTextAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            TextBrush = green.NodeLabelFill
        },
        new() {
            VerticalTextAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            TextBrush = purple.NodeLabelFill
        }
    };

    string[] labelTexts = { "Red", "Green", "Blue", "Orange" };
    string[] labelTextsWithTabAtMiscPositions = { "Gold", "Gray", "Light green", "Purple" };

    CreateGroupAndFolderNodes(graph, stylesWithTabAtTop, labelStyles, labelTexts, 0, 0);
    CreateGroupAndFolderNodes(graph, stylesWithTabAtMiscPositions, labelStylesWithTabAtMiscPositions,
        labelTextsWithTabAtMiscPositions, 0, 425);

    // Create child nodes for expanded group nodes
    var nodes = graph.Nodes.ToArray();
    var p1c1 = CreateChildNode(graph, nodes[1], 20, 52);
    var p1c2 = CreateChildNode(graph, nodes[1], 80, 32);
    var p1c3 = CreateChildNode(graph, nodes[1], 60, 102);
    var p1c4 = CreateChildNode(graph, nodes[1], 140, 102);
    var p2c1 = CreateChildNode(graph, nodes[2], 43, 42);
    var p2c2 = CreateChildNode(graph, nodes[2], 133, 78);
    CreateChildNode(graph, nodes[8], 33, 33);
    var p8c2 = CreateChildNode(graph, nodes[8], 68, 103);
    var p8c3 = CreateChildNode(graph, nodes[8], 103, 33);
    var p9c1 = CreateChildNode(graph, nodes[9], 10, 10);
    var p9c2 = CreateChildNode(graph, nodes[9], 58, 42);
    var p9c3 = CreateChildNode(graph, nodes[9], 96, 94);
    CreateChildNode(graph, nodes[10], 43, 14);
    var pBc1 = CreateChildNode(graph, nodes[11], 34, 34);
    var pBc2 = CreateChildNode(graph, nodes[11], 128, 74);
    var pBc3 = CreateChildNode(graph, nodes[11], 138, 28);
    var pBc4 = CreateChildNode(graph, nodes[11], 50, 88);

    graph.CreateEdge(p1c1, p1c3);
    graph.CreateEdge(p1c3, p1c2);
    graph.CreateEdge(p1c3, p1c4);
    graph.CreateEdge(p2c2, p2c1);
    graph.CreateEdge(p8c2, p8c3);
    graph.CreateEdge(p9c1, p9c2);
    graph.CreateEdge(p9c2, p9c3);
    graph.CreateEdge(pBc1, pBc2);
    graph.CreateEdge(pBc3, pBc4);

    // Create child nodes for collapsed folder nodes
    CreateChildNode(graph, nodes[4], 68, 46);
    CreateChildNode(graph, nodes[4], 147, 82);
    CreateChildNode(graph, nodes[7], 55, 100);
    CreateChildNode(graph, nodes[12], 8, 26);
    CreateChildNode(graph, nodes[12], 87, 62);
    CreateChildNode(graph, nodes[13], 29, 85);
    CreateChildNode(graph, nodes[13], 59, 55);
    CreateChildNode(graph, nodes[13], 89, 25);
    CreateChildNode(graph, nodes[14], 8, 15);
    CreateChildNode(graph, nodes[14], 58, 15);
    CreateChildNode(graph, nodes[14], 108, 15);
    CreateChildNode(graph, nodes[14], 58, 55);
    CreateChildNode(graph, nodes[14], 108, 55);
    CreateChildNode(graph, nodes[14], 158, 55);
    CreateChildNode(graph, nodes[15], 55, 25);
    CreateChildNode(graph, nodes[15], 133, 25);
    CreateChildNode(graph, nodes[15], 55, 95);
    CreateChildNode(graph, nodes[15], 133, 95);
  }

  /// <summary>
  ///   Creates one expanded group node and one collapsed folder node for each of the
  ///   given styles, adding a label to each node.
  /// </summary>
  private static void CreateGroupAndFolderNodes(
      IGraph graph,
      Graph.Styles.GroupNodeStyle[] nodeStyles,
      Graph.Styles.LabelStyle[] labelStyles,
      string[] labelTexts,
      double x0,
      double y0) {
    var tabBackgroundParameter = new GroupNodeLabelModel().CreateTabBackgroundParameter();

    double y = y0;
    const double width = 200;
    const double height = 150;

    for (var j = 0; j < 2; j++) {
      var x = x0;
      var n = nodeStyles.Length;
      for (var i = 0; i < n; i++) {
        var node = graph.CreateGroupNode(null, new RectD(x, y, width, height), nodeStyles[i]);
        graph.AddLabel(node, $"{labelTexts[i]} {j + 1}", tabBackgroundParameter, labelStyles[i]);

        if (j > 0) {
          CollapseLast(graph);
        }

        x += width + 100;
      }
      y += height + 25;
    }
  }

  /// <summary>
  ///   Creates a child node for the given parent group node at the specified offset.
  /// </summary>
  private static INode CreateChildNode(IGraph graph, INode parent, double xOffset, double yOffset) {
    var nl = parent.Layout;
    var node = graph.CreateNode(new RectD(nl.X + xOffset, nl.Y + yOffset, 30, 30));
    graph.SetParent(node, parent);
    return node;
  }

  /// <summary>
  ///   Collapses the last node in the graph's node collection.
  /// </summary>
  private static void CollapseLast(IGraph graph) {
    graph.GetFoldingView()!.Collapse(graph.Nodes.Last());
  }
}
