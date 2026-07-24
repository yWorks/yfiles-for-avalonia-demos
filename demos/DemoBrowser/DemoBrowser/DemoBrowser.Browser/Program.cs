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
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;
using yWorks.Controls.Input;
using yWorks.yFilesAvalonia.DemoBrowser;

[assembly: SupportedOSPlatform("browser")]
internal sealed partial class Program
{
  private static Task Main(string[] args) {
    UpdateCommandModifierForMacOs();
    return BuildAvaloniaApp()
          .WithInterFont()
          .StartBrowserAppAsync("out");
  }

  /// <summary>
  /// Detects whether the application is running on macOS
  /// and adjusts the command modifiers accordingly.
  /// </summary>
  private static void UpdateCommandModifierForMacOs() {
    var window = JSHost.GlobalThis.GetPropertyAsJSObject("window");
    var navigator = window?.GetPropertyAsJSObject("navigator");
    var platform = navigator?.GetPropertyAsString("platform");
    var isMacOs = platform?.StartsWith("Mac") == true;
    if (isMacOs) {
      EventRecognizers.CommandModifiers = Avalonia.Input.KeyModifiers.Meta;
    }
  }

  public static AppBuilder BuildAvaloniaApp()
      => AppBuilder.Configure<App>();
}
