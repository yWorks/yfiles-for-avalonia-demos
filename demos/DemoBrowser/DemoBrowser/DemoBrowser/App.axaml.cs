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
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using yWorks.Controls;
using yWorks.Graph;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;
using yWorks.yFilesAvalonia.DemoBrowser.Views;

namespace yWorks.yFilesAvalonia.DemoBrowser
{
  public class App : Application
  {
    private Panel toolbarPanel = new();
    private Panel sidebarPanel = new();

    private GraphControl? activeGraphControl;
    private CancellationTokenSource? currentDemoCts;
    private DemoAppDemoBase? currentScript;

    public override void Initialize() {
      AvaloniaXamlLoader.Load(this);
#if DEBUG
      this.AttachDeveloperTools();
#endif
    }

    public override void OnFrameworkInitializationCompleted() {
      if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) {
        desktop.MainWindow = new MainWindow();
      } else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform) {
        singleViewPlatform.MainView = new MainView();
      }

      base.OnFrameworkInitializationCompleted();
    }

    public void SetPanels(Panel toolbarPanel, Panel sidebarPanel) {
      this.toolbarPanel = toolbarPanel;
      this.sidebarPanel = sidebarPanel;
    }

    public async Task CreateAndRunDemoAsync(GraphControl graphControl, DemoAppDemoBase script) {
      StopCurrentDemo();
      activeGraphControl = graphControl;
      currentDemoCts = new CancellationTokenSource();
      currentScript = script;

      var demoTask = script.RunAsync(graphControl, new AvaloniaMenu(toolbarPanel), new AvaloniaMenu(sidebarPanel),
          currentDemoCts.Token);

      try {
        await demoTask;
      } catch (OperationCanceledException) {
        // Expected, ignore
      }
    }

    public void StopCurrentDemo() {
      currentDemoCts?.Cancel();
      currentDemoCts?.Dispose();
      currentDemoCts = null;

      currentScript?.Dispose();
      currentScript = null;

      toolbarPanel?.Children.Clear();
      sidebarPanel?.Children.Clear();
    }

    public void ZoomIn() => activeGraphControl?.ZoomToAnimated(activeGraphControl.Zoom * 1.2, activeGraphControl.Center);

    public void ResetZoom() => activeGraphControl?.ZoomToAnimated(1, activeGraphControl.Center);

    public void ZoomOut() => activeGraphControl?.ZoomToAnimated(activeGraphControl.Zoom / 1.2, activeGraphControl.Center);

    public void FitContent() => activeGraphControl?.FitGraphBounds(animated : true);

    public void Undo() => activeGraphControl?.Graph.GetUndoEngine()?.Undo();

    public void Redo() => activeGraphControl?.Graph.GetUndoEngine()?.Redo();
  }
}
