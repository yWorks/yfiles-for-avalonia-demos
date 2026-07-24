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
using yWorks.Graph.LabelModels;
using yWorks.Layout;
using yWorks.Layout.Labeling;
using yWorks.Layout.Organic;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrganicEdgeLabeling;

[Demo("Organic Edge Labeling", "Demos/Layout Features")]
public class OrganicEdgeLabelingDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    // Use FreeEdgeLabelModel so labels can rotate freely
    graph.EdgeDefaults.Labels.LayoutParameter = new FreeEdgeLabelModel().CreateParameter();

    BuildGraph();

    // Configure the organic layout with integrated edge label placement
    var organicLayout = new OrganicLayout {
        EdgeLabelPlacement = EdgeLabelPlacement.Integrated, DefaultPreferredEdgeLength = 150, Deterministic = true
    };

    // Place label close to the edge's source node
    var closeToSourcePlacement = new EdgeLabelPreferredPlacement {
        PlacementAlongEdge = LabelAlongEdgePlacements.AtSourcePort,
        SideReference = LabelSideReferences.RelativeToEdgeFlow,
        AngleReference = LabelAngleReferences.RelativeToEdgeFlow,
        EdgeSide = LabelEdgeSides.LeftOfEdge,
        DistanceToEdge = 4
    };

    // Place label close to the edge's target node
    var closeToTargetPlacement = new EdgeLabelPreferredPlacement {
        PlacementAlongEdge = LabelAlongEdgePlacements.AtTargetPort,
        SideReference = LabelSideReferences.RelativeToEdgeFlow,
        AngleReference = LabelAngleReferences.RelativeToEdgeFlow,
        EdgeSide = LabelEdgeSides.RightOfEdge,
        DistanceToEdge = 4
    };

    // Default: place label parallel to edge flow
    var defaultPlacement = new EdgeLabelPreferredPlacement {
        SideReference = LabelSideReferences.RelativeToEdgeFlow, AngleReference = LabelAngleReferences.RelativeToEdgeFlow
    };

    var organicLayoutData = new OrganicLayoutData<INode, IEdge, ILabel, ILabel> {
        EdgeLabelPreferredPlacements = {
            MapperFunction = label => {
              return label.Text switch {
                  "Source" or "Parallel Source" => closeToSourcePlacement,
                  "Target" or "Parallel Target" => closeToTargetPlacement,
                  _ => defaultPlacement
              };
            }
        }
    };

    // Labels on self-loops are handled by GenericLabeling
    var labelingData = new GenericLabelingData<INode, IEdge, ILabel, ILabel> {
        // Apply generic labeling only to self-loop labels
        Scope = {
            EdgeLabels = {
                Predicate = label =>
                    label.Owner is IEdge edge && edge.IsSelfLoop()
            }
        },
        NodeMargins = { Constant = new InsetsD(5) }
    };

    // Wrap organic layout with GenericLabeling for self-loops
    var layout = new GenericLabeling {
        CoreLayout = organicLayout, Scope = LabelingScope.EdgeLabels, Deterministic = true
    };

    var layoutData = organicLayoutData.CombineWith(labelingData);

    await graphControl.ApplyLayoutAnimated(layout, TimeSpan.Zero, layoutData);
  }

  private void BuildGraph() {
    var nodePositions = new (double X, double Y)[] {
        (502, 476), (692, 597), (561, 558), (1163, 332), (15, 386), (1020, 312), (1120, 116), (500, 168), (403, 202),
        (1037, 215), (773, 422), (180, 413), (678, 709), (547, 238), (511, 15), (721, 500), (1219, 186), (672, 198),
        (81, 502), (645, 422)
    };

    var nodes = new INode[20];
    for (var i = 0; i < 20; i++) nodes[i] = graph.CreateNode(new RectD(nodePositions[i].X, nodePositions[i].Y, 30, 30));

    CreateLabeledEdge(nodes[0], nodes[11], "Source");
    CreateLabeledEdge(nodes[0], nodes[8], "Source");
    CreateLabeledEdge(nodes[0], nodes[19], "Center");
    CreateLabeledEdge(nodes[0], nodes[2], "Target");
    CreateLabeledEdge(nodes[11], nodes[4], "Target");
    CreateLabeledEdge(nodes[11], nodes[18], "Center");
    CreateLabeledEdge(nodes[8], nodes[7], "Center");
    CreateLabeledEdge(nodes[19], nodes[13], "Target");
    CreateLabeledEdge(nodes[19], nodes[2], "Center");
    CreateLabeledEdge(nodes[19], nodes[17], "Target");
    CreateLabeledEdge(nodes[19], nodes[15], "Source");
    CreateLabeledEdge(nodes[19], nodes[10], "Source");
    CreateLabeledEdge(nodes[13], nodes[7], "Target");
    CreateLabeledEdge(nodes[13], nodes[17], "Source");
    CreateLabeledEdge(nodes[2], nodes[15], "Target");
    CreateLabeledEdge(nodes[2], nodes[1], "Source");
    CreateLabeledEdge(nodes[4], nodes[18], "Source");
    CreateLabeledEdge(nodes[16], nodes[6], "Center");
    CreateLabeledEdge(nodes[7], nodes[14], "Center");
    CreateLabeledEdge(nodes[17], nodes[5], "Source");
    CreateLabeledEdge(nodes[15], nodes[10], "Source");
    CreateLabeledEdge(nodes[15], nodes[12], "Target");
    CreateLabeledEdge(nodes[6], nodes[9], "Center");
    CreateLabeledEdge(nodes[5], nodes[3], "Center");
    // Parallel edges (10→9)
    CreateLabeledEdge(nodes[10], nodes[9], "Parallel");
    CreateLabeledEdge(nodes[10], nodes[9], "Parallel Target");
    CreateLabeledEdge(nodes[10], nodes[9], "Parallel Source");
    // Self-loop (3→3)
    var selfLoop = graph.CreateEdge(nodes[3], nodes[3]);
    graph.AddLabel(selfLoop, "Self-loop");
  }

  private void CreateLabeledEdge(INode source, INode target, string label) {
    var edge = graph.CreateEdge(source, target);
    graph.AddLabel(edge, label);
  }
}
