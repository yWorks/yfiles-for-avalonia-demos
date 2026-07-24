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
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.Styles;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.ReshapeHandleProvider;

/// <summary>
///   An <see cref="IReshapeHandleProvider"/> for <see cref="IPort"/>s using
///   <see cref="ShapePortStyle"/>. Provides handles at corners normally, and at all border positions
///   when the Shift key is held.
/// </summary>
public class PortReshapeHandleProvider : IReshapeHandleProvider
{
  private readonly IPort _port;
  private readonly ShapePortStyle _portStyle;
  private readonly SizeD _minimumSize;
  private readonly Func<bool> _isShiftPressed;

  public PortReshapeHandleProvider(IPort port, ShapePortStyle portStyle, SizeD minimumSize, Func<bool> isShiftPressed) {
    _port = port;
    _portStyle = portStyle;
    _minimumSize = minimumSize;
    _isShiftPressed = isShiftPressed;
  }

  /// <summary>
  ///   Returns <see cref="HandlePositions.Border"/> when Shift is held (exposing side handles),
  ///   otherwise returns <see cref="HandlePositions.Corners"/>.
  /// </summary>
  public HandlePositions GetAvailableHandles(IInputModeContext context) =>
      _isShiftPressed() ? HandlePositions.Border : HandlePositions.Corners;

  public IHandle GetHandle(IInputModeContext context, HandlePositions position) =>
      new PortReshapeHandle(context, _port, _portStyle, position, _minimumSize);
}
