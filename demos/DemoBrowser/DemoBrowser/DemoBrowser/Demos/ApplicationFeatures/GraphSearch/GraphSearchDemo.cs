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
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.TextInput;
using Avalonia.Layout;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Layout.Radial;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.ApplicationFeatures.GraphSearch;

[Demo("Graph Search", "Demos/ApplicationFeatures")]
public class GraphSearchDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    InitializeGraph(graphControl.Graph);
    InitSearchHighlightingStyle(graphControl.Graph);

    // Set viewer input mode
    graphControl.InputMode = new GraphViewerInputMode();

    // Build the sample hobby/interest graph
    BuildSampleGraph(graphControl.Graph);

    // Apply radial layout and fit
    graphControl.Graph.ApplyLayout(new RadialLayout());
    await graphControl.FitGraphBounds();

    // Add a search label and text box to the toolbar
    if (Toolbar.Container is Panel toolbarPanel) {
      var searchLabel = new TextBlock {
          Text = "Search:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0)
      };
      var searchBox = new TextBox {
          PlaceholderText = "Enter search term...",
          Width = 180,
          VerticalAlignment = VerticalAlignment.Center,
          Margin = new Thickness(4, 0),
          [TextInputOptions.ReturnKeyTypeProperty] = TextInputReturnKeyType.Search
      };
      searchBox.TextChanged += (_, __) => UpdateSearch(searchBox.Text ?? string.Empty);
      toolbarPanel.Children.Add(searchLabel);
      toolbarPanel.Children.Add(searchBox);
    }
  }

  private void InitializeGraph(IGraph graph) {
    DemoStyles.InitDemoStyles(graph);
    graph.NodeDefaults.Size = new SizeD(80, 40);
    graph.NodeDefaults.Labels.LayoutParameter = InteriorNodeLabelModel.Center;
  }

  private void InitSearchHighlightingStyle(IGraph graph) {
    var highlightColor = Color.Parse("#0B7189");
    var searchHighlightStyle = new NodeStyleIndicatorRenderer {
        NodeStyle = new ShapeNodeStyle {
            Shape = ShapeNodeShape.RoundRectangle,
            Pen = new Pen(new SolidColorBrush(highlightColor), 3).ToImmutable(),
            Brush = null
        },
        Margins = new InsetsD(7)
    };
    graph.GetDecorator().Nodes.HighlightRenderer.AddConstant(searchHighlightStyle);
  }

  private static void BuildSampleGraph(IGraph graph) {
    // Create a hobby/interest network with labeled nodes
    var hobbies = graph.CreateNode();
    graph.AddLabel(hobbies, "Hobbies");

    var sports = graph.CreateNode();
    graph.AddLabel(sports, "Sports");
    var music = graph.CreateNode();
    graph.AddLabel(music, "Music");
    var art = graph.CreateNode();
    graph.AddLabel(art, "Art");
    var technology = graph.CreateNode();
    graph.AddLabel(technology, "Technology");
    var cooking = graph.CreateNode();
    graph.AddLabel(cooking, "Cooking");
    var reading = graph.CreateNode();
    graph.AddLabel(reading, "Reading");

    var football = graph.CreateNode();
    graph.AddLabel(football, "Football");
    var tennis = graph.CreateNode();
    graph.AddLabel(tennis, "Tennis");
    var swimming = graph.CreateNode();
    graph.AddLabel(swimming, "Swimming");

    var guitar = graph.CreateNode();
    graph.AddLabel(guitar, "Guitar");
    var piano = graph.CreateNode();
    graph.AddLabel(piano, "Piano");

    var painting = graph.CreateNode();
    graph.AddLabel(painting, "Painting");
    var sculpture = graph.CreateNode();
    graph.AddLabel(sculpture, "Sculpture");

    var programming = graph.CreateNode();
    graph.AddLabel(programming, "Programming");
    var gaming = graph.CreateNode();
    graph.AddLabel(gaming, "Gaming");

    // Edges from Hobbies root
    graph.CreateEdge(hobbies, sports);
    graph.CreateEdge(hobbies, music);
    graph.CreateEdge(hobbies, art);
    graph.CreateEdge(hobbies, technology);
    graph.CreateEdge(hobbies, cooking);
    graph.CreateEdge(hobbies, reading);

    // Sports sub-nodes
    graph.CreateEdge(sports, football);
    graph.CreateEdge(sports, tennis);
    graph.CreateEdge(sports, swimming);

    // Music sub-nodes
    graph.CreateEdge(music, guitar);
    graph.CreateEdge(music, piano);

    // Art sub-nodes
    graph.CreateEdge(art, painting);
    graph.CreateEdge(art, sculpture);

    // Technology sub-nodes
    graph.CreateEdge(technology, programming);
    graph.CreateEdge(technology, gaming);
  }

  private void UpdateSearch(string searchText) {
    graphControl.Highlights.Clear();
    var trimmed = searchText.Trim();
    if (trimmed.Length == 0) {
      return;
    }
    var lower = trimmed.ToLowerInvariant();
    foreach (var node in graphControl.Graph.Nodes) {
      if (node.Labels.Any(label => label.Text.ToLowerInvariant().Contains(lower))) {
        graphControl.Highlights.Add(node);
      }
    }
  }
}
