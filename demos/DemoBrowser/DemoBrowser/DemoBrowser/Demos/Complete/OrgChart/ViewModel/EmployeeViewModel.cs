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

using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Media;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.Model;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Complete.OrgChart.ViewModel
{
  internal class EmployeeViewModel : INotifyPropertyChanged
  {
    private static readonly IBrush DefaultBrush = new SolidColorBrush(Color.FromRgb(193, 193, 193)).ToImmutable();
    private static readonly IBrush PresentBrush = new SolidColorBrush(Color.FromRgb(118, 176, 65)).ToImmutable();
    private static readonly IBrush BusyBrush = new SolidColorBrush(Color.FromRgb(171, 35, 70)).ToImmutable();
    private static readonly IBrush TravelBrush = new SolidColorBrush(Color.FromRgb(163, 103, 220)).ToImmutable();

    private static readonly Dictionary<string, IImage> Icons = new();

    internal static void InitializeUserIcons(IResourceHost resourceHost) {
      foreach (var name in new[] {
              "present", "busy", "unavailable", "travel", "usericon_male1", "usericon_female1", "usericon_male2",
              "usericon_female2", "usericon_male3", "usericon_female3", "usericon_male4", "usericon_female4",
              "usericon_male5", "usericon_female5", "showChildren", "hideChildren", "showParent", "hideParent"
          }) {
        if (resourceHost.TryFindResource(name, out var result) && result is IImage image) {
          Icons[name] = image;
        }
      }
    }

    internal Employee employee;
    private RectD layout;
    private double zoom;
    private readonly INode node;

    public EmployeeViewModel(Employee employee, RectD layout, double zoom, INode node) {
      this.node = node;
      this.employee = employee;
      this.layout = layout;
      this.zoom = zoom;
    }

    public bool IsDetailsView => zoom >= 1;

    public bool IsIntermediateView => zoom is >= 0.5 and < 1;

    public bool IsOverviewView => zoom < 0.5;

    public string? Position => employee.Position;

    public string? DisplayPosition => employee.Position?.ToUpper();

    public string? Name => employee.Name;

    public string? ShortName => employee.Name != null ? Regex.Replace(employee.Name, @"^(.)(\S*)(.*)$", "$1.$3") : null;

    public string? Email => employee.Email;

    public string? Phone => employee.Phone;

    public string? Fax => employee.Fax;

    public string? BusinessUnit => employee.BusinessUnit;

    public bool? Assistant => employee.Assistant;

    public string? Status => employee.Status;

    public IBrush StatusBrush =>
        Status switch {
            "present" => PresentBrush,
            "busy" => BusyBrush,
            "travel" => TravelBrush,
            _ => DefaultBrush,
        };

    public string? StatusText => Status is not null ? CultureInfo.CurrentCulture.TextInfo.ToTitleCase(Status) : null;

    public IImage? StatusImage => Status is not null ? Icons.GetValueOrDefault(Status) : null;

    public double AccentStripHeight => IsOverviewView ? layout.Height : IsDetailsView ? 5 : 10;

    public string? Icon => employee.Icon;

    public IImage? IconImage => Icon is not null ? Icons.GetValueOrDefault(Icon) : null;

    public List<Employee>? Subordinates => employee.Subordinates;

    public Employee? Parent => employee.Parent;

    public INode Node => node;

    public IImage? ShowChildrenImage => Icons.GetValueOrDefault("showChildren");
    public IImage? HideChildrenImage => Icons.GetValueOrDefault("hideChildren");
    public IImage? ShowParentImage => Icons.GetValueOrDefault("showParent");
    public IImage? HideParentImage => Icons.GetValueOrDefault("hideParent");

    public event PropertyChangedEventHandler? PropertyChanged;

    internal void Update(Employee employee, RectD layout, double zoom) {
      bool employeeChanged = this.employee != employee;
      this.employee = employee;
      bool layoutChanged = this.layout != layout;
      this.layout = layout;
      bool zoomChanged = this.zoom != zoom;
      this.zoom = zoom;
      if (employeeChanged) {
        PropertyChanged?.Invoke(this, new(null));
      } else {
        if (zoomChanged) {
          PropertyChanged?.Invoke(this, new(nameof(IsDetailsView)));
          PropertyChanged?.Invoke(this, new(nameof(IsOverviewView)));
          PropertyChanged?.Invoke(this, new(nameof(AccentStripHeight)));
          PropertyChanged?.Invoke(this, new(nameof(IsIntermediateView)));
        }
      }
    }
  }
}
