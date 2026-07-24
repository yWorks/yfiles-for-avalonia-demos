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
using yWorks.Graph.Styles;
using yWorks.Layout;
using yWorks.Layout.Hierarchical;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.HierarchicalEdgeLabeling;

[Demo("Hierarchical Edge Labeling", "Demos/LayoutFeatures")]
public class HierarchicalEdgeLabelingDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    DemoStyles.InitDemoStyles(graph);

    graphControl.InputMode = new GraphViewerInputMode();

    // Use FreeEdgeLabelModel so labels can be positioned/rotated freely
    graph.EdgeDefaults.Labels.LayoutParameter = new FreeEdgeLabelModel().CreateParameter();

    // Disable auto-flip so labels can be upside-down (as configured per label)
    if (graph.EdgeDefaults.Labels.Style is LabelStyle labelStyle) labelStyle.AutoFlip = false;

    BuildGraph();

    // Define predefined placement configurations
    var defaultPlacement = new EdgeLabelPreferredPlacement();

    var closeToSourcePlacement = new EdgeLabelPreferredPlacement {
        PlacementAlongEdge = LabelAlongEdgePlacements.AtSourcePort,
        SideReference = LabelSideReferences.AbsoluteWithLeftAbove,
        EdgeSide = LabelEdgeSides.LeftOfEdge,
        DistanceToEdge = 4
    };

    var closeToTargetPlacement = new EdgeLabelPreferredPlacement {
        PlacementAlongEdge = LabelAlongEdgePlacements.AtTargetPort,
        EdgeSide = LabelEdgeSides.RightOfEdge,
        DistanceToEdge = 4
    };

    var downwardsPlacement = new EdgeLabelPreferredPlacement {
        AngleReference = LabelAngleReferences.RelativeToEdgeFlow,
        PlacementAlongEdge = LabelAlongEdgePlacements.AtTarget,
        EdgeSide = LabelEdgeSides.LeftOfEdge,
        DistanceToEdge = 4
    };

    var parallelPlacement = new EdgeLabelPreferredPlacement {
        AngleReference = LabelAngleReferences.RelativeToEdgeFlow,
        EdgeSide = LabelEdgeSides.LeftOfEdge,
        DistanceToEdge = 4
    };

    var rotatedPlacement =
        new EdgeLabelPreferredPlacement { Angle = Math.PI * 0.225, EdgeSide = LabelEdgeSides.LeftOfEdge };

    var upsideDownPlacement = new EdgeLabelPreferredPlacement { Angle = Math.PI };

    var upwardsPlacement = new EdgeLabelPreferredPlacement {
        Angle = Math.PI,
        AngleReference = LabelAngleReferences.RelativeToEdgeFlow,
        PlacementAlongEdge = LabelAlongEdgePlacements.AtTarget,
        EdgeSide = LabelEdgeSides.RightOfEdge,
        DistanceToEdge = 4
    };

    var layoutData = new HierarchicalLayoutData<INode, IEdge, IModelItem, ILabel, ILabel> {
        // Reserve extra space above nodes to avoid label overlap with target arrows
        NodeMargins = { Constant = new InsetsD(15, 0, 0, 0) }
    };
    layoutData.EdgeLabelPreferredPlacements.MapperFunction = label => label.Text switch {
        "Close to Source" => closeToSourcePlacement,
        "Close to Target" => closeToTargetPlacement,
        "Downwards" => downwardsPlacement,
        "Parallel" => parallelPlacement,
        "Rotated" => rotatedPlacement,
        "Upside down" => upsideDownPlacement,
        "Upwards" => upwardsPlacement,
        _ => defaultPlacement
    };

    await graphControl.ApplyLayoutAnimated(new HierarchicalLayout(), TimeSpan.Zero, layoutData);

    await graphControl.FitGraphBounds();
  }

  private void BuildGraph() {
    var nodes = new INode[11];
    for (var i = 0; i < 11; i++) nodes[i] = graph.CreateNode(new RectD(0, 0, 30, 30));

    // Edges with various label placements
    var e0 = graph.CreateEdge(nodes[0], nodes[1]);
    graph.AddLabel(e0, "Close to Source");

    var e1 = graph.CreateEdge(nodes[1], nodes[2]);
    graph.AddLabel(e1, "Close to Target");

    var e2 = graph.CreateEdge(nodes[3], nodes[4]);
    graph.AddLabel(e2, "Default");

    var e3 = graph.CreateEdge(nodes[3], nodes[5]);
    graph.AddLabel(e3, "Upside down");

    var e4 = graph.CreateEdge(nodes[4], nodes[6]);
    graph.AddLabel(e4, "Upwards");
    graph.AddLabel(e4, "Downwards");

    graph.CreateEdge(nodes[7], nodes[8]);
    graph.CreateEdge(nodes[8], nodes[9]);

    var e7 = graph.CreateEdge(nodes[7], nodes[9]);
    graph.AddLabel(e7, "Parallel");
    graph.AddLabel(e7, "Parallel");

    var e8 = graph.CreateEdge(nodes[5], nodes[10]);
    graph.AddLabel(e8, "Rotated");
  }
}
