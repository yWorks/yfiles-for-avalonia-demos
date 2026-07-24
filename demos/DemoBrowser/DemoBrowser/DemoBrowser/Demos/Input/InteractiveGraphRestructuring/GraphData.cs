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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.InteractiveGraphRestructuring;

public sealed class NodeData
{
  public int Id { get; set; }

  public double X { get; set; }

  public double Y { get; set; }
}

public sealed class EdgeData
{
  public int Id { get; set; }

  public int Source { get; set; }

  public int Target { get; set; }

  public PointD[] Bends { get; set; } = [];
}

public static class GraphData
{
  public static readonly NodeData[] NodesSource = [
      new() { Id = 0, X = 570, Y = 0 },
      new() { Id = 1, X = 217.5, Y = 60 },
      new() { Id = 2, X = 817.5, Y = 60 },
      new() { Id = 3, X = 375, Y = 120 },
      new() { Id = 4, X = 127.5, Y = 120 },
      new() { Id = 5, X = 1057.5, Y = 120 },
      new() { Id = 6, X = 712.5, Y = 120 },
      new() { Id = 7, X = 375, Y = 180 },
      new() { Id = 8, X = 547.5, Y = 180 },
      new() { Id = 9, X = 1050, Y = 180 },
      new() { Id = 10, X = 1140, Y = 180 },
      new() { Id = 11, X = 405, Y = 240 },
      new() { Id = 12, X = 315, Y = 240 },
      new() { Id = 13, X = 495, Y = 240 },
      new() { Id = 14, X = 570, Y = 240 },
      new() { Id = 15, X = 1005, Y = 240 },
      new() { Id = 16, X = 1095, Y = 240 },
      new() { Id = 17, X = 315, Y = 300 },
      new() { Id = 18, X = 375, Y = 300 },
      new() { Id = 19, X = 435, Y = 300 },
      new() { Id = 20, X = 1065, Y = 300 },
      new() { Id = 21, X = 1125, Y = 300 },
      new() { Id = 22, X = 540, Y = 300 },
      new() { Id = 23, X = 600, Y = 300 },
      new() { Id = 24, X = 787.5, Y = 180 },
      new() { Id = 25, X = 870, Y = 240 },
      new() { Id = 26, X = 697.5, Y = 240 },
      new() { Id = 27, X = 697.5, Y = 300 },
      new() { Id = 28, X = 862.5, Y = 300 },
      new() { Id = 29, X = 930, Y = 300 },
      new() { Id = 30, X = 645, Y = 360 },
      new() { Id = 31, X = 720, Y = 360 },
      new() { Id = 32, X = 810, Y = 360 },
      new() { Id = 33, X = 885, Y = 360 },
      new() { Id = 34, X = 855, Y = 420 },
      new() { Id = 35, X = 915, Y = 420 },
      new() { Id = 36, X = 690, Y = 420 },
      new() { Id = 37, X = 750, Y = 420 },
      new() { Id = 38, X = 127.5, Y = 180 },
      new() { Id = 39, X = 202.5, Y = 240 },
      new() { Id = 40, X = 52.5, Y = 240 },
      new() { Id = 41, X = 52.5, Y = 300 },
      new() { Id = 42, X = 180, Y = 300 },
      new() { Id = 43, X = 255, Y = 300 },
      new() { Id = 44, X = 0, Y = 360 },
      new() { Id = 45, X = 75, Y = 360 },
      new() { Id = 46, X = 150, Y = 360 },
      new() { Id = 47, X = 210, Y = 360 },
      new() { Id = 48, X = 45, Y = 420 },
      new() { Id = 49, X = 105, Y = 420 },
      new() { Id = 50, X = 1125, Y = 360 },
      new() { Id = 51, X = 1125, Y = 420 },
      new() { Id = 52, X = 1005, Y = 300 },
      new() { Id = 53, X = 1005, Y = 360 },
      new() { Id = 54, X = 975, Y = 420 },
      new() { Id = 55, X = 1035, Y = 420 }
  ];

  public static readonly EdgeData[] EdgesSource = [
      new() { Id = 0, Source = 0, Target = 1, Bends = [new(585, 45), new(232.5, 45)] },
      new() { Id = 1, Source = 3, Target = 7, Bends = [] },
      new() { Id = 2, Source = 0, Target = 2, Bends = [new(585, 45), new(832.5, 45)] },
      new() { Id = 3, Source = 2, Target = 6, Bends = [new(832.5, 105), new(727.5, 105)] },
      new() { Id = 4, Source = 6, Target = 8, Bends = [new(727.5, 165), new(562.5, 165)] },
      new() { Id = 5, Source = 2, Target = 5, Bends = [new(832.5, 105), new(1072.5, 105)] },
      new() { Id = 6, Source = 5, Target = 9, Bends = [new(1072.5, 165), new(1065, 165)] },
      new() { Id = 7, Source = 5, Target = 10, Bends = [new(1072.5, 165), new(1155, 165)] },
      new() { Id = 8, Source = 7, Target = 12, Bends = [new(390, 225), new(330, 225)] },
      new() { Id = 9, Source = 7, Target = 11, Bends = [new(390, 225), new(420, 225)] },
      new() { Id = 10, Source = 8, Target = 13, Bends = [new(562.5, 225), new(510, 225)] },
      new() { Id = 11, Source = 8, Target = 14, Bends = [new(562.5, 225), new(585, 225)] },
      new() { Id = 12, Source = 9, Target = 15, Bends = [new(1065, 225), new(1020, 225)] },
      new() { Id = 13, Source = 9, Target = 16, Bends = [new(1065, 225), new(1110, 225)] },
      new() { Id = 14, Source = 12, Target = 17, Bends = [] },
      new() { Id = 15, Source = 11, Target = 18, Bends = [new(420, 285), new(390, 285)] },
      new() { Id = 16, Source = 11, Target = 19, Bends = [new(420, 285), new(450, 285)] },
      new() { Id = 17, Source = 16, Target = 20, Bends = [new(1110, 285), new(1080, 285)] },
      new() { Id = 18, Source = 16, Target = 21, Bends = [new(1110, 285), new(1140, 285)] },
      new() { Id = 19, Source = 14, Target = 22, Bends = [new(585, 285), new(555, 285)] },
      new() { Id = 20, Source = 14, Target = 23, Bends = [new(585, 285), new(615, 285)] },
      new() { Id = 21, Source = 24, Target = 26, Bends = [new(802.5, 225), new(712.5, 225)] },
      new() { Id = 22, Source = 26, Target = 27, Bends = [] },
      new() { Id = 23, Source = 24, Target = 25, Bends = [new(802.5, 225), new(885, 225)] },
      new() { Id = 24, Source = 25, Target = 28, Bends = [new(885, 285), new(877.5, 285)] },
      new() { Id = 25, Source = 25, Target = 29, Bends = [new(885, 285), new(945, 285)] },
      new() { Id = 26, Source = 27, Target = 30, Bends = [new(712.5, 345), new(660, 345)] },
      new() { Id = 27, Source = 27, Target = 31, Bends = [new(712.5, 345), new(735, 345)] },
      new() { Id = 28, Source = 28, Target = 32, Bends = [new(877.5, 345), new(825, 345)] },
      new() { Id = 29, Source = 28, Target = 33, Bends = [new(877.5, 345), new(900, 345)] },
      new() { Id = 30, Source = 33, Target = 34, Bends = [new(900, 405), new(870, 405)] },
      new() { Id = 31, Source = 33, Target = 35, Bends = [new(900, 405), new(930, 405)] },
      new() { Id = 32, Source = 31, Target = 36, Bends = [new(735, 405), new(705, 405)] },
      new() { Id = 33, Source = 31, Target = 37, Bends = [new(735, 405), new(765, 405)] },
      new() { Id = 34, Source = 6, Target = 24, Bends = [new(727.5, 165), new(802.5, 165)] },
      new() { Id = 35, Source = 38, Target = 40, Bends = [new(142.5, 225), new(67.5, 225)] },
      new() { Id = 36, Source = 40, Target = 41, Bends = [] },
      new() { Id = 37, Source = 38, Target = 39, Bends = [new(142.5, 225), new(217.5, 225)] },
      new() { Id = 38, Source = 39, Target = 42, Bends = [new(217.5, 285), new(195, 285)] },
      new() { Id = 39, Source = 39, Target = 43, Bends = [new(217.5, 285), new(270, 285)] },
      new() { Id = 40, Source = 41, Target = 44, Bends = [new(67.5, 345), new(15, 345)] },
      new() { Id = 41, Source = 41, Target = 45, Bends = [new(67.5, 345), new(90, 345)] },
      new() { Id = 42, Source = 42, Target = 46, Bends = [new(195, 345), new(165, 345)] },
      new() { Id = 43, Source = 42, Target = 47, Bends = [new(195, 345), new(225, 345)] },
      new() { Id = 44, Source = 45, Target = 48, Bends = [new(90, 405), new(60, 405)] },
      new() { Id = 45, Source = 45, Target = 49, Bends = [new(90, 405), new(120, 405)] },
      new() { Id = 46, Source = 4, Target = 38, Bends = [] },
      new() { Id = 47, Source = 1, Target = 4, Bends = [new(232.5, 105), new(142.5, 105)] },
      new() { Id = 48, Source = 1, Target = 3, Bends = [new(232.5, 105), new(390, 105)] },
      new() { Id = 49, Source = 21, Target = 50, Bends = [] },
      new() { Id = 50, Source = 50, Target = 51, Bends = [] },
      new() { Id = 51, Source = 15, Target = 52, Bends = [] },
      new() { Id = 52, Source = 52, Target = 53, Bends = [] },
      new() { Id = 53, Source = 53, Target = 54, Bends = [new(1020, 405), new(990, 405)] },
      new() { Id = 54, Source = 53, Target = 55, Bends = [new(1020, 405), new(1050, 405)] }
  ];
}
