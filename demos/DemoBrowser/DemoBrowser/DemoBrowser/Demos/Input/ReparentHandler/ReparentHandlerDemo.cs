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
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReparentHandler;

[Demo("Reparent Handler", "Demos/Input")]
public class ReparentHandlerDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphEditorInputMode {
        ReparentNodeHandler = new ConstraintReparentNodeHandler(),
        AllowCreateEdge = false,
        AllowCreateNode = false,
        AllowGroupSelection = false,
        AllowClipboardOperations = false
    };

    CreateSampleGraph(graph);
    graph.SetUndoEngineEnabled(true);

    await graphControl.FitGraphBounds();
  }

  private static void CreateSampleGraph(IGraph graph) {
    var group1 = CreateGroupNode(graph, 100, 100, Themes.PaletteLightblue, "blue", "Only Blue Children");
    var group2 = CreateGroupNode(graph, 160, 130, Themes.PaletteLightblue, "blue", "Only Blue Children");
    var greenGroup = CreateGroupNode(graph, 100, 350, Themes.PaletteGreen, "green", "Only Green Children");
    CreateGroupNode(graph, 400, 350, Themes.PaletteGreen, "green", "Only Green Children");

    var blueNode = graph.CreateNode(new RectD(110, 130, 30, 30),
        DemoStyles.CreateDemoNodeStyle(Themes.PaletteLightblue), "blue");
    var greenNode = graph.CreateNode(new RectD(130, 380, 30, 30), DemoStyles.CreateDemoNodeStyle(Themes.PaletteGreen),
        "green");
    graph.CreateNode(new RectD(400, 100, 30, 30), DemoStyles.CreateDemoNodeStyle(Themes.PaletteRed), "red");
    graph.CreateNode(new RectD(500, 100, 30, 30), DemoStyles.CreateDemoNodeStyle(Themes.PaletteGreen), "green");
    graph.CreateNode(new RectD(400, 200, 30, 30), DemoStyles.CreateDemoNodeStyle(Themes.PaletteLightblue), "blue");
    graph.CreateNode(new RectD(500, 200, 30, 30), DemoStyles.CreateDemoNodeStyle(Themes.PaletteRed), "red");

    // Set parent-child relationships
    graph.SetParent(blueNode, group1);
    graph.SetParent(group2, group1);
    graph.SetParent(greenNode, greenGroup);

    // Ensure the outer blue group completely contains its inner group
    graph.SetNodeLayout(group1, new RectD(100, 100, 200, 150));
  }

  private static INode CreateGroupNode(
      IGraph graph,
      double x,
      double y,
      Palette palette,
      string tag,
      string labelText) {
    var groupStyle = DemoStyles.CreateDemoGroupStyle(palette);
    var groupNode = graph.CreateGroupNode(parent : null, new RectD(x, y, 130, 100), groupStyle, tag);
    graph.AddLabel(groupNode, labelText, style : DemoStyles.CreateDemoGroupLabelStyle(palette));
    return groupNode;
  }
}
