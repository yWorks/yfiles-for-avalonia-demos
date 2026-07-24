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

using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.PortLocationModels;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.PortCandidateProvider;

/// <summary>
///   Custom <see cref="IPortLocationModel"/> that places ports on the shape boundary of a node.
/// </summary>
/// <remarks>
///   When the user drags to a location, <see cref="CreateParameter"/> projects that location
///   onto the node's shape outline using a ray intersection.
/// </remarks>
public class ShapeBoundaryPortLocationModel : IPortLocationModel
{
  /// <summary>
  ///   Returns the absolute world position of a port described by the given parameter.
  /// </summary>
  /// <remarks>
  ///   The parameter stores a relative location within the node's bounding box, which
  ///   is then scaled to world coordinates.
  /// </remarks>
  public PointD GetLocation(IPort port, IPortLocationModelParameter locationParameter) {
    if (locationParameter is ShapeBoundaryPortLocationModelParameter param && port.Owner is INode node) {
      var layout = node.Layout;
      return new PointD(layout.X + param.Location.X * layout.Width, layout.Y + param.Location.Y * layout.Height);
    }
    return PointD.Origin;
  }

  /// <summary>
  ///   Creates a parameter that best matches the given absolute world location.
  /// </summary>
  /// <remarks>
  ///   Projects the location onto the shape boundary via a ray from the node center
  ///   through the target location.
  /// </remarks>
  public IPortLocationModelParameter CreateParameter(IPortOwner owner, PointD location) {
    if (owner is not INode node) {
      return CreateCustomParameter(PointD.Origin);
    }
    var layout = node.Layout;
    var center = layout.GetCenter();
    var style = node.Style;
    var outline = style.Renderer.GetShapeGeometry(node, style)?.GetOutline();

    if (outline != null) {
      var ray = location - center;
      // Move intersection slightly inside the outline to ensure edge cropping always works
      var t = outline.FindRayIntersection(center, ray) * 0.9999;
      if (!double.IsPositiveInfinity(t)) {
        var ip = new PointD(center.X + ray.X * t, center.Y + ray.Y * t);
        return CreateCustomParameter(new PointD((ip.X - layout.X) / layout.Width, (ip.Y - layout.Y) / layout.Height));
      }
    }
    return CreateCustomParameter(center);
  }

  /// <summary>
  ///   Creates a <see cref="ShapeBoundaryPortLocationModelParameter"/> for the given
  ///   relative location within the node's bounding box.
  /// </summary>
  public ShapeBoundaryPortLocationModelParameter CreateCustomParameter(PointD location) {
    return new ShapeBoundaryPortLocationModelParameter(this, location);
  }

  /// <summary>Returns an empty lookup context.</summary>
  public ILookup GetContext(IPort port) => Lookups.Empty;
}

/// <summary>
///   Parameter for <see cref="ShapeBoundaryPortLocationModel"/> that stores the port
///   location as relative coordinates within the node's bounding box (0..1 each axis).
/// </summary>
public sealed class ShapeBoundaryPortLocationModelParameter : IPortLocationModelParameter
{
  private readonly ShapeBoundaryPortLocationModel owner;

  public ShapeBoundaryPortLocationModelParameter(ShapeBoundaryPortLocationModel owner, PointD location) {
    this.owner = owner;
    Location = location;
  }

  /// <summary>Relative location within the node's bounding box (values in 0..1).</summary>
  public PointD Location { get; }

  /// <inheritdoc/>
  public IPortLocationModel Model => owner;

  /// <inheritdoc/>
  public object Clone() => this;
}
