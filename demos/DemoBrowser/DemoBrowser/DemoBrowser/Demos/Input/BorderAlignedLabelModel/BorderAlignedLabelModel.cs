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
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.BorderAlignedLabelModel;

/// <summary>
///   Custom <see cref="ILabelModel"/> that positions labels around the circumference of a node.
///   Supports both continuous and discrete (snapping) label positions.
/// </summary>
public class BorderAlignedLabelModel : ILabelModel
{
  /// <summary>
  ///   The number of discrete label positions around the border.
  ///   A value of 0 means continuous label positions are used.
  /// </summary>
  public int CandidateCount { get; set; } = 8;

  /// <summary>
  ///   The distance between the label and the node border.
  /// </summary>
  public double Offset { get; set; } = 0;

  /// <summary>
  ///   Calculates the actual geometry of the label in world coordinates based on the parameter's ratio.
  ///   The ratio encodes the counterclockwise angle on the node's circumference.
  /// </summary>
  public IOrientedRectangle GetGeometry(ILabel label, ILabelModelParameter layoutParameter) {
    if (label.Owner is INode ownerNode && layoutParameter is BorderAlignedLabelModelParameter param) {
      var center = ownerNode.Layout.GetCenter();
      var radius = Math.Max(ownerNode.Layout.Width, ownerNode.Layout.Height) * 0.5;
      var angle = param.Ratio * Math.PI * 2;
      var x = Math.Sin(angle);
      var y = Math.Cos(angle);
      var upX = -y;
      var upY = x;
      var result = new OrientedRectangle();
      result.SetUpVector(upX, upY);
      result.Size = label.PreferredSize;
      var scale = Offset + radius + label.PreferredSize.Height * 0.5;
      result.SetCenter(new PointD(center.X + upX * scale, center.Y + upY * scale));
      return result;
    }
    return OrientedRectangle.Empty;
  }

  /// <summary>Creates a parameter for the given ratio (0..1 encodes a full revolution).</summary>
  public BorderAlignedLabelModelParameter CreateParameter(double ratio) {
    return new BorderAlignedLabelModelParameter(this, ratio);
  }

  /// <inheritdoc/>
  public ILookup GetContext(ILabel label) => new BorderAlignedLabelModelLookup(label, this);
}

/// <summary>
///   Parameter for <see cref="BorderAlignedLabelModel"/> storing the angle as a ratio (0..1).
/// </summary>
public sealed class BorderAlignedLabelModelParameter : ILabelModelParameter
{
  private readonly BorderAlignedLabelModel model;

  public BorderAlignedLabelModelParameter(BorderAlignedLabelModel model, double ratio) {
    this.model = model;
    Ratio = ratio;
  }

  /// <summary>The position as a fraction of the full circumference (0..1).</summary>
  public double Ratio { get; }

  /// <inheritdoc/>
  public ILabelModel Model => model;

  /// <inheritdoc/>
  public object Clone() => this;
}

/// <summary>
///   Lookup context returned by <see cref="BorderAlignedLabelModel.GetContext"/>.
/// </summary>
/// <remarks>
///   Implements <see cref="ILabelModelParameterProvider"/> (for discrete candidates)
///   and <see cref="ILabelModelParameterFinder"/> (for continuous dragging).
/// </remarks>
internal class BorderAlignedLabelModelLookup : ILookup, ILabelModelParameterProvider, ILabelModelParameterFinder
{
  private readonly BorderAlignedLabelModel model;
  private readonly INode labelOwner;

  public BorderAlignedLabelModelLookup(ILabel label, BorderAlignedLabelModel model) {
    if (label.Owner == null) {
      throw new InvalidOperationException("The label has no valid owner.");
    }
    if (label.Owner is not INode labelOwner) {
      throw new InvalidOperationException("This model supports only node labels.");
    }
    this.labelOwner = labelOwner;
    this.model = model;
  }

  public object? Lookup(Type T) {
    if (T == typeof(ILabelModelParameterProvider) && model.CandidateCount > 0) {
      return this;
    }
    if (T == typeof(ILabelModelParameterFinder)) {
      return this;
    }
    return null;
  }

  /// <summary>Returns discrete candidate parameters evenly spaced around the border.</summary>
  public IEnumerable<ILabelModelParameter> GetParameters() {
    var parameters = new List<ILabelModelParameter>();
    for (int i = 0; i < this.model.CandidateCount; i++) {
      parameters.Add(this.model.CreateParameter((double) i / this.model.CandidateCount));
    }
    return parameters;
  }

  /// <summary>
  ///   Finds the parameter whose angle best matches the given label layout's center
  ///   relative to the node center.
  /// </summary>
  public ILabelModelParameter FindBestParameter(IOrientedRectangle layout) {
    var ownerCenter = labelOwner.Layout.GetCenter();
    var dx = layout.GetCenter().X - ownerCenter.X;
    var dy = layout.GetCenter().Y - ownerCenter.Y;
    var length = Math.Sqrt(dx * dx + dy * dy);
    double dirX, dirY;
    if (length > 0) {
      dirX = dx / length;
      dirY = dy / length;
    } else {
      dirX = 0;
      dirY = 1;
    }
    var ratio = Math.Atan2(dirY, -dirX) / (Math.PI * 2);
    return model.CreateParameter(ratio);
  }
}
