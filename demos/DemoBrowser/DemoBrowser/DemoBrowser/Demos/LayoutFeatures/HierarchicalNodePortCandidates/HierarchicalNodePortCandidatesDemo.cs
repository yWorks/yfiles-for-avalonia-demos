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
using System.Threading.Tasks;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Layout;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalNodePortCandidates;

[Demo("Hierarchical Node Port Candidates", "Demos/Layout Features")]
public class HierarchicalNodePortCandidatesDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    Toolbar.AddToggleButton("Use Node Port Candidates", async pressed => await ApplyLayout(pressed, true), true);

    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    BuildGraph();

    await ApplyLayout(true, false);
  }

  private async Task ApplyLayout(bool usePortCandidates, bool animated) {
    if (animated) {
      await graphControl.ApplyLayoutAnimated(
          CreateLayoutAlgorithm(),
          TimeSpan.FromMilliseconds(500),
          usePortCandidates ? CreateLayoutData() : null);
    } else {
      graphControl.Graph.ApplyLayout(CreateLayoutAlgorithm(), usePortCandidates ? CreateLayoutData() : null);
      await graphControl.FitGraphBounds();
    }
  }

  private ILayoutAlgorithm CreateLayoutAlgorithm() {
    return new HierarchicalLayout();
  }

  private LayoutData<INode, IEdge, ILabel, ILabel> CreateLayoutData() {
    // Add a free port candidate for each side of the node
    var nodePortCandidates = new NodePortCandidates();
    nodePortCandidates.AddFreeCandidate(PortSides.Top);
    nodePortCandidates.AddFreeCandidate(PortSides.Bottom);
    nodePortCandidates.AddFreeCandidate(PortSides.Right);
    nodePortCandidates.AddFreeCandidate(PortSides.Left);

    // Only use the candidate set for the terminal node
    return new HierarchicalLayoutData<INode, IEdge, IModelItem, ILabel, ILabel> {
        Ports = {
            NodePortCandidates = {
                MapperFunction = node => (string?) node.Tag == "terminal" ? nodePortCandidates : null
            }
        }
    };
  }

  private void BuildGraph() {
    var nodes = new INode[6];

    for (var i = 0; i < 5; i++) {
      nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30));
      graph.AddLabel(nodes[i], i.ToString());
    }

    // Node 5 is the "terminal" node — all edges converge on it
    var terminalStyle = DemoStyles.CreateDemoNodeStyle(Themes.PaletteBlue);
    nodes[5] = graph.CreateNode(new RectD(0, 0, 30, 30), terminalStyle, "terminal");
    graph.AddLabel(nodes[5], "5", style: DemoStyles.CreateDemoNodeLabelStyle(Themes.PaletteBlue));

    graph.CreateEdge(nodes[0], nodes[1]);
    graph.CreateEdge(nodes[0], nodes[2]);
    graph.CreateEdge(nodes[0], nodes[3]);
    graph.CreateEdge(nodes[0], nodes[4]);
    graph.CreateEdge(nodes[1], nodes[5]);
    graph.CreateEdge(nodes[2], nodes[5]);
    graph.CreateEdge(nodes[3], nodes[5]);
    graph.CreateEdge(nodes[4], nodes[5]);
  }
}
