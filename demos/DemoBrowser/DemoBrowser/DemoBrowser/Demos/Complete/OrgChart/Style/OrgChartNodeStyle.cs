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

using Avalonia.Controls.Presenters;
using yWorks.Annotations;
using yWorks.Controls;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.Model;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.ViewModel;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.Style
{
  internal class OrgChartNodeStyle : NodeStyleBase<ContentPresenter>
  {
    protected override ContentPresenter CreateVisual(IRenderContext context, INode node) {
      var presenter = new ContentPresenter {
          Content = new EmployeeViewModel((Employee) node.Tag!, node.Layout.ToRectD(), context.Zoom, node)
      };
      presenter.SetCanvasArrangeRect(node.Layout.ToRect());

      context.SetDisposeCallback(presenter, (_, _, _) => presenter);

      return presenter;
    }

    protected override ContentPresenter UpdateVisual(
        IRenderContext context,
        ContentPresenter oldVisual,
        INode node) {
      if (oldVisual.Content is EmployeeViewModel employeeViewModel) {
        employeeViewModel.Update((Employee) node.Tag!, node.Layout.ToRectD(), context.Zoom);
        oldVisual.SetCanvasArrangeRect(node.Layout.ToRect());
      }
      return oldVisual;
    }
  }
}
