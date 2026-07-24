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
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.GraphML;
using OpenFileDialog = Avalonia.Platform.Storage.FilePickerOpenOptions;
using SaveFileDialog = Avalonia.Platform.Storage.FilePickerSaveOptions;

namespace yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

public sealed class GraphMLSupport
{
  private OpenFileDialog? openFileDialog;

  private SaveFileDialog? saveFileDialog;

  private Uri? lastFile;

  public GraphControl GraphControl { get; }

  public GraphMLIOHandler GraphMLIOHandler { get; set; }

  public GraphMLSupport(GraphControl graphControl) {
    GraphControl = graphControl;
    GraphMLIOHandler = new GraphMLIOHandler();
  }

  public async Task Open(bool reuseLastFile = false) {
    var waitMode = GraphControl.Lookup(typeof(WaitInputMode)) as WaitInputMode;
    if (waitMode is { Waiting: false }) {
      if (waitMode.CanStartWaiting()) {
        waitMode.Waiting = true;
      }
    }
    try {
      //Make sure we only reopen if we have stored something we can actually handle reliably via the
      //storage API
      if (TopLevel.GetTopLevel(GraphControl) is { } topLevel) {
        if (reuseLastFile && lastFile != null && lastFile.IsAbsoluteUri && lastFile.IsFile) {
          var file = await topLevel.StorageProvider.TryGetFileFromPathAsync(lastFile);
          if (file != null) {
            await LoadFromFileImpl(file);
          }
        } else {
          openFileDialog ??= CreateOpenFilePicker();
          if (openFileDialog != null) {
            var files = await topLevel.StorageProvider.OpenFilePickerAsync(openFileDialog);
            if (files is { Count: > 0 }) {
              var file = files[0];
              await LoadFromFileImpl(file);
            }
          }
        }
      }
    }
    finally {
      if (waitMode != null) {
        waitMode.Waiting = false;
      }
    }
  }

  private async Task LoadFromFileImpl(IStorageFile file) {
      await using var fileStream = await file.OpenReadAsync();
      //Browser platforms can't read from the stream directly, we need to load
      //the XML asynchronously first
      var doc = await XDocument.LoadAsync(fileStream, LoadOptions.SetBaseUri, CancellationToken.None);
      GraphMLIOHandler.Read(GraphControl.Graph, doc);
      lastFile = file.Path;
  }

  public async Task Save(bool reuseLastFile = false) {
    var waitMode = GraphControl.Lookup(typeof(WaitInputMode)) as WaitInputMode;
    if (waitMode is { Waiting: false }) {
      if (waitMode.CanStartWaiting()) {
        waitMode.Waiting = true;
      }
    }
    try {
      //Make sure we only reopen if we have stored something we can actually handle reliably via the
      //storage API
      if (TopLevel.GetTopLevel(GraphControl) is { } topLevel) {
        if (reuseLastFile && lastFile != null && lastFile.IsAbsoluteUri && lastFile.IsFile) {
          var file = await topLevel.StorageProvider.TryGetFileFromPathAsync(lastFile);
          await SaveToFileImpl(file);
        } else {
          saveFileDialog ??= CreateSaveFilePicker();
          if (saveFileDialog != null) {
            var file = await topLevel.StorageProvider.SaveFilePickerAsync(saveFileDialog);
            await SaveToFileImpl(file);
          }
        }
      }
    }
    finally {
      if (waitMode != null) {
        waitMode.Waiting = false;
      }
    }
  }

  private async Task SaveToFileImpl(IStorageFile? file) {
    if (file != null) {
      //Browser platforms do not support direct writing into file streams via the underlying
      //XML APIs. As a workaround, we write in a temporary buffer
      var buffer = new MemoryStream();
      GraphMLIOHandler.Write(GraphControl.Graph, buffer);
      await using var outputStream = await file.OpenWriteAsync();
      await outputStream.WriteAsync(buffer.GetBuffer(), 0, (int) buffer.Length);
      //Remember our last location in case we want to reuse it
      lastFile = file.Path;
    }
  }

  private OpenFileDialog CreateOpenFilePicker() {
    return new OpenFileDialog {
        FileTypeFilter = new List<FilePickerFileType> {
            new("GraphML Files") {
                Patterns = new List<string> { "*.graphml" }.AsReadOnly(),
                MimeTypes = new List<string> { "application/x-graphml+xml" }.AsReadOnly()
            },
            new("XML Files") {
                Patterns = new List<string> { "*.xml" }.AsReadOnly(),
                MimeTypes = new List<string> { "application/xml" }.AsReadOnly()
            },
            new("All files") { Patterns = new List<string> { "*" }.AsReadOnly() }
        }.AsReadOnly(),
        Title = "Open Diagram..."
    };
  }

  private SaveFileDialog CreateSaveFilePicker() {
    return new FilePickerSaveOptions {
        DefaultExtension = "graphml",
        FileTypeChoices = new List<FilePickerFileType> {
            new("GraphML Files") {
                Patterns = new List<string> { "*.graphml" }.AsReadOnly(),
                MimeTypes = new List<string> { "application/x-graphml+xml" }.AsReadOnly()
            },
            new("XML Files") {
                Patterns = new List<string> { "*.xml" }.AsReadOnly(),
                MimeTypes = new List<string> { "application/xml" }.AsReadOnly()
            },
            new("All files") { Patterns = new List<string> { "*" }.AsReadOnly() }
        }.AsReadOnly(),
        Title = "Save Diagram..."
    };
  }
}
