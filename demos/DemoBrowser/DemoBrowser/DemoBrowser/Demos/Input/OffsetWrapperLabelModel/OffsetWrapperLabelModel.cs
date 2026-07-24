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
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Utils;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.OffsetWrapperLabelModel;

/// <summary>
///   Custom ILabelModel that provides label positions with an adjustable offset relative
///   to a wrapped label model parameter.
/// </summary>
public sealed class OffsetWrapperLabelModel : ILabelModel
{
  public double WorldOffset { get; }

  public OffsetWrapperLabelModel(double worldOffset = 0) {
    WorldOffset = worldOffset;
  }

  public IOrientedRectangle GetGeometry(ILabel label, ILabelModelParameter layoutParameter) {
    var wrapped = (OffsetWrapperLabelModelParameter) layoutParameter;
    var innerModel = wrapped.WrappedModelParameter.Model;
    var innerLayout = innerModel.GetGeometry(label, wrapped.WrappedModelParameter);

    // Copy the inner layout into a mutable rectangle and apply the offset in the up-vector direction
    var mutableLayout = new OrientedRectangle(innerLayout);
    mutableLayout.MoveBy(innerLayout.UpX * WorldOffset, innerLayout.UpY * WorldOffset);
    return mutableLayout;
  }

  public ILookup GetContext(ILabel label) {
    if (label.LayoutParameter is OffsetWrapperLabelModelParameter wrapped) {
      return new OffsetWrapperLabelModelContext(label, this, wrapped);
    }

    return Lookups.Empty;
  }

  public class OffsetWrapperLabelModelContext : ILookup, ILabelModelParameterProvider, ILabelModelParameterFinder
  {
    private readonly OffsetWrapperLabelModel offsetWrapperLabelModel;
    private readonly ILabelModelParameterProvider? wrappedParameterProvider;
    private readonly ILabelModelParameterFinder? wrappedParameterFinder;

    public OffsetWrapperLabelModelContext(
        ILabel label,
        OffsetWrapperLabelModel offsetWrapperLabelModel,
        OffsetWrapperLabelModelParameter wrapped) {
      this.offsetWrapperLabelModel = offsetWrapperLabelModel;

      // check if the wrapped label model provides ILabelModelParameterProvider and ILabelModelParameterFinder
      // that can be wrapped
      var wrappedContext = wrapped.WrappedModelParameter.Model.GetContext(label);
      wrappedParameterProvider = wrappedContext .Lookup<ILabelModelParameterProvider>();
      wrappedParameterFinder = wrappedContext.Lookup<ILabelModelParameterFinder>();
    }

    public IEnumerable<ILabelModelParameter> GetParameters() {
      return wrappedParameterProvider!.GetParameters().Select(p =>
          new OffsetWrapperLabelModelParameter(offsetWrapperLabelModel, p));
    }

    public ILabelModelParameter FindBestParameter(IOrientedRectangle layout) {
      // Reverse the offset before asking the inner finder for its best parameter
      var worldOffset = offsetWrapperLabelModel.WorldOffset;
      var innerLayout = new OrientedRectangle(layout);
      innerLayout.MoveBy(- layout.UpX * worldOffset, - layout.UpY * worldOffset);
      var innerParam = wrappedParameterFinder!.FindBestParameter(innerLayout);
      return new OffsetWrapperLabelModelParameter(offsetWrapperLabelModel, innerParam);
    }

    public object? Lookup(Type type) {
      if (type == typeof(ILabelModelParameterProvider) && wrappedParameterProvider != null) {
        return this;
      } else if (type == typeof(ILabelModelParameterFinder) && wrappedParameterFinder != null) {
        return this;
      } else {
        return null;
      }
    }
  }

  public ILabelModelParameter CreateParameter(ILabelModelParameter innerParameter) {
    return new OffsetWrapperLabelModelParameter(this, innerParameter);
  }
}

/// <summary>
///   ILabelModelParameter that wraps another parameter and applies an offset via OffsetWrapperLabelModel.
/// </summary>
public sealed class OffsetWrapperLabelModelParameter : ILabelModelParameter
{
  private readonly OffsetWrapperLabelModel model;

  public ILabelModelParameter WrappedModelParameter { get; }

  public ILabelModel Model => model;

  public OffsetWrapperLabelModelParameter(OffsetWrapperLabelModel model, ILabelModelParameter wrappedModelParameter) {
    this.model = model;
    WrappedModelParameter = wrappedModelParameter;
  }

  public object Clone() {
    var inner = (ILabelModelParameter) WrappedModelParameter.Clone();
    return ReferenceEquals(inner, WrappedModelParameter) ? this : new OffsetWrapperLabelModelParameter(model, inner);
  }
}
