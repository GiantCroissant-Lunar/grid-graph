using Terminal.Gui;
using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.ModernSatsuma;
using GraphPoint = Plate.GridGraph.Core.Models.Point;
using GraphSize = Plate.GridGraph.Core.Models.Size;

namespace Plate.GridGraph.UI;

/// <summary>
/// Demo application showing Phase 8: Property Editor
/// Features split-screen layout with graph view and property panel
/// </summary>
public static class PropertyEditorDemo
{
    public static void Run()
    {
        Application.Init();

        try
        {
            var top = Application.Top;
            top.ColorScheme = Colors.ColorSchemes["Base"];

            // Create main window
            var window = new Window("Grid-Graph - Property Editor Demo")
            {
                X = 0,
                Y = 0,
                Width = Dim.Fill(),
                Height = Dim.Fill()
            };

            // Create sample graph
            var model = CreateSampleGraph();

            // Create graph view (70% width)
            var graphView = new GraphView(model)
            {
                X = 0,
                Y = 0,
                Width = Dim.Percent(70),
                Height = Dim.Fill(1) // Leave room for status bar
            };

            // Create property panel (30% width)
            var propertyPanel = new PropertyPanel()
            {
                X = Pos.Right(graphView),
                Y = 0,
                Width = Dim.Fill(),
                Height = Dim.Fill(1),
                Visible = true
            };

            // Wire up node selection to property panel
            graphView.NodeSelected += (sender, node) =>
            {
                propertyPanel.ShowNode(node);
            };

            // Wire up property changes to refresh graph view
            propertyPanel.NodePropertyChanged += (sender, node) =>
            {
                graphView.SetNeedsDisplay();
            };

            // Create status bar
            var statusBar = new StatusBar(new StatusItem[]
            {
                new StatusItem(Terminal.Gui.Key.F3, "~F3~ Algorithms", () =>
                {
                    AlgorithmMenu.Show(model, graphView);
                }),
                new StatusItem(Terminal.Gui.Key.F2, "~F2~ Toggle Properties", () =>
                {
                    propertyPanel.Visible = !propertyPanel.Visible;

                    // Adjust graph view width when panel is hidden/shown
                    if (propertyPanel.Visible)
                    {
                        graphView.Width = Dim.Percent(70);
                    }
                    else
                    {
                        graphView.Width = Dim.Fill();
                    }
                }),
                new StatusItem(Terminal.Gui.Key.F1, "~F1~ Help", ShowHelp),
                new StatusItem(Terminal.Gui.Key.Esc, "~ESC~ Clear Selection", () =>
                {
                    model.ClearSelection();
                    propertyPanel.ShowNode(null);
                    graphView.SetNeedsDisplay();
                }),
                new StatusItem(Terminal.Gui.Key.Q | Terminal.Gui.Key.CtrlMask, "~CTRL+Q~ Quit", () => Application.RequestStop())
            });

            // Add components to window
            window.Add(graphView, propertyPanel);
            top.Add(window, statusBar);

            // Show initial selection
            var firstNode = model.Nodes.FirstOrDefault();
            if (firstNode != null)
            {
                model.SelectNode(firstNode.GraphNode);
                propertyPanel.ShowNode(firstNode);
            }

            Application.Run();
        }
        finally
        {
            Application.Shutdown();
        }
    }

    private static GraphModel CreateSampleGraph()
    {
        var model = new GraphModel();

        // Create sample nodes with different properties
        var inputNode = model.AddNode("Input", typeof(string), new GraphPoint(5, 3));
        inputNode.Color = NodeColor.Primary;
        inputNode.Size = new GraphSize(15, 5);
        inputNode.SetProperty("DataType", "String");
        inputNode.SetProperty("MaxLength", "100");

        var processNode = model.AddNode("Process", typeof(int), new GraphPoint(25, 3));
        processNode.Color = NodeColor.Info;
        processNode.Size = new GraphSize(15, 5);
        processNode.SetProperty("Algorithm", "Sort");
        processNode.SetProperty("Complexity", "O(n log n)");

        var outputNode = model.AddNode("Output", typeof(string), new GraphPoint(45, 3));
        outputNode.Color = NodeColor.Success;
        outputNode.Size = new GraphSize(15, 5);
        outputNode.SetProperty("Format", "JSON");

        var validatorNode = model.AddNode("Validator", typeof(bool), new GraphPoint(5, 12));
        validatorNode.Color = NodeColor.Warning;
        validatorNode.Size = new GraphSize(15, 5);
        validatorNode.SetProperty("Strict", "true");

        var loggerNode = model.AddNode("Logger", typeof(object), new GraphPoint(35, 12));
        loggerNode.Color = NodeColor.Info;
        loggerNode.Size = new GraphSize(15, 5);
        loggerNode.SetProperty("Level", "Debug");
        loggerNode.SetProperty("Output", "Console");

        // Create connections
        model.ConnectNodes(inputNode.GraphNode, processNode.GraphNode, Directedness.Directed);
        model.ConnectNodes(processNode.GraphNode, outputNode.GraphNode, Directedness.Directed);
        model.ConnectNodes(processNode.GraphNode, validatorNode.GraphNode, Directedness.Directed);
        model.ConnectNodes(validatorNode.GraphNode, loggerNode.GraphNode, Directedness.Directed);

        return model;
    }

    private static void ShowHelp()
    {
        var helpDialog = new Dialog("Help - Property Editor", 60, 20);

        var helpText = new TextView()
        {
            X = 1,
            Y = 1,
            Width = Dim.Fill(1),
            Height = Dim.Fill(2),
            ReadOnly = true,
            Text = @"Property Editor Controls:

MOUSE:
  • Click on node to select and view properties
  • Click empty space to clear selection

KEYBOARD:
  • Arrow Keys: Pan viewport
  • Home: Reset viewport to origin
  • F3: Open algorithm visualizer menu
  • F2: Toggle property panel visibility
  • F1: Show this help
  • ESC: Clear selection
  • Ctrl+Q: Quit

PROPERTY EDITING:
  • Edit node name, color, and custom properties
  • Click 'Add Property' to add new custom properties
  • Changes are reflected immediately in the graph view

ALGORITHMS (F3):
  • Shortest Path (Dijkstra)
  • Breadth-First Search (BFS)
  • Cycle Detection
  • Strongly Connected Components
  • Clear Highlights

TIP: Try running algorithms to see paths and components
highlighted in the graph!"
        };

        helpDialog.Add(helpText);

        var okButton = new Button("OK")
        {
            IsDefault = true
        };
        okButton.Clicked += () => Application.RequestStop();
        helpDialog.AddButton(okButton);

        Application.Run(helpDialog);
    }
}
