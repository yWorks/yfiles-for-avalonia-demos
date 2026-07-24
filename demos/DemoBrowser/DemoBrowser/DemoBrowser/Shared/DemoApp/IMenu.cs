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

namespace yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

/// <summary>
///   Same features as the TypeScript Menu interface.
/// </summary>
public interface IMenu
{
  object Container { get; }

  IMenuButtonHandle AddButton(string title, Action callback);

  IToggleButtonHandle AddToggleButton(string title, Action<bool>? callback = null, bool initialState = false);

  ISelectHandle<T> AddSelect<T>(
      string title,
      IEnumerable<SelectOption<T>> options,
      Action<T> callback,
      T? initialValue = default);

  ISliderHandle AddSlider(
      string title,
      double min = 0,
      double max = 100,
      Action<double>? callback = null,
      double initialValue = 0,
      double step = 1,
      bool showValue = true);
}

public interface ISelectOption
{
  string Label { get; }
}

public sealed record SelectOption<T>(T Value, string Label) : ISelectOption;

public interface IMenuItemHandle
{
  string Title { get; }
}

public interface IMenuButtonHandle : IMenuItemHandle
{
  public bool IsEnabled { get; set; }

  void Invoke();
}

public interface IToggleButtonHandle : IMenuItemHandle
{
  bool IsChecked { get; set; }

  event EventHandler<bool> CheckedChanged;
}

public interface ISelectHandle<T> : IMenuItemHandle
{
  T? SelectedValue { get; set; }
}

public interface ISliderHandle : IMenuItemHandle
{
  double Value { get; set; }
}
