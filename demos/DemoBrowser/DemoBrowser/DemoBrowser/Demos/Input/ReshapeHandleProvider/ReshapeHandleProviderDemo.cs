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
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.GraphML;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReshapeHandleProvider;

[Demo("Reshape Handle Provider", "Demos/Input")]
public class ReshapeHandleProviderDemo : DemoAppDemoBase
{
  private const string SampleResourceName = "yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReshapeHandleProvider.sample.graphml";

  private bool shiftPressed;
  private GraphEditorInputMode? mode;

  protected override async Task OnRunAsync() {
    InitializeGraphDefaults();

    mode = new GraphEditorInputMode {
        ClickHitTestOrder = [
            GraphItemTypes.Port, GraphItemTypes.PortLabel, GraphItemTypes.Bend, GraphItemTypes.EdgeLabel,
            GraphItemTypes.Edge, GraphItemTypes.Node, GraphItemTypes.NodeLabel
        ]
    };

    graphControl.InputMode = mode;

    // Re-query handles when Shift is pressed or released so the available handle positions update
    graphControl.KeyDown += OnKeyDown;
    graphControl.KeyUp += OnKeyUp;
    graphControl.LostFocus += OnLostFocus;

    RegisterReshapeHandleProvider();

    LoadSampleGraph();

    await graphControl.FitGraphBounds();
  }

  private void InitializeGraphDefaults() {
    graph.NodeDefaults.Ports.Style = new ShapePortStyle {
        Brush = new SolidColorBrush(Color.Parse("#61A044")), Pen = null, RenderSize = new SizeD(7, 7)
    };
    // Each port needs its own style instance so RenderSize can be changed independently
    graph.NodeDefaults.Ports.ShareStyleInstance = false;
    // Keep ports even if all attached edges are removed
    graph.NodeDefaults.Ports.AutoCleanUp = false;

    graph.EdgeDefaults.Style = new PolylineEdgeStyle {
        Pen = new Pen(new SolidColorBrush(Color.Parse("#2E282A")).ToImmutable(), 3), OrthogonalEditing = true
    };
  }

  private void RegisterReshapeHandleProvider() {
    graph.GetDecorator().Ports.GetDecoratorFor<IReshapeHandleProvider>().AddFactory(port =>
        port.Style is ShapePortStyle portStyle
            ? new PortReshapeHandleProvider(port, portStyle, new SizeD(5, 5), () => shiftPressed)
            : null);
  }

  private void OnKeyDown(object? sender, KeyEventArgs e) {
    if (e.Key is Key.LeftShift or Key.RightShift && !shiftPressed) {
      shiftPressed = true;
      TryRequeryHandles();
    }
  }

  private void OnKeyUp(object? sender, KeyEventArgs e) {
    if (e.Key is Key.LeftShift or Key.RightShift) {
      shiftPressed = false;
      TryRequeryHandles();
    }
  }

  private void OnLostFocus(object? sender, RoutedEventArgs e) {
    shiftPressed = false;
    TryRequeryHandles();
  }

  private void TryRequeryHandles() {
    try {
      mode?.RequeryHandles();
    } catch (InvalidOperationException) {
      // HandleInputMode is currently active — handles will update after the drag ends
    }
  }

  private void LoadSampleGraph() {
    var sampleGraphML = Assembly.GetExecutingAssembly().GetManifestResourceStream(SampleResourceName);
    if (sampleGraphML != null) {
      new GraphMLIOHandler().Read(graph, sampleGraphML);
    }
  }

  protected override void OnCancelled() {
    base.OnCancelled();
    mode = null;
  }
}
