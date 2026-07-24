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
using System.Threading.Tasks;
using yWorks.Controls.Input;
using yWorks.Graph;
using yWorks.Layout;
using yWorks.Layout.Organic;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.LayoutFeatures.OrganicConstraints;

[Demo("Organic Constraints", "Demos/LayoutFeatures")]
public class OrganicConstraintsDemo : DemoAppDemoBase
{
  protected override async Task OnRunAsync() {
    Toolbar.AddToggleButton("Use Constraints", async pressed => await ApplyLayout(pressed, true), true);

    graphControl.InputMode = new GraphViewerInputMode();

    DemoStyles.InitDemoStyles(graph);

    BuildGraph();

    await ApplyLayout(true, false);
  }

  private async Task ApplyLayout(bool useConstraints, bool animated) {
    if (animated) {
      await graphControl.ApplyLayoutAnimated(
          CreateLayoutAlgorithm(),
          TimeSpan.FromMilliseconds(500),
          useConstraints ? CreateLayoutData() : null);
    } else {
      graphControl.Graph.ApplyLayout(CreateLayoutAlgorithm(), useConstraints ? CreateLayoutData() : null);
      await graphControl.FitGraphBounds();
    }
  }

  private ILayoutAlgorithm CreateLayoutAlgorithm() {
    return new OrganicLayout {
        Deterministic = true, DefaultPreferredEdgeLength = 80, DefaultMinimumNodeDistance = 30
    };
  }

  private LayoutData<INode, IEdge, ILabel, ILabel> CreateLayoutData() {
    var organicData = new OrganicLayoutData<INode, IEdge, ILabel, ILabel>();
    // Force nodes with "placeOnCircle" tags to lie on an ellipse
    organicData.Constraints.AddEllipse(false, 1.0).Predicate = node => "placeOnCircle".Equals(node.Tag);
    return organicData;
  }

  private void BuildGraph() {
    var highlightStyle = DemoStyles.CreateDemoNodeStyle(Themes.PaletteBlue);


    var nodes = new INode[311];
    for (int i = 0, n = nodes.Length; i < n; ++i) {
      nodes[i] = graph.CreateNode();

      if (0 == i || 17 == i || 20 == i || 26 == i || 32 == i || 36 == i || 57 == i || 61 == i || 64 == i ||
          78 == i || 81 == i || 87 == i || 92 == i || 121 == i || 131 == i || 134 == i || 135 == i || 143 == i ||
          167 == i || 171 == i || 193 == i || 210 == i || 212 == i || 223 == i || 238 == i || 245 == i || 259 == i ||
          285 == i || 287 == i || 290 == i || 296 == i || 303 == i) {
        nodes[i].Tag = "placeOnCircle";
        graph.SetStyle(nodes[i], highlightStyle);
      }
    }

    graph.CreateEdge(nodes[186], nodes[145]);
    graph.CreateEdge(nodes[145], nodes[38]);
    graph.CreateEdge(nodes[38], nodes[31]);
    graph.CreateEdge(nodes[31], nodes[108]);
    graph.CreateEdge(nodes[108], nodes[76]);
    graph.CreateEdge(nodes[76], nodes[106]);
    graph.CreateEdge(nodes[106], nodes[282]);
    graph.CreateEdge(nodes[282], nodes[297]);
    graph.CreateEdge(nodes[297], nodes[295]);
    graph.CreateEdge(nodes[295], nodes[246]);
    graph.CreateEdge(nodes[246], nodes[299]);
    graph.CreateEdge(nodes[299], nodes[39]);
    graph.CreateEdge(nodes[39], nodes[78]);
    graph.CreateEdge(nodes[78], nodes[114]);
    graph.CreateEdge(nodes[114], nodes[180]);
    graph.CreateEdge(nodes[180], nodes[187]);
    graph.CreateEdge(nodes[187], nodes[75]);
    graph.CreateEdge(nodes[75], nodes[42]);
    graph.CreateEdge(nodes[42], nodes[209]);
    graph.CreateEdge(nodes[209], nodes[12]);
    graph.CreateEdge(nodes[12], nodes[304]);
    graph.CreateEdge(nodes[304], nodes[120]);
    graph.CreateEdge(nodes[120], nodes[242]);
    graph.CreateEdge(nodes[242], nodes[70]);
    graph.CreateEdge(nodes[70], nodes[62]);
    graph.CreateEdge(nodes[62], nodes[219]);
    graph.CreateEdge(nodes[219], nodes[41]);
    graph.CreateEdge(nodes[41], nodes[152]);
    graph.CreateEdge(nodes[152], nodes[265]);
    graph.CreateEdge(nodes[265], nodes[305]);
    graph.CreateEdge(nodes[305], nodes[166]);
    graph.CreateEdge(nodes[166], nodes[237]);
    graph.CreateEdge(nodes[237], nodes[178]);
    graph.CreateEdge(nodes[178], nodes[284]);
    graph.CreateEdge(nodes[21], nodes[22]);
    graph.CreateEdge(nodes[22], nodes[306]);
    graph.CreateEdge(nodes[306], nodes[230]);
    graph.CreateEdge(nodes[230], nodes[45]);
    graph.CreateEdge(nodes[45], nodes[127]);
    graph.CreateEdge(nodes[127], nodes[33]);
    graph.CreateEdge(nodes[33], nodes[196]);
    graph.CreateEdge(nodes[196], nodes[195]);
    graph.CreateEdge(nodes[195], nodes[39]);
    graph.CreateEdge(nodes[12], nodes[303]);
    graph.CreateEdge(nodes[303], nodes[267]);
    graph.CreateEdge(nodes[267], nodes[211]);
    graph.CreateEdge(nodes[211], nodes[13]);
    graph.CreateEdge(nodes[13], nodes[159]);
    graph.CreateEdge(nodes[159], nodes[46]);
    graph.CreateEdge(nodes[46], nodes[235]);
    graph.CreateEdge(nodes[235], nodes[149]);
    graph.CreateEdge(nodes[149], nodes[157]);
    graph.CreateEdge(nodes[157], nodes[34]);
    graph.CreateEdge(nodes[103], nodes[100]);
    graph.CreateEdge(nodes[100], nodes[240]);
    graph.CreateEdge(nodes[240], nodes[269]);
    graph.CreateEdge(nodes[269], nodes[55]);
    graph.CreateEdge(nodes[55], nodes[124]);
    graph.CreateEdge(nodes[124], nodes[6]);
    graph.CreateEdge(nodes[6], nodes[246]);
    graph.CreateEdge(nodes[211], nodes[266]);
    graph.CreateEdge(nodes[266], nodes[144]);
    graph.CreateEdge(nodes[144], nodes[150]);
    graph.CreateEdge(nodes[150], nodes[189]);
    graph.CreateEdge(nodes[189], nodes[151]);
    graph.CreateEdge(nodes[151], nodes[270]);
    graph.CreateEdge(nodes[59], nodes[294]);
    graph.CreateEdge(nodes[294], nodes[213]);
    graph.CreateEdge(nodes[213], nodes[74]);
    graph.CreateEdge(nodes[74], nodes[107]);
    graph.CreateEdge(nodes[107], nodes[142]);
    graph.CreateEdge(nodes[142], nodes[301]);
    graph.CreateEdge(nodes[301], nodes[126]);
    graph.CreateEdge(nodes[126], nodes[24]);
    graph.CreateEdge(nodes[24], nodes[229]);
    graph.CreateEdge(nodes[229], nodes[193]);
    graph.CreateEdge(nodes[193], nodes[285]);
    graph.CreateEdge(nodes[285], nodes[192]);
    graph.CreateEdge(nodes[192], nodes[118]);
    graph.CreateEdge(nodes[118], nodes[4]);
    graph.CreateEdge(nodes[4], nodes[89]);
    graph.CreateEdge(nodes[89], nodes[75]);
    graph.CreateEdge(nodes[75], nodes[95]);
    graph.CreateEdge(nodes[95], nodes[18]);
    graph.CreateEdge(nodes[18], nodes[273]);
    graph.CreateEdge(nodes[273], nodes[309]);
    graph.CreateEdge(nodes[309], nodes[233]);
    graph.CreateEdge(nodes[233], nodes[50]);
    graph.CreateEdge(nodes[50], nodes[291]);
    graph.CreateEdge(nodes[291], nodes[165]);
    graph.CreateEdge(nodes[165], nodes[97]);
    graph.CreateEdge(nodes[97], nodes[184]);
    graph.CreateEdge(nodes[184], nodes[203]);
    graph.CreateEdge(nodes[203], nodes[264]);
    graph.CreateEdge(nodes[264], nodes[253]);
    graph.CreateEdge(nodes[78], nodes[245]);
    graph.CreateEdge(nodes[245], nodes[210]);
    graph.CreateEdge(nodes[210], nodes[81]);
    graph.CreateEdge(nodes[81], nodes[143]);
    graph.CreateEdge(nodes[143], nodes[259]);
    graph.CreateEdge(nodes[259], nodes[64]);
    graph.CreateEdge(nodes[64], nodes[193]);
    graph.CreateEdge(nodes[193], nodes[275]);
    graph.CreateEdge(nodes[275], nodes[251]);
    graph.CreateEdge(nodes[251], nodes[177]);
    graph.CreateEdge(nodes[177], nodes[105]);
    graph.CreateEdge(nodes[105], nodes[271]);
    graph.CreateEdge(nodes[271], nodes[267]);
    graph.CreateEdge(nodes[267], nodes[242]);
    graph.CreateEdge(nodes[242], nodes[116]);
    graph.CreateEdge(nodes[116], nodes[47]);
    graph.CreateEdge(nodes[47], nodes[99]);
    graph.CreateEdge(nodes[99], nodes[110]);
    graph.CreateEdge(nodes[110], nodes[91]);
    graph.CreateEdge(nodes[91], nodes[291]);
    graph.CreateEdge(nodes[291], nodes[164]);
    graph.CreateEdge(nodes[164], nodes[289]);
    graph.CreateEdge(nodes[289], nodes[121]);
    graph.CreateEdge(nodes[121], nodes[26]);
    graph.CreateEdge(nodes[26], nodes[290]);
    graph.CreateEdge(nodes[78], nodes[287]);
    graph.CreateEdge(nodes[287], nodes[290]);
    graph.CreateEdge(nodes[177], nodes[140]);
    graph.CreateEdge(nodes[140], nodes[16]);
    graph.CreateEdge(nodes[16], nodes[243]);
    graph.CreateEdge(nodes[243], nodes[25]);
    graph.CreateEdge(nodes[25], nodes[1]);
    graph.CreateEdge(nodes[1], nodes[9]);
    graph.CreateEdge(nodes[9], nodes[86]);
    graph.CreateEdge(nodes[86], nodes[63]);
    graph.CreateEdge(nodes[1], nodes[85]);
    graph.CreateEdge(nodes[85], nodes[56]);
    graph.CreateEdge(nodes[56], nodes[307]);
    graph.CreateEdge(nodes[307], nodes[293]);
    graph.CreateEdge(nodes[293], nodes[141]);
    graph.CreateEdge(nodes[243], nodes[182]);
    graph.CreateEdge(nodes[182], nodes[255]);
    graph.CreateEdge(nodes[261], nodes[262]);
    graph.CreateEdge(nodes[262], nodes[98]);
    graph.CreateEdge(nodes[98], nodes[260]);
    graph.CreateEdge(nodes[260], nodes[202]);
    graph.CreateEdge(nodes[202], nodes[68]);
    graph.CreateEdge(nodes[68], nodes[176]);
    graph.CreateEdge(nodes[176], nodes[113]);
    graph.CreateEdge(nodes[113], nodes[29]);
    graph.CreateEdge(nodes[29], nodes[158]);
    graph.CreateEdge(nodes[158], nodes[128]);
    graph.CreateEdge(nodes[128], nodes[300]);
    graph.CreateEdge(nodes[300], nodes[27]);
    graph.CreateEdge(nodes[27], nodes[73]);
    graph.CreateEdge(nodes[73], nodes[148]);
    graph.CreateEdge(nodes[148], nodes[181]);
    graph.CreateEdge(nodes[181], nodes[193]);
    graph.CreateEdge(nodes[208], nodes[15]);
    graph.CreateEdge(nodes[15], nodes[83]);
    graph.CreateEdge(nodes[83], nodes[284]);
    graph.CreateEdge(nodes[178], nodes[84]);
    graph.CreateEdge(nodes[84], nodes[291]);
    graph.CreateEdge(nodes[73], nodes[257]);
    graph.CreateEdge(nodes[257], nodes[207]);
    graph.CreateEdge(nodes[207], nodes[160]);
    graph.CreateEdge(nodes[160], nodes[214]);
    graph.CreateEdge(nodes[214], nodes[162]);
    graph.CreateEdge(nodes[162], nodes[3]);
    graph.CreateEdge(nodes[257], nodes[77]);
    graph.CreateEdge(nodes[77], nodes[109]);
    graph.CreateEdge(nodes[109], nodes[286]);
    graph.CreateEdge(nodes[108], nodes[19]);
    graph.CreateEdge(nodes[19], nodes[244]);
    graph.CreateEdge(nodes[244], nodes[172]);
    graph.CreateEdge(nodes[172], nodes[33]);
    graph.CreateEdge(nodes[39], nodes[245]);
    graph.CreateEdge(nodes[275], nodes[205]);
    graph.CreateEdge(nodes[205], nodes[16]);
    graph.CreateEdge(nodes[285], nodes[275]);
    graph.CreateEdge(nodes[277], nodes[137]);
    graph.CreateEdge(nodes[137], nodes[298]);
    graph.CreateEdge(nodes[298], nodes[179]);
    graph.CreateEdge(nodes[179], nodes[138]);
    graph.CreateEdge(nodes[138], nodes[79]);
    graph.CreateEdge(nodes[79], nodes[171]);
    graph.CreateEdge(nodes[171], nodes[92]);
    graph.CreateEdge(nodes[92], nodes[212]);
    graph.CreateEdge(nodes[212], nodes[135]);
    graph.CreateEdge(nodes[135], nodes[87]);
    graph.CreateEdge(nodes[87], nodes[238]);
    graph.CreateEdge(nodes[238], nodes[285]);
    graph.CreateEdge(nodes[195], nodes[280]);
    graph.CreateEdge(nodes[280], nodes[245]);
    graph.CreateEdge(nodes[245], nodes[54]);
    graph.CreateEdge(nodes[54], nodes[249]);
    graph.CreateEdge(nodes[249], nodes[225]);
    graph.CreateEdge(nodes[225], nodes[4]);
    graph.CreateEdge(nodes[4], nodes[132]);
    graph.CreateEdge(nodes[132], nodes[170]);
    graph.CreateEdge(nodes[170], nodes[256]);
    graph.CreateEdge(nodes[256], nodes[96]);
    graph.CreateEdge(nodes[96], nodes[258]);
    graph.CreateEdge(nodes[258], nodes[168]);
    graph.CreateEdge(nodes[168], nodes[209]);
    graph.CreateEdge(nodes[209], nodes[163]);
    graph.CreateEdge(nodes[163], nodes[79]);
    graph.CreateEdge(nodes[79], nodes[49]);
    graph.CreateEdge(nodes[49], nodes[179]);
    graph.CreateEdge(nodes[298], nodes[309]);
    graph.CreateEdge(nodes[309], nodes[60]);
    graph.CreateEdge(nodes[60], nodes[53]);
    graph.CreateEdge(nodes[53], nodes[32]);
    graph.CreateEdge(nodes[32], nodes[252]);
    graph.CreateEdge(nodes[252], nodes[122]);
    graph.CreateEdge(nodes[122], nodes[272]);
    graph.CreateEdge(nodes[272], nodes[175]);
    graph.CreateEdge(nodes[175], nodes[183]);
    graph.CreateEdge(nodes[183], nodes[228]);
    graph.CreateEdge(nodes[298], nodes[14]);
    graph.CreateEdge(nodes[14], nodes[254]);
    graph.CreateEdge(nodes[254], nodes[111]);
    graph.CreateEdge(nodes[111], nodes[61]);
    graph.CreateEdge(nodes[61], nodes[99]);
    graph.CreateEdge(nodes[99], nodes[231]);
    graph.CreateEdge(nodes[231], nodes[43]);
    graph.CreateEdge(nodes[43], nodes[206]);
    graph.CreateEdge(nodes[206], nodes[52]);
    graph.CreateEdge(nodes[52], nodes[69]);
    graph.CreateEdge(nodes[69], nodes[190]);
    graph.CreateEdge(nodes[190], nodes[185]);
    graph.CreateEdge(nodes[185], nodes[136]);
    graph.CreateEdge(nodes[179], nodes[279]);
    graph.CreateEdge(nodes[279], nodes[17]);
    graph.CreateEdge(nodes[17], nodes[217]);
    graph.CreateEdge(nodes[217], nodes[116]);
    graph.CreateEdge(nodes[4], nodes[236]);
    graph.CreateEdge(nodes[236], nodes[263]);
    graph.CreateEdge(nodes[263], nodes[65]);
    graph.CreateEdge(nodes[65], nodes[232]);
    graph.CreateEdge(nodes[232], nodes[64]);
    graph.CreateEdge(nodes[64], nodes[156]);
    graph.CreateEdge(nodes[156], nodes[148]);
    graph.CreateEdge(nodes[148], nodes[72]);
    graph.CreateEdge(nodes[72], nodes[274]);
    graph.CreateEdge(nodes[274], nodes[28]);
    graph.CreateEdge(nodes[28], nodes[58]);
    graph.CreateEdge(nodes[58], nodes[300]);
    graph.CreateEdge(nodes[300], nodes[129]);
    graph.CreateEdge(nodes[129], nodes[130]);
    graph.CreateEdge(nodes[130], nodes[51]);
    graph.CreateEdge(nodes[51], nodes[102]);
    graph.CreateEdge(nodes[102], nodes[155]);
    graph.CreateEdge(nodes[155], nodes[115]);
    graph.CreateEdge(nodes[95], nodes[48]);
    graph.CreateEdge(nodes[48], nodes[42]);
    graph.CreateEdge(nodes[7], nodes[40]);
    graph.CreateEdge(nodes[40], nodes[112]);
    graph.CreateEdge(nodes[112], nodes[194]);
    graph.CreateEdge(nodes[194], nodes[234]);
    graph.CreateEdge(nodes[234], nodes[139]);
    graph.CreateEdge(nodes[139], nodes[2]);
    graph.CreateEdge(nodes[2], nodes[220]);
    graph.CreateEdge(nodes[220], nodes[248]);
    graph.CreateEdge(nodes[248], nodes[147]);
    graph.CreateEdge(nodes[147], nodes[287]);
    graph.CreateEdge(nodes[287], nodes[221]);
    graph.CreateEdge(nodes[221], nodes[241]);
    graph.CreateEdge(nodes[241], nodes[173]);
    graph.CreateEdge(nodes[173], nodes[188]);
    graph.CreateEdge(nodes[188], nodes[75]);
    graph.CreateEdge(nodes[75], nodes[67]);
    graph.CreateEdge(nodes[67], nodes[258]);
    graph.CreateEdge(nodes[258], nodes[133]);
    graph.CreateEdge(nodes[133], nodes[92]);
    graph.CreateEdge(nodes[92], nodes[161]);
    graph.CreateEdge(nodes[161], nodes[204]);
    graph.CreateEdge(nodes[204], nodes[199]);
    graph.CreateEdge(nodes[199], nodes[271]);
    graph.CreateEdge(nodes[271], nodes[8]);
    graph.CreateEdge(nodes[8], nodes[123]);
    graph.CreateEdge(nodes[123], nodes[278]);
    graph.CreateEdge(nodes[278], nodes[292]);
    graph.CreateEdge(nodes[292], nodes[5]);
    graph.CreateEdge(nodes[218], nodes[10]);
    graph.CreateEdge(nodes[10], nodes[308]);
    graph.CreateEdge(nodes[308], nodes[94]);
    graph.CreateEdge(nodes[94], nodes[201]);
    graph.CreateEdge(nodes[201], nodes[224]);
    graph.CreateEdge(nodes[224], nodes[250]);
    graph.CreateEdge(nodes[250], nodes[90]);
    graph.CreateEdge(nodes[90], nodes[117]);
    graph.CreateEdge(nodes[117], nodes[121]);
    graph.CreateEdge(nodes[121], nodes[167]);
    graph.CreateEdge(nodes[167], nodes[223]);
    graph.CreateEdge(nodes[223], nodes[32]);
    graph.CreateEdge(nodes[32], nodes[296]);
    graph.CreateEdge(nodes[296], nodes[0]);
    graph.CreateEdge(nodes[0], nodes[134]);
    graph.CreateEdge(nodes[134], nodes[61]);
    graph.CreateEdge(nodes[61], nodes[36]);
    graph.CreateEdge(nodes[36], nodes[20]);
    graph.CreateEdge(nodes[20], nodes[17]);
    graph.CreateEdge(nodes[17], nodes[57]);
    graph.CreateEdge(nodes[57], nodes[131]);
    graph.CreateEdge(nodes[131], nodes[303]);
    graph.CreateEdge(nodes[303], nodes[171]);
    graph.CreateEdge(nodes[171], nodes[161]);
    graph.CreateEdge(nodes[161], nodes[80]);
    graph.CreateEdge(nodes[80], nodes[268]);
    graph.CreateEdge(nodes[268], nodes[104]);
    graph.CreateEdge(nodes[104], nodes[215]);
    graph.CreateEdge(nodes[215], nodes[125]);
    graph.CreateEdge(nodes[125], nodes[177]);
    graph.CreateEdge(nodes[177], nodes[82]);
    graph.CreateEdge(nodes[82], nodes[35]);
    graph.CreateEdge(nodes[35], nodes[200]);
    graph.CreateEdge(nodes[200], nodes[44]);
    graph.CreateEdge(nodes[44], nodes[119]);
    graph.CreateEdge(nodes[119], nodes[154]);
    graph.CreateEdge(nodes[154], nodes[302]);
    graph.CreateEdge(nodes[302], nodes[310]);
    graph.CreateEdge(nodes[310], nodes[227]);
    graph.CreateEdge(nodes[297], nodes[216]);
    graph.CreateEdge(nodes[216], nodes[124]);
    graph.CreateEdge(nodes[124], nodes[153]);
    graph.CreateEdge(nodes[153], nodes[198]);
    graph.CreateEdge(nodes[198], nodes[222]);
    graph.CreateEdge(nodes[222], nodes[66]);
    graph.CreateEdge(nodes[66], nodes[191]);
    graph.CreateEdge(nodes[191], nodes[197]);
    graph.CreateEdge(nodes[197], nodes[78]);
    graph.CreateEdge(nodes[78], nodes[281]);
    graph.CreateEdge(nodes[281], nodes[23]);
    graph.CreateEdge(nodes[23], nodes[226]);
    graph.CreateEdge(nodes[226], nodes[288]);
    graph.CreateEdge(nodes[288], nodes[4]);
    graph.CreateEdge(nodes[118], nodes[101]);
    graph.CreateEdge(nodes[101], nodes[169]);
    graph.CreateEdge(nodes[169], nodes[135]);
    graph.CreateEdge(nodes[135], nodes[247]);
    graph.CreateEdge(nodes[247], nodes[104]);
    graph.CreateEdge(nodes[104], nodes[37]);
    graph.CreateEdge(nodes[37], nodes[146]);
    graph.CreateEdge(nodes[146], nodes[105]);
    graph.CreateEdge(nodes[191], nodes[174]);
    graph.CreateEdge(nodes[174], nodes[147]);
    graph.CreateEdge(nodes[147], nodes[11]);
    graph.CreateEdge(nodes[11], nodes[290]);
    graph.CreateEdge(nodes[290], nodes[30]);
    graph.CreateEdge(nodes[30], nodes[276]);
    graph.CreateEdge(nodes[276], nodes[93]);
    graph.CreateEdge(nodes[93], nodes[309]);
    graph.CreateEdge(nodes[309], nodes[137]);
    graph.CreateEdge(nodes[137], nodes[254]);
    graph.CreateEdge(nodes[254], nodes[88]);
    graph.CreateEdge(nodes[88], nodes[20]);
    graph.CreateEdge(nodes[20], nodes[47]);
    graph.CreateEdge(nodes[47], nodes[71]);
    graph.CreateEdge(nodes[71], nodes[283]);
    graph.CreateEdge(nodes[283], nodes[239]);
    graph.CreateEdge(nodes[239], nodes[219]);
    graph.CreateEdge(nodes[136], nodes[166]);
  }
}
