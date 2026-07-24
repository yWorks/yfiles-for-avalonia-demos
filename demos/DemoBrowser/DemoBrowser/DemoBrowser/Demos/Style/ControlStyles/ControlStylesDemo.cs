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
using System.Threading.Tasks;
using Avalonia.Media;
using yWorks.Controls;
using yWorks.Controls.Input;
using yWorks.Geometry;
using yWorks.Graph;
using yWorks.Graph.LabelModels;
using yWorks.Graph.Styles;
using yWorks.Layout.Organic;
using yWorks.yFilesAvalonia.DemoBrowser.Shared;
using yWorks.yFilesAvalonia.DemoBrowser.Shared.DemoApp;

namespace yWorks.yFilesAvalonia.DemoBrowser.Demos.Style.ControlStyles;

/// <summary>
/// A simple demo that shows how to use the <see cref="ControlStyleBase{TModelItem}"/>
/// to style a graph that displays business objects appropriately.
/// </summary>
[Demo("Control Styles", "Demos/Style")]
public class ControlStylesDemo : DemoAppDemoBase
{
  /// <summary>
  /// A reference to the static, shared node style instance that is used for customers.
  /// </summary>
  private NodeControlNodeStyle customerNodeStyle = null!;

  /// <summary>
  /// A reference to the static, shared node style instance that is used for products.
  /// </summary>
  private NodeControlNodeStyle productNodeStyle = null!;

  /// <summary>
  /// A reference to the static, shared node style instance that is used for the labels of the edges.
  /// </summary>
  private LabelControlLabelStyle labelStyle = null!;

  /// <summary>
  /// A reference to the static, shared edge style instance that is used for the edges.
  /// </summary>
  private EdgeSegmentControlEdgeStyle edgeStyle = null!;

  /// <summary>
  /// A reference to the static, shared port style instance that is used for the ports.
  /// </summary>
  private PortControlPortStyle portStyle = null!;

  protected override async Task OnRunAsync() {
    // Disable all default adorners - the style visualizes these states themselves
    graphControl.HighlightIndicatorManager.Enabled = false;
    graphControl.SelectionIndicatorManager.Enabled = false;
    graphControl.FocusIndicatorManager.Enabled = false;

    // Initialize input mode for navigation
    InitializeInputModes();

    // Initialize default style instances
    InitializeStyles();

    // Create a simple model with one customer node
    CreateModel();

    // Register functionality for the buttons in this demo
    InitializeUI();

    Graph.ApplyLayout(new OrganicLayout { DefaultPreferredEdgeLength = 100, GenericLabeling = { Enabled = true } },
        new OrganicLayoutData<INode, IEdge, ILabel, ILabel> {
            MinimumEdgeLengths = {
                MapperFunction = edge => edge.Labels.FirstOrDefault()?.PreferredSize.Width * 1.5 ?? 0
            }
        });

    // Fit the graph bounds to view
    await graphControl.FitGraphBounds();
  }

  /// <summary>
  ///   Binds various actions to buttons in the demo's toolbar.
  /// </summary>
  private void InitializeUI() {
    var graphMLSupport = CreateGraphMLSupport(graphControl);
    Toolbar.AddButton("Save", async () => await graphMLSupport.Save(true));
    Toolbar.AddButton("Load", async () => await graphMLSupport.Open());
  }

  /// <summary>
  ///   Creates a <see cref="GraphMLSupport"/> instance that is configured for reading and writing instances of this
  ///   demo's data object classes <see cref="Customer"/>, <see cref="Product"/>, and <see cref="Relation"/>.
  /// </summary>
  private static GraphMLSupport CreateGraphMLSupport(GraphControl graphControl) {
    var graphMLSupport = new GraphMLSupport(graphControl);
    const string demoNS = "demos:Demos.Style.ControlStyles";
    var ioh = graphMLSupport.GraphMLIOHandler;
    ioh.AddXamlNamespaceMapping(demoNS, typeof(Customer));
    ioh.AddXamlNamespaceMapping(demoNS, typeof(Product));
    ioh.AddXamlNamespaceMapping(demoNS, typeof(Relation));
    return graphMLSupport;
  }

  /// <summary>
  /// Initializes the input modes.
  /// </summary>
  protected virtual void InitializeInputModes() {
    var graphEditorInputMode = new GraphEditorInputMode {
        NodeCreator = CreateNode,
        LabelEditableItems = GraphItemTypes.Edge | GraphItemTypes.EdgeLabel,
        CreateEdgeInputMode = { EdgeCreator = CreateEdge }
    };
    graphControl.InputMode = graphEditorInputMode;
  }

  /// <summary>
  /// Callback used by <see cref="CreateEdgeInputMode"/> to create an edge.
  /// </summary>
  /// <remarks>
  /// This implementation adds a label to the newly created edge and sets up the correct business object.
  /// Note that only edges from Customers to Products are allowed.
  /// </remarks>
  private IEdge? CreateEdge(
      IInputModeContext context,
      IGraph graph,
      IPortCandidate sourcePortCandidate,
      IPortCandidate? targetPortCandidate,
      IEdge templateEdge) {
    var sourcePort = sourcePortCandidate.Port ?? sourcePortCandidate.CreatePort(context);
    var targetPort = targetPortCandidate?.Port ?? targetPortCandidate?.CreatePort(context);
    if (sourcePort.Owner.Tag is Customer customer && targetPort?.Owner.Tag is Product product) {
      var edge = graph.CreateEdge(sourcePort, targetPort, edgeStyle);
      var relation = new Relation { Customer = customer, Product = product };
      var label = graph.AddLabel(edge, relation.ToString());
      label.Tag = relation;
      return edge;
    }
    return null;
  }

  private readonly string[] names = [
      "Liam Cole", "Ava Brooks", "Noah Bennett",
      "Mia Clarke", "Ethan Montgomery", "Chloe Harrison",
      "Oliver Jameson", "Sophia Whitaker", "Lucas Alexander",
      "Emily-Rose Thornton", "Benjamin Christopher Hayes", "Isabella Victoria Kensington"
  ];

  private readonly string[] locations = [
      "York", "Bath", "Leeds",
      "Derby", "Oxford", "Cambridge",
      "Brighton", "Liverpool", "Nottingham",
      "Stratford-upon-Avon", "Newcastle upon Tyne", "Kingston upon Hull"
  ];

  /// <summary>
  /// Callback used by <see cref="GraphEditorInputMode"/> to actually create a node upon a click.
  /// </summary>
  /// <remarks>
  /// This method creates a dummy business object and associates it with a newly created node.
  /// </remarks>
  private INode CreateNode(IInputModeContext context, IGraph graph, PointD location, INode? parent) {
    var random = new Random((int) DateTime.Now.TimeOfDay.TotalMilliseconds);
    var customer = new Customer {
        Name = names[random.Next(names.Length)],
        Location = locations[random.Next(locations.Length)],
        Id = random.Next(99999)
    };
    var simpleNode = new SimpleNode { Tag = customer };
    var preferredSize = customerNodeStyle.GetPreferredSize(graphControl.CreateRenderContext(), simpleNode);
    return graph.CreateNode(RectD.FromCenter(location, preferredSize), customerNodeStyle, customer);
  }

  /// <summary>
  /// Initializes the styles.
  /// </summary>
  protected virtual void InitializeStyles() {
    customerNodeStyle = new NodeControlNodeStyle("customer");
    productNodeStyle = new NodeControlNodeStyle("product");
    labelStyle = new LabelControlLabelStyle();
    edgeStyle = new EdgeSegmentControlEdgeStyle {
        SegmentThickness = 5, PathStyle = new PolylineEdgeStyle { Pen = new Pen(Brushes.Black, 5) }
    };
    portStyle = new PortControlPortStyle { RenderSize = new SizeD(5, 5) };

    // Set the customer node style as the default
    Graph.NodeDefaults.Style = customerNodeStyle;

    // The same for the edge labels
    Graph.EdgeDefaults.Labels.Style = labelStyle;
    Graph.EdgeDefaults.Labels.LayoutParameter = new EdgePathLabelModel().CreateRatioParameter();

    // Edges
    Graph.EdgeDefaults.Style = edgeStyle;

    // And the ports
    Graph.NodeDefaults.Ports.Style = portStyle;
  }

  /// <summary>
  /// Creates a simple model.
  /// </summary>
  private void CreateModel() {
    // remember the mapping for each object to the created node to create edges later
    var objectMapping = new Dictionary<object, INode>();

    // set the default node style
    Graph.NodeDefaults.Style = customerNodeStyle;

    // and create some nodes - and associate them with a tag.

    var customers = new[] {
        new Customer { Name = "Lucy Osbourne", Location = "Arizona", Id = 13413 },
        new Customer { Name = "Stephanie Cornwell", Location = "Oregon", Id = 13414 },
        new Customer { Name = "Mark Wright", Location = "Michigan", Id = 13415 },
        new Customer { Name = "Ruby Turner", Location = "South Carolina", Id = 13416 },
        new Customer { Name = "Norman Johnson", Location = "Montana", Id = 13417 }
    };

    foreach (var customer in customers) {
      // calculate the preferred size before creating the node
      var simpleNode = new SimpleNode {
          Tag = customer, Style = customerNodeStyle, Layout = new MutableRectangle(0, 0, 10, 10)
      };
      var preferredSize = customerNodeStyle.GetPreferredSize(graphControl.CreateRenderContext(), simpleNode);

      // then create the node
      objectMapping[customer] = Graph.CreateNode(new RectD(new PointD(), preferredSize), customerNodeStyle, tag: customer);
    }

    // create the products
    Graph.NodeDefaults.Style = productNodeStyle;

    // and the nodes....

    var products = new[] {
        new Product { Name = "Donut Maker", Id = 8971, InStock = true },
        new Product { Name = "Snow Boots", Id = 8972, InStock = true },
        new Product { Name = "Cowboy Hat", Id = 8973, InStock = false },
    };

    foreach (var product in products) {
      // calculate the preferred size before creating the node
      var simpleNode = new SimpleNode {
          Tag = product, Style = productNodeStyle, Layout = new MutableRectangle(0, 0, 10, 10)
      };
      var preferredSize = productNodeStyle.GetPreferredSize(graphControl.CreateRenderContext(), simpleNode);

      // then create the node
      objectMapping[product] = Graph.CreateNode(new RectD(new PointD(), preferredSize), productNodeStyle, tag: product);
    }

    var relations = new[] {
        new Relation { Customer = customers[0], Product = products[0] },
        new Relation { Customer = customers[0], Product = products[1] },
        new Relation { Customer = customers[0], Product = products[2] },
        new Relation { Customer = customers[1], Product = products[0] },
        new Relation { Customer = customers[1], Product = products[2] },
        new Relation { Customer = customers[2], Product = products[1] },
        new Relation { Customer = customers[2], Product = products[2] },
        new Relation { Customer = customers[3], Product = products[1] },
        new Relation { Customer = customers[4], Product = products[2] },
    };

    // now add the edges using the stored mapping between products/customers and INodes
    foreach (var relation in relations) {
      var edge = Graph.CreateEdge(objectMapping[relation.Customer!], objectMapping[relation.Product!]);

      var simpleLabel = new SimpleLabel { Owner = edge, Text = relation.ToString(), Tag = relation };
      var preferredSize = labelStyle.GetPreferredSize(graphControl.CreateRenderContext(), simpleLabel);

      // and add a label
      Graph.AddLabel(edge, relation.ToString(), preferredSize : preferredSize, tag : relation);
    }
  }

  /// <summary>
  /// Gets the currently registered <see cref="IGraph"/> instance from the GraphControl.
  /// </summary>
  public IGraph Graph => graphControl.Graph;

  protected override void OnCancelled() {
    base.OnCancelled();
    customerNodeStyle = null!;
    productNodeStyle = null!;
    labelStyle = null!;
    edgeStyle = null!;
    portStyle = null!;
  }
}
