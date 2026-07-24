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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.NodeSelectionResizing;

[Demo("Node Selection Resizing", "Demos/Input")]
public class NodeSelectionResizingDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;
    DemoStyles.InitDemoStyles(graph, orthogonalEdgeEditing : true);

    // Set minimum/maximum size constraints for non-group nodes
    var sizeConstraintProvider = new NodeSizeConstraintProvider(new SizeD(10, 10), new SizeD(100, 100));
    graph.GetDecorator().Nodes.SizeConstraintProvider
        .AddConstant(node => !graph.IsGroupNode(node), sizeConstraintProvider);

    // Add the custom input mode for group selection resizing
    var nodeSelectionResizingInputMode = new NodeSelectionResizingInputMode("resize", new InsetsD(10));

    var mode = new GraphEditorInputMode();
    mode.Add(nodeSelectionResizingInputMode);

    graphControl.InputMode = mode;

    CreateSampleGraph(graph);

    await graphControl.FitGraphBounds();
    graph.SetUndoEngineEnabled(true);

    InitializeUI(mode, nodeSelectionResizingInputMode);
  }

  private void CreateSampleGraph(IGraph graph) {
    var defaultSize = graph.NodeDefaults.Size;

    // Top-level nodes
    var n0 = graph.CreateNode(new RectD(-15, -115, defaultSize.Width, defaultSize.Height));
    var n1 = graph.CreateNode(new RectD(-15, -15, defaultSize.Width, defaultSize.Height));
    var n2 = graph.CreateNode(new RectD(-115, 85, defaultSize.Width, defaultSize.Height));
    var n3 = graph.CreateNode(new RectD(-15, 85, defaultSize.Width, defaultSize.Height));
    var n4 = graph.CreateNode(new RectD(85, 85, defaultSize.Width, defaultSize.Height));

    // Group node
    var group = graph.CreateGroupNode(null, new RectD(-130, 165, 260, 200));

    // Child nodes inside group
    var n6 = graph.CreateNode(group, new RectD(-115, 200, defaultSize.Width, defaultSize.Height));
    var n7 = graph.CreateNode(group, new RectD(-15, 200, defaultSize.Width, defaultSize.Height));
    var n8 = graph.CreateNode(group, new RectD(85, 200, defaultSize.Width, defaultSize.Height));
    var n9 = graph.CreateNode(group, new RectD(-115, 300, defaultSize.Width, defaultSize.Height));
    var n10 = graph.CreateNode(group, new RectD(-15, 300, defaultSize.Width, defaultSize.Height));
    var n11 = graph.CreateNode(group, new RectD(85, 300, defaultSize.Width, defaultSize.Height));

    // Edges
    graph.CreateEdge(n6, n9);
    graph.CreateEdge(n7, n10);
    graph.CreateEdge(n8, n11);
    graph.CreateEdge(n0, n1);
    graph.CreateEdge(n1, n2);
    graph.CreateEdge(n1, n3);
    graph.CreateEdge(n1, n4);
    graph.CreateEdge(n3, n6);
    graph.CreateEdge(n3, n7);
    graph.CreateEdge(n3, n8);
    graph.CreateEdge(n0, n11);
  }

  private void InitializeUI(GraphEditorInputMode mode, NodeSelectionResizingInputMode nodeSelectionResizingInputMode) {
    Toolbar.AddToggleButton("Snapping", initialState : false,
        callback : value => mode.SnapContext.Enabled = value);

    Toolbar.AddToggleButton("Orthogonal Edge Editing", initialState : true,
        callback : value => mode.OrthogonalEdgeEditingContext.Enabled = value);

    Toolbar.AddSelect("Resize Mode:", [
        new SelectOption<string>("resize", "Resize Nodes"),
        new SelectOption<string>("scale", "Scale Locations")
    ], value => nodeSelectionResizingInputMode.Mode = value, "resize");
  }
}
