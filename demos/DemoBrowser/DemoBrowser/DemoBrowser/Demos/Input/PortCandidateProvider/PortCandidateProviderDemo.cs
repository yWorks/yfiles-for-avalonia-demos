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
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.PortLocationModels;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.PortCandidateProvider;

[Demo("Port Candidate Provider", "Demos/Input")]
public class PortCandidateProviderDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;

    // Disable automatic cleanup of unconnected ports since some nodes have a predefined set of ports
    graph.NodeDefaults.Ports.AutoCleanUp = false;
    graph.NodeDefaults.Ports.Style = new ShapePortStyle { Shape = ShapeNodeShape.Ellipse };

    // Initialize basic demo styles
    DemoStyles.InitDemoStyles(graph);

    // Configure the input mode
    graphControl.InputMode = new GraphEditorInputMode {
        AllowCreateNode = false,
        AllowClipboardOperations = false,
        CreateEdgeInputMode = { UseHitItemsCandidatesOnly = true },
        SelectableItems = GraphItemTypes.All & ~GraphItemTypes.Port
    };

    // Register custom port candidate providers via the node decorator
    RegisterPortCandidateProvider(graph);

    // Crop the edge path at the port location rather than at the node bounds
    graph.GetDecorator().Ports.EdgePathCropper.AddConstant(
        new EdgePathCropper { CropAtPort = true, ExtraCropLength = 3 });

    // Draw edges on top of nodes
    graphControl.GraphModelManager.EdgeGroup.ToFront();
    graphControl.GraphModelManager.HierarchicalNestingPolicy = HierarchicalNestingPolicy.Nodes;

    CreateSampleGraph(graphControl);
    await graphControl.FitGraphBounds();

    graph.SetUndoEngineEnabled(true);
  }

  /// <summary>
  ///   Registers a factory that provides a custom <see cref="IPortCandidateProvider"/>
  ///   for each node based on the node's string tag.
  /// </summary>
  private static void RegisterPortCandidateProvider(IGraph graph) {
    graph.GetDecorator().Nodes.PortCandidateProvider.AddFactory(node => {
      return (node.Tag as string) switch {
          "red" => new RedPortCandidateProvider(node),
          "blue" => new BluePortCandidateProvider(node),
          "green" => new GreenPortCandidateProvider(node),
          "orange" => new OrangePortCandidateProvider(node),
          "purple" => new PurplePortCandidateProvider(node),
          _ => null
      };
    });
  }

  /// <summary>
  ///   Creates the sample graph used by this demo.
  /// </summary>
  private static void CreateSampleGraph(GraphControl graphControl) {
    var graph = graphControl.Graph;

    CreateNode(graph, 100, 100, 80, 30, Themes.PaletteRed, "red", "No Edge");
    CreateNode(graph, 350, 200, 80, 30, Themes.PaletteRed, "red", "No Edge");
    CreateNode(graph, 350, 100, 80, 30, Themes.PaletteGreen, "green", "Green Only");
    CreateNode(graph, 100, 200, 80, 30, Themes.PaletteGreen, "green", "Green Only");

    // Purple octagon node — dynamic ports on the shape boundary
    var purpleNode = graph.CreateNode(new RectD(350, 470, 110, 110),
        new ShapeNodeStyle {
            Shape = ShapeNodeShape.Octagon,
            Brush = Themes.PalettePurple.Fill,
            Pen = new Pen(Themes.PalettePurple.Stroke, 1.5).ToImmutable()
        }, "purple");
    graph.AddLabel(purpleNode, "Dynamic Ports on\nShape Boundary",
        style : DemoStyles.CreateDemoNodeLabelStyle(Themes.PalettePurple));

    // Blue node with one pre-created port at the center
    var blue1 = CreateNode(graph, 100, 300, 80, 30, Themes.PaletteLightblue, "blue", "One   Port");
    graph.AddPort(blue1, FreeNodePortLocationModel.Center);

    // Blue node with many pre-created ports derived from shape geometry
    var blue2 = CreateNode(graph, 350, 300, 100, 100, Themes.PaletteLightblue, "blue", "Many Ports");
    var pcp = PortCandidateProviders.FromShapeGeometry(blue2, 0.0, 0.25, 0.5, 0.75);
    var ctx = graphControl.InputModeContext;
    foreach (var candidate in pcp.GetSourcePortCandidates(ctx)) {
      if (candidate.Validity != PortCandidateValidity.Dynamic) {
        candidate.CreatePort(ctx);
      }
    }

    // Orange node — dynamic ports anywhere inside the node
    CreateNode(graph, 100, 400, 100, 100, Themes.PaletteOrange, "orange", "Dynamic Ports");
  }

  /// <summary>
  ///   Creates a node with a given style (derived from a palette) and a label.
  /// </summary>
  private static INode CreateNode(
      IGraph graph,
      double x,
      double y,
      double w,
      double h,
      Palette palette,
      string tag,
      string labelText) {
    var node = graph.CreateNode(new RectD(x, y, w, h), DemoStyles.CreateDemoNodeStyle(palette), tag);
    graph.AddLabel(node, labelText, style : DemoStyles.CreateDemoNodeLabelStyle(palette));
    return node;
  }
}
