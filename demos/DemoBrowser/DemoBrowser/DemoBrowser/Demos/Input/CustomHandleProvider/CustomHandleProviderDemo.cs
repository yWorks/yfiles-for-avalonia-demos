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
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Utils;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomHandleProvider;

[Demo("Custom Handle Provider", "Demos/Input")]
public class CustomHandleProviderDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;

    InitializeGraph(graph);
    InitializeInteraction();

    await graphControl.FitGraphBounds();

    // Select the first node so handles are visible right away
    graphControl.Selection.Add(graph.Nodes.First());
  }

  private void InitializeGraph(IGraph graph) {
    var arrowStyle = new ArrowNodeStyle { Brush = Themes.Palette13.Fill, Pen = new Pen(Themes.Palette13.Stroke) };

    var labelStyle = DemoStyles.CreateDemoNodeLabelStyle(Themes.Palette13);
    labelStyle.TextSize = 16;
    labelStyle.Padding = new InsetsD(8, 10, 8, 10);

    var labelParameter = new FreeNodeLabelModel().CreateParameter(
        new PointD(0.5, 0), new PointD(0, -50), new PointD(0.5, 1), PointD.Origin);

    graph.NodeDefaults.Style = arrowStyle;
    graph.NodeDefaults.Size = new SizeD(400, 200);
    graph.NodeDefaults.ShareStyleInstance = false;
    graph.NodeDefaults.Labels.LayoutParameter = labelParameter;
    graph.NodeDefaults.Labels.Style = labelStyle;

    var node = graph.CreateNode(new RectD(0, 0, 400, 200));
    graph.AddLabel(node, StyleToText(arrowStyle));
  }

  private void InitializeInteraction() {
    var graph = graphControl.Graph;
    var inputMode = new GraphEditorInputMode { SelectableItems = GraphItemTypes.Node };
    graphControl.InputMode = inputMode;

    inputMode.NodeCreated += (_, args) => {
      var node = args.Item;
      graph.AddLabel(node, StyleToText((ArrowNodeStyle) node.Style));
    };

    var nodeDecorator = graph.GetDecorator().Nodes;

    nodeDecorator.HandleProvider.AddWrapperFactory(n => n.Style is ArrowNodeStyle,
        (node, delegateProvider) =>
            new ArrowNodeStyleHandleProvider(node, () => UpdateLabel(graph, node), delegateProvider));

    nodeDecorator.ReshapeHandleProvider.AddFactory(node => new NodeReshapeHandleProvider(node,
        node.SafeLookup<IReshapeHandler>(),
        HandlePositions.Right | HandlePositions.Bottom | HandlePositions.BottomRight));

    nodeDecorator.SelectionRenderer.Hide();
  }

  private static void UpdateLabel(IGraph graph, INode node) {
    if (node.Style is ArrowNodeStyle arrowStyle) {
      var text = StyleToText(arrowStyle);
      var label = node.Labels.Count > 0 ? node.Labels[0] : null;
      if (label != null) {
        graph.SetLabelText(label, text);
      } else {
        graph.AddLabel(node, text);
      }
    }
  }

  private static string StyleToText(ArrowNodeStyle style) {
    var angle = (style.Angle * 180 / Math.PI).ToString("F0");
    var shaftRatio = style.ShaftRatio.ToString("F2");
    return $"Angle of the arrow: {angle}°\nRatio of the shaft: {shaftRatio}";
  }
}
