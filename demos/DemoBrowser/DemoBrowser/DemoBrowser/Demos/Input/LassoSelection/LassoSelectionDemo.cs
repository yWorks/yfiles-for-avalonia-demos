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
using yWorks.Layout.Organic;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.LassoSelection;

[Demo("Lasso Selection", "Demos/Input")]
public class LassoSelectionDemo : DemoAppDemoBase
{
  /// <summary>
  ///   Tracks which node-containment mode is active for the testable.
  /// </summary>
  private string testableMode = "nodes-intersected";

  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;
    DemoStyles.InitDemoStyles(graph);

    // Register a lasso and marquee testable decorator that uses the current mode field
    graph.GetDecorator().Nodes.LassoTestable.AddFactory(GetLassoTestable);
    graph.GetDecorator().Nodes.MarqueeTestable.AddFactory(GetMarqueeTestable);

    // Configure input mode with lasso selection enabled
    var mode = new GraphEditorInputMode();
    var lasso = mode.LassoSelectionInputMode;
    lasso.FinishRadius = 10;
    lasso.Enabled = true;
    graphControl.InputMode = mode;

    // Build and layout a sample graph
    CreateRandomGraph();
    graphControl.Graph.ApplyLayout(new OrganicLayout {
        DefaultMinimumNodeDistance = 50, LayoutOrientation = LayoutOrientation.TopToBottom
    });

    await graphControl.FitGraphBounds();
    graph.SetUndoEngineEnabled(true);

    InitializeUI(mode);
  }

  private ILassoTestable GetLassoTestable(INode node) {
    switch (testableMode) {
      case "nodes-fully-contained":
        // Node selected only if fully contained (path doesn't intersect AND center is contained)
        return new CustomLassoTestable(node);
      case "nodes-center-contained":
        // Node selected only if its center point is contained
        return LassoTestables.FromPoint(node.Layout.GetCenter());
      default:
        // "nodes-intersected": node selected if it intersects or is fully contained
        return LassoTestables.FromRectangle(node.Layout);
    }
  }

  private IMarqueeTestable GetMarqueeTestable(INode node) {
    switch (testableMode) {
      case "nodes-fully-contained":
        // Node selected only if fully contained
        return new CustomMarqueeTestable(rect =>
            rect.Contains(node.Layout.GetTopLeft()) && rect.Contains(node.Layout.GetBottomRight()));
      case "nodes-center-contained":
        // Node selected only if its center point is contained
        return new CustomMarqueeTestable(rect => rect.Contains(node.Layout.GetCenter()));
      default:
        // "nodes-intersected": node selected if it intersects or is fully contained
        return new CustomMarqueeTestable(rect => rect.Intersects(node.Layout.ToRectD()));
    }
  }

  private void InitializeUI(GraphEditorInputMode mode) {
    var lasso = mode.LassoSelectionInputMode;

    Toolbar.AddSelect("Selection Style:", [
        new SelectOption<string>("free-hand-selection", "Free-hand"),
        new SelectOption<string>("polyline-selection", "Polyline"),
        new SelectOption<string>("marquee-selection", "Marquee")
    ], value => SetSelectionStyle(lasso, value), "free-hand-selection");

    Toolbar.AddSelect("Select Nodes:", [
        new SelectOption<string>("nodes-intersected", "Intersected"),
        new SelectOption<string>("nodes-fully-contained", "Fully Contained"),
        new SelectOption<string>("nodes-center-contained", "Center Contained")
    ], value => testableMode = value, "nodes-intersected");

    Toolbar.AddSlider("Finish Radius:", 5, 30, value => lasso.FinishRadius = value, 10, 1);
  }

  private static void SetSelectionStyle(LassoSelectionInputMode lasso, string style) {
    switch (style) {
      case "free-hand-selection":
        lasso.DragFreeHandRecognizer = EventRecognizers.MouseDrag;
        lasso.StartSegmentRecognizer = EventRecognizers.Never;
        lasso.EndSegmentRecognizer = EventRecognizers.MouseDown;
        lasso.DragSegmentRecognizer = EventRecognizers.MouseMove;
        lasso.FinishRecognizer = EventRecognizers.MouseUp;
        lasso.DragFreeHandRecognizerTouch = EventRecognizers.TouchPrimaryDrag;
        lasso.StartSegmentRecognizerTouch = EventRecognizers.Never;
        lasso.EndSegmentRecognizerTouch = EventRecognizers.TouchPrimaryDown;
        lasso.DragSegmentRecognizerTouch = EventRecognizers.TouchPrimaryDrag;
        lasso.FinishRecognizerTouch = EventRecognizers.TouchPrimaryUp;
        lasso.Enabled = true;
        break;
      case "polyline-selection":
        lasso.DragFreeHandRecognizer = EventRecognizers.MouseDrag;
        lasso.StartSegmentRecognizer = EventRecognizers.Always;
        lasso.EndSegmentRecognizer = (evt, src) =>
            EventRecognizers.MouseDown(evt, src) || EventRecognizers.MouseUp(evt, src);
        lasso.DragSegmentRecognizer = (evt, src) =>
            EventRecognizers.MouseDrag(evt, src) || EventRecognizers.MouseMove(evt, src);
        lasso.FinishRecognizer = EventRecognizers.MouseLeftDoubleClick;
        lasso.DragFreeHandRecognizerTouch = EventRecognizers.TouchPrimaryDrag;
        lasso.StartSegmentRecognizerTouch = EventRecognizers.Always;
        lasso.EndSegmentRecognizerTouch = (evt, src) =>
            EventRecognizers.TouchPrimaryDown(evt, src) || EventRecognizers.TouchPrimaryUp(evt, src);
        lasso.DragSegmentRecognizerTouch = EventRecognizers.TouchPrimaryDrag;
        lasso.FinishRecognizerTouch = EventRecognizers.TouchPrimaryDoubleTap;
        lasso.Enabled = true;
        break;
      case "marquee-selection":
        // Disable lasso to allow marquee selection on left drag
        lasso.Enabled = false;
        break;
    }
  }
}

internal sealed class CustomLassoTestable : ILassoTestable
{
  private readonly INode node;

  public CustomLassoTestable(INode node) {
    this.node = node;
  }

  public bool IsInPath(IInputModeContext context, GeneralPath lassoPath) {
    return !lassoPath.PathIntersects(node.Layout, 0) && lassoPath.AreaContains(node.Layout.GetCenter());
  }
}

internal sealed class CustomMarqueeTestable : IMarqueeTestable
{
  private readonly Func<RectD, bool> isInBox;

  public CustomMarqueeTestable(Func<RectD, bool> isInBox) {
    this.isInBox = isInBox;
  }

  public bool IsInBox(IInputModeContext context, RectD rectangle) {
    return isInBox(rectangle);
  }
}
