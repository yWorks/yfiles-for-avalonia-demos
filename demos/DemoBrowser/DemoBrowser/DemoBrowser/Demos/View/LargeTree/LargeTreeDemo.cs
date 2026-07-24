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
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using yWorks.Controls;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.Layout;
using yWorks.Layout.Tree;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.View.LargeTree;

[ObservableObject]
public partial class LargeTreeDemo : DemoAppDemoBase
{
  /// <summary>
  /// Configures the maximum graph size reachable with layer additions.
  /// </summary>
  private const int MaxGraphSize = 10_000;

  [ObservableProperty]
  [NotifyPropertyChangedFor(nameof(CanRemoveLayer))]
  private int currentLayers;

  [ObservableProperty]
  private int childCount;

  public bool CanRemoveLayer => !UiDisabled && CurrentLayers > 0;

  public bool CanAddLayer => !UiDisabled &&
    MaxGraphSize >=
      graphControl.Graph.Nodes.Count +
      graphControl.Graph.Nodes.Count(node => graphControl.Graph.OutDegree(node) == 0) * ChildCount;

  private readonly RelayCommand AddLayerCommand;
  private readonly RelayCommand RemoveLayerCommand;

  [ObservableProperty]
  [NotifyPropertyChangedFor(nameof(CanRemoveLayer))]
  [NotifyPropertyChangedFor(nameof(CanAddLayer))]
  private bool uiDisabled;

  public string GraphInfoString => $"{graph.Nodes.Count} nodes, {graph.Edges.Count} edges";

  private readonly IReadOnlyList<ShapeNodeStyle> nodeStyles = [
      new() { Shape = ShapeNodeShape.Ellipse, Brush = Brush.Parse("#242265") },
      new() { Shape = ShapeNodeShape.Ellipse, Brush = Brush.Parse("#01baff") },
      new() { Shape = ShapeNodeShape.Ellipse, Brush = Brush.Parse("#f26419") },
      new() { Shape = ShapeNodeShape.Ellipse, Brush = Brush.Parse("#fdca40") }
    ];

  private readonly PolylineEdgeStyle edgeStyle = new() { TargetArrow = new Arrow(ArrowType.Triangle, Colors.Black) };

  public LargeTreeDemo() {
    AddLayerCommand = new(AddLayer);
    RemoveLayerCommand = new(RemoveLayer);
  }

  protected override async Task OnRunAsync() {
    CurrentLayers = 3;
    ChildCount = 3;
    InitializeInputElements();
    await CreateGraph(graphControl, CurrentLayers);
  }

  private void InitializeInputElements() {
    var element = (Panel) Toolbar.Container;
    element.Children.Add(new TextBlock {
      Classes = { "menu-label" },
      Text = "Layers: ",
      [ToolTip.TipProperty] = "Layers in the graph"
    });
    element.Children.Add(new Button {
      Classes = { "menu-button" },
      Content = "\u2212",
      Command = RemoveLayerCommand,
      [ToolTip.TipProperty] = "Remove Layer",
      [!InputElement.IsEnabledProperty] = CompiledBinding.Create<LargeTreeDemo, bool>(x => x.CanRemoveLayer, this)
    });
    element.Children.Add(new TextBlock {
      Classes = { "menu-label" },
      [!TextBlock.TextProperty] = CompiledBinding.Create<LargeTreeDemo, int>(x => x.CurrentLayers, this)
    });
    element.Children.Add(new Button {
      Classes = { "menu-button" },
      Content = "+",
      Command = AddLayerCommand,
      [ToolTip.TipProperty] = "Add Layer",
      [!InputElement.IsEnabledProperty] = CompiledBinding.Create<LargeTreeDemo, bool>(x => x.CanAddLayer, this)
    });
    element.Children.Add(new Separator());
    element.Children.Add(new TextBlock {
      Classes = { "menu-label" },
      Text = "Child count:"
    });
    element.Children.Add(new Slider {
      Classes = { "menu-slider", "slim" },
      [!RangeBase.ValueProperty] = CompiledBinding.Create<LargeTreeDemo, int>(x => x.ChildCount, this),
      Minimum = 1,
      Maximum = 5,
      SmallChange = 1,
      [ToolTip.TipProperty] = "Child count",
      [!InputElement.IsEnabledProperty] = CompiledBinding.Create<LargeTreeDemo, bool>(x => !x.UiDisabled, this)
    });
    element.Children.Add(new TextBlock {
      Classes = { "menu-label" },
      [!TextBlock.TextProperty] = CompiledBinding.Create<LargeTreeDemo, int>(x => x.ChildCount, this)
    });
    element.Children.Add(new Separator());
    element.Children.Add(new TextBlock {
      Classes = { "menu-label" },
      [!TextBlock.TextProperty] = CompiledBinding.Create<LargeTreeDemo, string>(x => x.GraphInfoString, this)
    });
  }

  private async Task CreateGraph(GraphControl graphControl, int layers) {
    UiDisabled = true;

    var graph = graphControl.Graph;
    var queue = new Queue<INode>();
    var rootNode = CreateTreeNode(graph, 0, queue, default);
    graph.SetNodeLayout(rootNode, RectD.FromCenter(graphControl.Viewport.GetCenter(), rootNode.Layout.GetSize()));
    graph.SetStyle(rootNode, nodeStyles[0]);

    ExtendTree(graphControl, layers, ChildCount, queue);
    graph.Tag = new GraphInfo(layers);
    await RunExtendLayout(graphControl);

    UiDisabled = false;
  }

  private async void AddLayer() {
    CurrentLayers++;
    var graph = graphControl.Graph;
    var graphInfo = (GraphInfo) graph.Tag!;

    UiDisabled = true;

    var queue = new Queue<INode>(graph.Nodes.Where(node => (node.Tag as NodeInfo)?.Layer == graphInfo.MaxLayer));
    ExtendTree(graphControl, CurrentLayers, ChildCount, queue);
    graph.Tag = new GraphInfo(CurrentLayers);

    await RunExtendLayout(graphControl);

    UiDisabled = false;
  }

  private void ExtendTree(GraphControl graphControl, int maxLayer, int childCount, Queue<INode> queue) {
    var graph = graphControl.Graph;

    while (queue.Peek() is { Tag: NodeInfo { Layer: var layer } } && layer < maxLayer) {
      var source = queue.Dequeue();
      var newLayer = layer + 1;
      for (var i = 0; i < childCount; i++) {
        var newNode = CreateTreeNode(graph, newLayer, queue, source.Layout.GetCenter());
        graph.SetStyle(newNode, nodeStyles[newLayer % nodeStyles.Count]);
        var edge = graph.CreateEdge(source, newNode);
        graph.SetStyle(edge, edgeStyle);
      }
    }
    OnPropertyChanged(nameof(GraphInfoString));
  }

  private static INode CreateTreeNode(IGraph graph, int layer, Queue<INode> queue, PointD center) {
    var node = graph.CreateNode(center, tag: new NodeInfo(layer));
    queue.Enqueue(node);
    return node;
  }

  private static Task RunExtendLayout(GraphControl graphControl) {
    var coreLayout = new RadialTreeLayout();
    if (ShouldReduceEdgeLength(graphControl.Graph)) {
      coreLayout.MinimumEdgeLength = 0;
    }
    var fixedNodeData = new LayoutAnchoringStageData<INode, IEdge, ILabel, ILabel> {
      NodeAnchoringPolicies = {
        MapperFunction = node => graphControl.Graph.InDegree(node) == 0 ? LayoutAnchoringPolicy.Center : LayoutAnchoringPolicy.None
      }
    };
    var layout = new LayoutAnchoringStage(coreLayout);
    return ApplyLayout(graphControl, layout, fixedNodeData);
  }

  private async void RemoveLayer() {
    CurrentLayers--;
    var graph = graphControl.Graph;

    UiDisabled = true;

    var removeNodes = graph.Nodes.Where(node => node.Tag is null || node.Tag is NodeInfo { Layer: var layer } && layer > CurrentLayers).ToList();
    await ReduceTree(graphControl, removeNodes);
    graph.Tag = new GraphInfo(CurrentLayers);

    UiDisabled = false;
  }

  private async Task ReduceTree(GraphControl graphControl, List<INode> removeNodes) {
    var graph = graphControl.Graph;

    var barycenterData = new PlaceNodesAtBarycenterStageData<INode, IEdge, ILabel, ILabel> {
      AffectedNodes = { Items = removeNodes }
    };
    var subgraphData = new SubgraphLayoutStageData<INode, IEdge, ILabel, ILabel> {
      SubgraphNodes = { Predicate = node => !removeNodes.Contains(node) },
    };

    var barycenterStage = new PlaceNodesAtBarycenterStage();
    var radialTreeLayout = new RadialTreeLayout();
    var subgraphLayout = radialTreeLayout.LayoutStages.Get<SubgraphLayoutStage>()!;
    subgraphLayout.Enabled = true;

    if (ShouldReduceEdgeLength(graphControl.Graph)) {
      radialTreeLayout.MinimumEdgeLength = 0;
    }

    await ApplyLayout(graphControl, new SequentialLayout(radialTreeLayout, barycenterStage), barycenterData.CombineWith(subgraphData));

    foreach (var node in removeNodes) {
      graph.Remove(node);
    }

    OnPropertyChanged(nameof(GraphInfoString));
  }

  private static bool ShouldReduceEdgeLength(IGraph graph) => graph.Nodes.Count > 1_000;

  private static Task ApplyLayout(GraphControl graphControl, ILayoutAlgorithm layout, LayoutData<INode, IEdge, ILabel, ILabel> layoutData) =>
    new LayoutExecutor(graphControl, layout) {
      LayoutData = layoutData,
      AnimationDuration = TimeSpan.FromSeconds(1),
      AllowUserInteraction = false,
      AnimateViewport = true,
      TargetBoundsPadding = new(100)
    }.Start();

  private sealed record GraphInfo(int MaxLayer);

  private sealed record NodeInfo(int Layer);
}
