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
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.OffsetWrapperLabelModel;

[Demo("Offset Wrapper Label Model", "Demos/Input")]
public class OffsetWrapperLabelModelDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    // Create two nodes and an arc edge between them
    var node1 = graph.CreateNode(new RectD(0, 0, 100, 100));
    var node2 = graph.CreateNode(new RectD(500, 0, 100, 100));
    var edge = graph.CreateEdge(node1, node2);
    graph.SetStyle(edge, new ArcEdgeStyle { Height = 50 });

    // Add a reference label at the midpoint of the edge
    var innerParameter = new EdgePathLabelModel { AutoRotation = true }.CreateRatioParameter(0.5);
    graph.AddLabel(edge, "Reference", innerParameter);

    // Add offset labels with positive and negative offsets
    graph.AddLabel(edge, "Offset: 25", new OffsetWrapperLabelModel(25).CreateParameter(innerParameter));
    graph.AddLabel(edge, "Offset:-25", new OffsetWrapperLabelModel(-25).CreateParameter(innerParameter));

    graphControl.InputMode = new GraphEditorInputMode();

    await graphControl.FitGraphBounds();
    graph.SetUndoEngineEnabled(true);
  }
}
