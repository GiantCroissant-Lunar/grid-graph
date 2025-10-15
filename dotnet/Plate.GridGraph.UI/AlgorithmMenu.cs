using Terminal.Gui;
using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.UI;

/// <summary>
/// Dialog for selecting and running graph algorithms
/// </summary>
public static class AlgorithmMenu
{
    public static void Show(GraphModel model, GraphView graphView)
    {
        var dialog = new Dialog("Algorithm Visualizer", 60, 20);

        var infoLabel = new Label("Select an algorithm to visualize:")
        {
            X = 1,
            Y = 1
        };
        dialog.Add(infoLabel);

        // Algorithm list
        var algorithmList = new ListView()
        {
            X = 1,
            Y = 3,
            Width = Dim.Fill(1),
            Height = Dim.Fill(3)
        };

        algorithmList.SetSource(new List<string>
        {
            "Shortest Path (Dijkstra)",
            "Breadth-First Search (BFS)",
            "Detect Cycles",
            "Strongly Connected Components",
            "Clear Highlights"
        });

        dialog.Add(algorithmList);

        var runButton = new Button("Run")
        {
            X = Pos.Center() - 10,
            Y = Pos.Bottom(dialog) - 3,
            IsDefault = true
        };

        runButton.Clicked += () =>
        {
            var selectedIndex = algorithmList.SelectedItem;
            Application.RequestStop();

            var visualizer = new AlgorithmVisualizer(model, graphView);

            switch (selectedIndex)
            {
                case 0: // Shortest Path
                    RunShortestPath(model, visualizer);
                    break;

                case 1: // BFS
                    RunBFS(model, visualizer);
                    break;

                case 2: // Detect Cycles
                    visualizer.VisualizeCycles();
                    break;

                case 3: // Strongly Connected Components
                    visualizer.VisualizeStronglyConnectedComponents();
                    break;

                case 4: // Clear Highlights
                    visualizer.ClearHighlights();
                    MessageBox.Query("Highlights Cleared",
                        "All algorithm highlights have been removed.",
                        "OK");
                    break;
            }
        };

        dialog.AddButton(runButton);

        var cancelButton = new Button("Cancel");
        cancelButton.Clicked += () => Application.RequestStop();
        dialog.AddButton(cancelButton);

        Application.Run(dialog);
    }

    private static void RunShortestPath(GraphModel model, AlgorithmVisualizer visualizer)
    {
        // Get source node
        var sourceNode = SelectNode(model, "Select Source Node");
        if (sourceNode == null) return;

        // Get target node
        var targetNode = SelectNode(model, "Select Target Node");
        if (targetNode == null) return;

        // Run visualization
        visualizer.VisualizeShortestPath(sourceNode, targetNode);
    }

    private static void RunBFS(GraphModel model, AlgorithmVisualizer visualizer)
    {
        // Get start node
        var startNode = SelectNode(model, "Select Start Node for BFS");
        if (startNode == null) return;

        // Run visualization
        visualizer.VisualizeBFS(startNode);
    }

    private static NodeMetadata? SelectNode(GraphModel model, string title)
    {
        var nodes = model.Nodes.ToList();
        if (nodes.Count == 0)
        {
            MessageBox.ErrorQuery("No Nodes",
                "The graph has no nodes. Please add nodes first.",
                "OK");
            return null;
        }

        var dialog = new Dialog(title, 50, 15);

        var nodeList = new ListView()
        {
            X = 1,
            Y = 1,
            Width = Dim.Fill(1),
            Height = Dim.Fill(3)
        };

        var nodeNames = nodes.Select(n => $"{n.DisplayName} ({n.TypeName})").ToList();
        nodeList.SetSource(nodeNames);

        dialog.Add(nodeList);

        var okButton = new Button("OK")
        {
            IsDefault = true
        };

        NodeMetadata? selectedNode = null;
        okButton.Clicked += () =>
        {
            selectedNode = nodes[nodeList.SelectedItem];
            Application.RequestStop();
        };

        dialog.AddButton(okButton);

        var cancelButton = new Button("Cancel");
        cancelButton.Clicked += () => Application.RequestStop();
        dialog.AddButton(cancelButton);

        Application.Run(dialog);

        return selectedNode;
    }
}
