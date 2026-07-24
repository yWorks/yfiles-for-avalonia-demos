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
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;

namespace yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

public sealed class AvaloniaMenu : IMenu
{
  private readonly Panel host;

  public AvaloniaMenu(Panel host) => this.host = host ?? throw new ArgumentNullException(nameof(host));

  public object Container => host;

  public IMenuButtonHandle AddButton(string title, Action callback) {
    var button = new Button { Content = title, Classes = { "menu-button" } };
    button.Click += (_, __) => callback();
    host.Children.Add(button);
    return new MenuButtonHandle(title, button, callback);
  }

  public IToggleButtonHandle AddToggleButton(string title, Action<bool>? callback = null, bool initialState = false) {
    var toggle = new ToggleButton { Content = title, IsChecked = initialState, Classes = { "menu-toggle-button" } };

    toggle.IsCheckedChanged += (_, __) => callback?.Invoke(toggle.IsChecked ?? false);

    host.Children.Add(toggle);
    return new ToggleButtonHandle(title, toggle);
  }

  public ISelectHandle<T> AddSelect<T>(
      string title,
      IEnumerable<SelectOption<T>> options,
      Action<T> callback,
      T? initialValue = default) {
    var label = new TextBlock { Text = title, Classes = { "menu-label" } };
    var combo = new ComboBox { Classes = { "use-label", "menu-combo-box" } };
    host.Children.Add(label);
    host.Children.Add(combo);

    var items = options.ToList();
    combo.ItemsSource = items;
    combo.SelectedItem = items.FirstOrDefault(o => Equals(o.Value, initialValue));
    combo.SelectionChanged += (_, __) => {
      if (combo.SelectedItem is SelectOption<T> opt) {
        callback(opt.Value);
      }
    };

    return new SelectHandle<T>(title, combo);
  }

  public ISliderHandle AddSlider(
      string title,
      double min = 0,
      double max = 100,
      Action<double>? callback = null,
      double initialValue = 0,
      double step = 1,
      bool showValue = true) {
    var sliderContainer = new Grid {
        ColumnDefinitions = new ColumnDefinitions("*,Auto"),
        RowDefinitions = new RowDefinitions("Auto,20"),
        HorizontalAlignment = HorizontalAlignment.Stretch
    };
    var label = new TextBlock {
        Text = title, TextTrimming = TextTrimming.CharacterEllipsis, Classes = { "menu-label" },
    };
    var slider = new Slider {
        Minimum = min,
        Maximum = max,
        Value = initialValue,
        TickFrequency = step,
        TickPlacement = TickPlacement.None,
        IsSnapToTickEnabled = step != 0,
        Classes = { "menu-slider", "slim" },
        [Grid.RowProperty] = 1,
        [Grid.ColumnSpanProperty] = 2
    };

    slider.PropertyChanged += (_, e) => {
      if (e.Property == RangeBase.ValueProperty) {
        callback?.Invoke(slider.Value);
      }
    };

    sliderContainer.Children.Add(label);
    sliderContainer.Children.Add(slider);

    if (showValue) {
      var valueLabel = new TextBlock {
          Text = slider.Value.ToString(), Classes = { "menu-slider-label" }, [Grid.ColumnProperty] = 1
      };
      slider.PropertyChanged += (_, e) => {
        if (e.Property == RangeBase.ValueProperty) {
          valueLabel.Text = slider.Value.ToString("0.##");
        }
      };
      sliderContainer.Children.Add(valueLabel);
    }

    host.Children.Add(sliderContainer);

    return new SliderHandle(title, slider);
  }

  private sealed class MenuButtonHandle : IMenuButtonHandle
  {
    public MenuButtonHandle(string title, Button button, Action callback) {
      Title = title;
      Button = button;
      Callback = callback;
    }

    public string Title { get; }

    public Button Button { get; }

    public Action Callback { get; }

    public bool IsEnabled {
      get => Button.IsEnabled;
      set => Button.IsEnabled = value;
    }

    public void Invoke() => Callback();
  }

  private sealed class ToggleButtonHandle : IToggleButtonHandle
  {
    private readonly ToggleButton toggle;

    public ToggleButtonHandle(string title, ToggleButton toggle) {
      Title = title;
      this.toggle = toggle;
    }

    public string Title { get; }

    public bool IsChecked {
      get => toggle.IsChecked ?? false;
      set => toggle.IsChecked = value;
    }

    public event EventHandler<bool>? CheckedChanged {
      add { toggle.IsCheckedChanged += (_, __) => value?.Invoke(this, toggle.IsChecked ?? false); }
      remove {
        // Avalonia doesn't expose handlers, so we’d store delegates if we need true remove support.
      }
    }
  }

  private sealed class SelectHandle<T> : ISelectHandle<T>
  {
    private readonly ComboBox combo;

    public SelectHandle(string title, ComboBox combo) {
      Title = title;
      this.combo = combo;
    }

    public string Title { get; }

    public T? SelectedValue {
      get => combo.SelectedItem is SelectOption<T> opt ? opt.Value : default;
      set {
        if (combo.ItemsSource is IEnumerable<SelectOption<T>> options) {
          combo.SelectedItem = options.FirstOrDefault(o => Equals(o.Value, value));
        }
      }
    }
  }

  private sealed class SliderHandle : ISliderHandle
  {
    public SliderHandle(string title, Slider slider) {
      Title = title;
      Slider = slider;
    }

    public string Title { get; }

    public Slider Slider { get; }

    public double Value {
      get => Slider.Value;
      set => Slider.Value = value;
    }
  }
}
