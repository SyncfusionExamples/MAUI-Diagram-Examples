using Syncfusion.Maui.Diagram;
using System.Collections.ObjectModel;

namespace GettingStarted
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            Node submitExpense = CreateNode("Submit Expense Claim", 100, 50, 100, 100, new FlowShape() { Shape = NodeFlowShapes.Process });
            Node managerApproval = CreateNode("Manager Approves Expense?", 100, 80, 250, 100, new FlowShape() { Shape = NodeFlowShapes.Decision });
            Node expenseApproved = CreateNode("Expense Approved", 100, 50, 400, 100, new FlowShape() { Shape = NodeFlowShapes.Process });
            Node expenseRejected = CreateNode("Expense Rejected", 100, 50, 400, 300, new FlowShape() { Shape = NodeFlowShapes.Terminator });
            Node finalReview = CreateNode("Finance Reviews and Approves Expense", 140, 50, 550, 100, new FlowShape() { Shape = NodeFlowShapes.Terminator });

            diagram.Nodes = new ObservableCollection<Node>()
            {
                submitExpense,
                managerApproval,
                expenseApproved,
                expenseRejected,
                finalReview
            };

            Connector connector1 = CreateConnector(submitExpense, managerApproval, "");
            Connector connector2 = CreateConnector(managerApproval, expenseApproved, "Yes");
            Connector connector3 = CreateConnector(managerApproval, expenseRejected, "No");
            Connector connector4 = CreateConnector(expenseApproved, finalReview, "");

            diagram.Connectors = new ObservableCollection<Connector>()
            {
                connector1,
                connector2,
                connector3,
                connector4,
            };

            ShapeStyle style = new ShapeStyle();
            style.Fill = Colors.CornflowerBlue;
            style.StrokeColor = Colors.Black;
            style.StrokeWidth = 1;

            var flowPalette = new Palette
            {
                Id = "flowPalette",
                Title = "Flow Shapes"
            };

            flowPalette.Symbols.Add(
                new Node
                {
                    Id = "Rectangle",
                    Shape = new FlowShape { Shape = NodeFlowShapes.Process },
                    Height = 70,
                    Width = 70,
                    Style = style
                });

            flowPalette.Symbols.Add(
                new Node
                {
                    Id = "Ellipse",
                    Shape = new FlowShape { Shape = NodeFlowShapes.Terminator },
                    Height = 70,
                    Width = 70,
                    Style = style
                });

            flowPalette.Symbols.Add(
                new Node
                {
                    Id = "Diamond",
                    Shape = new FlowShape { Shape = NodeFlowShapes.Decision },
                    Height = 70,
                    Width = 70,
                    Style = style
                });

            symbolPalette.Palettes = new ObservableCollection<Palette>
            {
                flowPalette
            };
            symbolPalette.EnableSearch = true;
        }

        private Connector CreateConnector(Node sourceNode, Node targetNode, string annotation)
        {
            var connector = new Connector()
            {
                SourceID = sourceNode.Id,
                TargetID = targetNode.Id,
                Annotations = new ObservableCollection<PathAnnotation>()
                {
                    new PathAnnotation()
                    {
                        Content = annotation,
                        Style = new TextStyle()
                        {
                            Color = Colors.Black,
                            FontSize = 12,
                            Fill = Colors.White,
                        }
                    }
                }
            };
            return connector;
        }

        private Node CreateNode(string annotation, double width, double height, double y, double x, FlowShape flowShape)
        {
            ShapeStyle style = new ShapeStyle();
            style.Fill = Colors.CornflowerBlue;
            style.StrokeColor = Colors.Black;
            style.StrokeWidth = 1;

            var node = new Node()
            {
                Id = annotation,
                Height = height,
                Width = width,
                Shape = flowShape,
                OffsetX = x,
                OffsetY = y,
                Style = style,
                Annotations = new ObservableCollection<ShapeAnnotation>()
                {
                    new ShapeAnnotation()
                    {
                        Content = annotation,
                        Style = new TextStyle()
                        {
                            Color = Colors.White,
                            FontSize = 12,
                        }
                    }
                }
            };

            return node;
        }
    }
}
