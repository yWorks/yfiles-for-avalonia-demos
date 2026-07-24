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
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.PortLocationModels;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.CustomPortModel;

/// <summary>
///   Symbolic constants for the five supported port locations.
/// </summary>
public enum PortLocation
{
  Center = 0,
  Top = 1,
  Bottom = 2,
  Right = 3,
  Left = 4
}

/// <summary>
///   Custom implementation of <see cref="IPortLocationModel"/> that provides five discrete port
///   locations: one at the node center and one at each side.
/// </summary>
public class CustomNodePortLocationModel : IPortLocationModel
{
  public double Inset { get; }

  public CustomNodePortLocationModel(double inset = 0) {
    Inset = inset;
  }

  /// <inheritdoc/>
  public PointD GetLocation(IPort port, IPortLocationModelParameter locationParameter) {
    if (locationParameter is CustomNodePortLocationModelParameter param && port.Owner is INode ownerNode) {
      var layout = ownerNode.Layout;
      switch (param.Location) {
        case PortLocation.Center:
          return layout.GetCenter();
        case PortLocation.Top:
          return new PointD(layout.X + layout.Width / 2, layout.Y + Inset);
        case PortLocation.Bottom:
          return new PointD(layout.X + layout.Width / 2, layout.Y + layout.Height - Inset);
        case PortLocation.Right:
          return new PointD(layout.X + layout.Width - Inset, layout.Y + layout.Height / 2);
        case PortLocation.Left:
          return new PointD(layout.X + Inset, layout.Y + layout.Height / 2);
        default:
          throw new ArgumentException("Unknown PortLocation");
      }
    }
    return PointD.Origin;
  }

  /// <inheritdoc/>
  public IPortLocationModelParameter CreateParameter(IPortOwner owner, PointD location) {
    if (owner is INode ownerNode) {
      var center = ownerNode.Layout.GetCenter();
      var dx = location.X - center.X;
      var dy = location.Y - center.Y;
      var vectorLength = Math.Sqrt(dx * dx + dy * dy);
      var minSize = Math.Min(ownerNode.Layout.Width, ownerNode.Layout.Height);
      if (vectorLength < 0.25 * minSize) {
        return CreateCustomParameter(PortLocation.Center);
      }
      if (Math.Abs(dx) > Math.Abs(dy)) {
        return CreateCustomParameter(dx > 0 ? PortLocation.Right : PortLocation.Left);
      }
      return CreateCustomParameter(dy > 0 ? PortLocation.Bottom : PortLocation.Top);
    }
    return CreateCustomParameter(PortLocation.Center);
  }

  /// <summary>
  ///   Factory method that creates a parameter for the given port location.
  /// </summary>
  public CustomNodePortLocationModelParameter CreateCustomParameter(PortLocation location) {
    return new CustomNodePortLocationModelParameter(this, location);
  }

  /// <inheritdoc/>
  public ILookup GetContext(IPort port) => Lookups.Empty;
}

/// <summary>
///   Custom implementation of <see cref="IPortLocationModelParameter"/> for
///   <see cref="CustomNodePortLocationModel"/>.
/// </summary>
public class CustomNodePortLocationModelParameter : IPortLocationModelParameter
{
  public PortLocation Location { get; }

  private readonly CustomNodePortLocationModel owner;

  public CustomNodePortLocationModelParameter(CustomNodePortLocationModel owner, PortLocation location) {
    this.owner = owner;
    Location = location;
  }

  /// <inheritdoc/>
  public IPortLocationModel Model => owner;

  /// <inheritdoc/>
  public object Clone() => this;
}
