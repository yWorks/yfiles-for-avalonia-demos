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
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using yWorks.yFilesAvalonia.DemoBrowser.Models;

namespace yWorks.yFilesAvalonia.DemoBrowser.ViewModels;

public class DemoOverviewViewModel : ViewModelBase
{
  public IList<DemoCategory> Categories { get; }

  public ObservableCollection<DemoCategory> FilteredCategories { get; } = new();

  public ICommand OpenDemoCommand { get; }

  public ICommand ClearSearchTextCommand { get; }

  private string searchText = string.Empty;

  public string SearchText {
    get => searchText;
    set {
      if (SetProperty(ref searchText, value)) {
        ApplyFilter();
      }
    }
  }

  public DemoOverviewViewModel(IList<DemoCategory> categories, ICommand openDemoCommand) {
    Categories = categories;
    OpenDemoCommand = openDemoCommand;
    ClearSearchTextCommand = new RelayCommand(() => SearchText = "");
    ApplyFilter();
  }

  private void ApplyFilter() {
    FilteredCategories.Clear();

    var term = SearchText?.Trim();
    if (string.IsNullOrWhiteSpace(term)) {
      foreach (var category in Categories) {
        FilteredCategories.Add(category);
      }
      return;
    }

    foreach (var category in Categories) {
      var matches = category.Demos
          .Where(demo => demo.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
          .ToList();

      if (matches.Count == 0) {
        continue;
      }

      var filteredCategory = new DemoCategory(category.Name);
      foreach (var demo in matches) {
        filteredCategory.Demos.Add(demo);
      }

      FilteredCategories.Add(filteredCategory);
    }
  }
}
