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
using Avalonia.Media;
using yWorks.Controls.Input;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.Folding;

[Demo("Folding", "Demos/ApplicationFeatures")]
public class FoldingDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graphControl.Graph, foldingEnabled: true);

    // Set the group node style on the default graph before building with data
    graphControl.Graph.GroupNodeDefaults.Style = new GroupNodeStyle {
      TabHeight = 20,
      GroupIcon = GroupNodeStyleIconType.ChevronDown,
      FolderIcon = GroupNodeStyleIconType.ChevronUp,
      IconBackgroundShape = GroupNodeStyleIconBackgroundShape.Circle,
      TabBrush = new SolidColorBrush(Color.FromRgb(43, 113, 136)).ToImmutable(),
      ContentAreaBrush = new SolidColorBrush(Color.FromRgb(243, 244, 246)).ToImmutable(),
      IconBackgroundBrush = new SolidColorBrush(Color.FromRgb(163, 198, 207)).ToImmutable(),
      IconForegroundBrush = new SolidColorBrush(Color.FromRgb(163, 198, 207)).ToImmutable()
    };
    graphControl.Graph.GroupNodeDefaults.Labels.LayoutParameter = new GroupNodeLabelModel().CreateTabBackgroundParameter();
    ((LabelStyle) graphControl.Graph.GroupNodeDefaults.Labels.Style).TextBrush = new SolidColorBrush(Color.FromRgb(163, 198, 207)).ToImmutable();

    // Build the graph with sample data before enabling folding
    BuildSampleGraph(graphControl.Graph);

    // Enable folding by wrapping the master graph in a FoldingManager
    var foldingManager = new FoldingManager(graphControl.Graph);
    graphControl.Graph = foldingManager.CreateFoldingView().Graph;

    // Apply hierarchical layout
    graphControl.Graph.ApplyLayout(new HierarchicalLayout { MinimumLayerDistance = 35 });
    await graphControl.FitGraphBounds();

    // Set up editor input mode
    var graphEditorInputMode = new GraphEditorInputMode();
    graphControl.InputMode = graphEditorInputMode;

    // Enable undo only after the initial graph was created and laid out
    // since we don't want to allow undoing that
    foldingManager.MasterGraph.SetUndoEngineEnabled(true);

    // Add toolbar toggle for automatic group node alignment
    Toolbar.AddToggleButton("Automatic Group Node Alignment",
        pressed => {
          graphEditorInputMode.NavigationInputMode.AutoGroupNodeAlignmentPolicy =
              pressed ? NodeAlignmentPolicy.TopRight : NodeAlignmentPolicy.None;
        });
  }

  private static void BuildSampleGraph(IGraph graph) {
    // Create a sample graph with group and child nodes
    var group = graph.CreateGroupNode();
    graph.AddLabel(group, "Group 1");

    var n1 = graph.CreateNode();
    var n2 = graph.CreateNode();
    var n3 = graph.CreateNode();
    graph.SetParent(n3, group);
    var n4 = graph.CreateNode();
    graph.SetParent(n4, group);
    var n5 = graph.CreateNode();
    graph.SetParent(n5, group);

    graph.CreateEdge(n5, n3);
    graph.CreateEdge(n3, n2);
    graph.CreateEdge(n3, n1);
    graph.CreateEdge(n5, n4);
    graph.CreateEdge(n5, n1);
  }
}
