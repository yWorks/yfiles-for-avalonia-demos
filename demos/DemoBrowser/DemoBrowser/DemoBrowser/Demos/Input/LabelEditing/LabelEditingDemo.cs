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

using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalonia.Media;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.LabelEditing;

[Demo("Label Editing", "Demos/Input")]
public class LabelEditingDemo : DemoAppDemoBase
{
  private const string DefaultValidationPattern = @"^\w+@\w+\.\w+$";

  private bool validationEnabled;
  private readonly Regex validationPattern = new Regex(DefaultValidationPattern);
  private bool customHelperEnabled;

  protected override async Task OnRunAsync() {
    var graph = graphControl.Graph;
    DemoStyles.InitDemoStyles(graph);
    graph.NodeDefaults.Size = new SizeD(100, 100);

    var mode = new GraphEditorInputMode();
    graphControl.InputMode = mode;

    mode.EditLabelInputMode.ValidateLabelText += (_, evt) => {
      evt.ValidatedText = Task.FromResult(ValidateText(evt.NewText));
    };

    RegisterCustomEditLabelHelper(graph);

    CreateSampleGraph(graph);

    await graphControl.FitGraphBounds();

    InitializeUI(mode);
  }

  private string? ValidateText(string newText) {
    return validationEnabled && !validationPattern.IsMatch(newText) ? null : newText;
  }

  private void RegisterCustomEditLabelHelper(IGraph graph) {
    var firstLabelStyle = new LabelStyle { TextBrush = new SolidColorBrush(Colors.Firebrick) };

    graph.GetDecorator().Nodes.EditLabelHelper.AddFactory(_ => customHelperEnabled,
        node => new CustomEditLabelHelper(node, null, ExteriorNodeLabelModel.Top, firstLabelStyle));
    graph.GetDecorator().Labels.EditLabelHelper.AddFactory(_ => customHelperEnabled,
        lbl => new CustomEditLabelHelper(null, lbl, ExteriorNodeLabelModel.Top, firstLabelStyle));
  }

  private void CreateSampleGraph(IGraph graph) {
    var n1 = graph.CreateNode(new PointD(0, 0));
    graph.AddLabel(n1, "Node Label");
    var n2 = graph.CreateNode(new PointD(250, 0));
    var edge = graph.CreateEdge(n1, n2);
    graph.AddLabel(edge, "Edge label");
  }

  private void InitializeUI(GraphEditorInputMode mode) {
    Sidebar.AddToggleButton("Label Creation", isChecked => mode.AllowAddLabel = isChecked, initialState : true);
    Sidebar.AddToggleButton("Label Editing", isChecked => mode.AllowEditLabel = isChecked, initialState : true);
    Sidebar.AddToggleButton("Hide Label during Editing",
        isChecked => mode.EditLabelInputMode.HideLabelDuringEditing = isChecked, initialState : true);
    Sidebar.AddToggleButton("Instant Typing", isChecked => mode.AllowEditLabelOnTyping = isChecked, initialState : true);
    Sidebar.AddToggleButton("Custom Label Helper", isChecked => customHelperEnabled = isChecked);
    Sidebar.AddToggleButton("Nodes Editable", isChecked => {
      if (isChecked)
        mode.LabelEditableItems |= GraphItemTypes.Node | GraphItemTypes.NodeLabel;
      else
        mode.LabelEditableItems &= ~(GraphItemTypes.Node | GraphItemTypes.NodeLabel);
    }, initialState : true);
    Sidebar.AddToggleButton("Edges Editable", isChecked => {
      if (isChecked)
        mode.LabelEditableItems |= GraphItemTypes.Edge | GraphItemTypes.EdgeLabel;
      else
        mode.LabelEditableItems &= ~(GraphItemTypes.Edge | GraphItemTypes.EdgeLabel);
    }, initialState : true);
    Sidebar.AddToggleButton("Enable Validation", isChecked => validationEnabled = isChecked);
  }
}
