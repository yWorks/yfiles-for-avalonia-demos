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

using System.Linq;
using Avalonia.Input;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReshapeHandleConfiguration;

/// <summary>
///   A <see cref="NodeReshapeHandleProvider"/> for golden nodes that toggles aspect ratio resizing
///   on and off when the user clicks on one of its handles.
/// </summary>
public sealed class ClickableNodeReshapeHandleProvider : NodeReshapeHandleProvider
{
  private readonly ApplicationState state;

  public ClickableNodeReshapeHandleProvider(INode node, IReshapeHandler reshapeHandler, ApplicationState state) : base(
      node, reshapeHandler, HandlePositions.Border) {
    this.state = state;
    MinimumSize = new SizeD(10, 10);
  }

  public override IHandle GetHandle(IInputModeContext context, HandlePositions position) {
    var wrapped = (NodeReshapeHandlerHandle) base.GetHandle(context, position);
    wrapped.RatioReshapeRecognizer = state.KeepAspectRatio ? EventRecognizers.Always : EventRecognizers.Never;
    return new ClickableNodeReshapeHandlerHandle(state, wrapped);
  }
}

/// <summary>
///   A custom <see cref="IHandle"/> that delegates all reshape operations to a wrapped
///   <see cref="NodeReshapeHandlerHandle"/> and toggles aspect ratio mode on click.
/// </summary>
internal class ClickableNodeReshapeHandlerHandle : IHandle
{
  private readonly ApplicationState state;
  private readonly NodeReshapeHandlerHandle wrapped;

  public ClickableNodeReshapeHandlerHandle(ApplicationState state, NodeReshapeHandlerHandle wrapped) {
    this.state = state;
    this.wrapped = wrapped;
  }

  public Cursor Cursor => wrapped.Cursor;

  public IPoint Location => wrapped.Location;

  public object? Tag => wrapped.Tag;

  /// <summary>
  ///   Returns <see cref="HandleType.Custom2"/> when aspect ratio mode is active to provide a
  ///   distinct visual that signals the current state.
  /// </summary>
  public HandleType Type => state.KeepAspectRatio ? HandleType.Custom2 : HandleType.Resize;

  /// <summary>
  ///   Toggles the application-level aspect ratio state when the handle is clicked.
  /// </summary>
  public void HandleClick(ClickEventArgs evt) => state.ToggleAspectRatio();

  public void InitializeDrag(IInputModeContext context) => wrapped.InitializeDrag(context);

  public void HandleMove(IInputModeContext context, PointD originalLocation, PointD newLocation) =>
      wrapped.HandleMove(context, originalLocation, newLocation);

  public void CancelDrag(IInputModeContext context, PointD originalLocation) =>
      wrapped.CancelDrag(context, originalLocation);

  public void DragFinished(IInputModeContext context, PointD originalLocation, PointD newLocation) =>
      wrapped.DragFinished(context, originalLocation, newLocation);
}

/// <summary>
///   Holds the shared keep-aspect-ratio state for the golden node.
///   Toggling the state re-queries the handles and updates the label text.
/// </summary>
public sealed class ApplicationState
{
  private readonly GraphEditorInputMode mode;
  private readonly IGraph graph;

  public bool KeepAspectRatio { get; private set; }

  public ApplicationState(GraphEditorInputMode mode, IGraph graph, bool keepAspectRatio) {
    this.mode = mode;
    this.graph = graph;
    KeepAspectRatio = keepAspectRatio;
  }

  public void ToggleAspectRatio() {
    KeepAspectRatio = !KeepAspectRatio;
    mode.RequeryHandles();
    UpdateLabel();
  }

  private void UpdateLabel() {
    var goldNode = graph.Nodes.FirstOrDefault(n => n.Tag is "gold");
    if (goldNode == null) return;
    var label = goldNode.Labels.FirstOrDefault();
    if (label == null) return;

    var stateString = KeepAspectRatio ? "keep" : "don't keep";
    var idx = label.Text.LastIndexOf(":\n");
    if (idx >= 0) {
      graph.SetLabelText(label, label.Text.Substring(0, idx) + $":\n {stateString}");
    }
  }
}
