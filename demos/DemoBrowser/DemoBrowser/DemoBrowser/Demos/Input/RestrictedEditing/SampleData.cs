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

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Input.RestrictedEditing;

public class RestrictedNodeData
{
  public int Id { get; set; }

  public double X { get; set; }

  public double Y { get; set; }

  public double Width { get; set; }

  public double Height { get; set; }

  public int? Parent { get; set; }
}

public class RestrictedGroupData
{
  public int Id { get; set; }

  public double X { get; set; }

  public double Y { get; set; }

  public double Width { get; set; }

  public double Height { get; set; }

  public int? Parent { get; set; }
}

public class RestrictedEdgeData
{
  public int Id { get; set; }

  public int Src { get; set; }

  public int Tgt { get; set; }

  public PointD[] Bends { get; set; } = [];
}

public static class SampleData
{
  public static readonly RestrictedNodeData[] Nodes = [
      new() {
          Id = 0,
          X = 151.25,
          Y = -20,
          Width = 30,
          Height = 30
      },
      new() {
          Id = 1,
          X = 151.25,
          Y = 30,
          Width = 30,
          Height = 30
      },
      new() {
          Id = 2,
          X = 185,
          Y = 619,
          Width = 30,
          Height = 30
      },
      new() {
          Id = 4,
          X = 57.5,
          Y = 494,
          Width = 30,
          Height = 30,
          Parent = 3
      },
      new() {
          Id = 5,
          X = 125,
          Y = 494,
          Width = 30,
          Height = 30,
          Parent = 3
      },
      new() {
          Id = 6,
          X = 125,
          Y = 569,
          Width = 30,
          Height = 30,
          Parent = 3
      },
      new() {
          Id = 7,
          X = 185,
          Y = 494,
          Width = 30,
          Height = 30,
          Parent = 3
      },
      new() {
          Id = 8,
          X = 185,
          Y = 569,
          Width = 30,
          Height = 30,
          Parent = 3
      },
      new() {
          Id = 9,
          X = 5,
          Y = 569,
          Width = 30,
          Height = 30,
          Parent = 3
      },
      new() {
          Id = 10,
          X = 65,
          Y = 569,
          Width = 30,
          Height = 30,
          Parent = 3
      },
      new() {
          Id = 12,
          X = 151.25,
          Y = 103,
          Width = 30,
          Height = 30,
          Parent = 11
      },
      new() {
          Id = 13,
          X = 185,
          Y = 178,
          Width = 30,
          Height = 30,
          Parent = 11
      },
      new() {
          Id = 14,
          X = 117.5,
          Y = 178,
          Width = 30,
          Height = 30,
          Parent = 11
      },
      new() {
          Id = 15,
          X = 60,
          Y = 311,
          Width = 30,
          Height = 30,
          Parent = 11
      },
      new() {
          Id = 16,
          X = 125,
          Y = 361,
          Width = 30,
          Height = 30,
          Parent = 11
      },
      new() {
          Id = 17,
          X = 125,
          Y = 411,
          Width = 30,
          Height = 30,
          Parent = 11
      },
      new() {
          Id = 19,
          X = 125,
          Y = 261,
          Width = 30,
          Height = 30,
          Parent = 18
      },
      new() {
          Id = 20,
          X = 125,
          Y = 311,
          Width = 30,
          Height = 30,
          Parent = 18
      },
      new() {
          Id = 21,
          X = 185,
          Y = 311,
          Width = 30,
          Height = 30,
          Parent = 18
      },
      new() {
          Id = 22,
          X = 185,
          Y = 261,
          Width = 30,
          Height = 30,
          Parent = 18
      }
  ];

  public static readonly RestrictedGroupData[] Groups = [
      new() {
          Id = 3,
          X = -4,
          Y = 467,
          Width = 228,
          Height = 141
      },
      new() {
          Id = 11,
          X = 51,
          Y = 76,
          Width = 181,
          Height = 374
      },
      new() {
          Id = 18,
          X = 115,
          Y = 234,
          Width = 110,
          Height = 119,
          Parent = 11
      }
  ];

  public static readonly RestrictedEdgeData[] Edges = [
      new() { Id = 0, Src = 7, Tgt = 8 },
      new() { Id = 1, Src = 5, Tgt = 6 },
      new() { Id = 2, Src = 4, Tgt = 9, Bends = [new(65, 534), new(20, 554)] },
      new() { Id = 3, Src = 4, Tgt = 10, Bends = [new(80, 534)] },
      new() { Id = 4, Src = 19, Tgt = 20 },
      new() { Id = 5, Src = 22, Tgt = 21 },
      new() { Id = 6, Src = 12, Tgt = 14, Bends = [new(158.75, 143), new(132.5, 163)] },
      new() { Id = 7, Src = 14, Tgt = 15, Bends = [new(125, 218), new(75, 238)] },
      new() { Id = 8, Src = 12, Tgt = 13, Bends = [new(173.75, 143), new(200, 163)] },
      new() { Id = 9, Src = 14, Tgt = 19, Bends = [new(140, 218)] },
      new() { Id = 10, Src = 13, Tgt = 22 },
      new() { Id = 11, Src = 20, Tgt = 16 },
      new() { Id = 12, Src = 16, Tgt = 17 },
      new() { Id = 13, Src = 0, Tgt = 1 },
      new() { Id = 14, Src = 1, Tgt = 12 },
      new() { Id = 15, Src = 17, Tgt = 4, Bends = [new(130, 451), new(72.5, 471)] },
      new() { Id = 16, Src = 17, Tgt = 7, Bends = [new(150, 451), new(200, 471)] },
      new() { Id = 17, Src = 17, Tgt = 5 },
      new() { Id = 18, Src = 8, Tgt = 2 }
  ];
}
