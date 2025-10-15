using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.UI;

/// <summary>
/// Grid-Graph - Terminal-based Node Graph Editor
/// Phase 5: Mouse Interaction
/// </summary>
public class Program
{
    public static void Main(string[] args)
    {
        Console.Clear();

        Console.WriteLine("=== Grid-Graph - Phase 9: Algorithm Visualization ===\n");
        Console.WriteLine("Starting Terminal.Gui application...\n");
        Console.WriteLine("Press any key to start...");
        Console.ReadKey();

        // Run Phase 9 Algorithm Visualization demo
        PropertyEditorDemo.Run();

        Console.Clear();
        Console.WriteLine("\n\nAlgorithm Visualization Demo Complete!\n");
        Console.WriteLine("You can also run previous demos:\n");

        // Optionally run previous demos
        Console.WriteLine("\nRun keyboard demo? (y/n)");
        if (Console.ReadKey().KeyChar == 'y')
        {
            Console.Clear();
            KeyboardDemo.Run();
        }

        Console.WriteLine("\n\nRun interactive demo? (y/n)");
        if (Console.ReadKey().KeyChar == 'y')
        {
            Console.Clear();
            InteractiveDemo.Run();
        }

        Console.WriteLine("\n\n=== Phase 4 Rendering Demo ===\n");

        // Also show the static rendering from Phase 4
        var model = CreateSampleGraph();
        var viewport = new Viewport(new Size(80, 24));
        RenderToConsole(model, viewport);

        Console.WriteLine("\n\n=== Completed Phases ===");
        Console.WriteLine("  ✓ Phase 9: Algorithm Visualization (F3 menu, Dijkstra, BFS, Cycles, SCC)");
        Console.WriteLine("  ✓ Phase 8: Property Editor (Split-screen, F2 toggle)");
        Console.WriteLine("  ✓ Phase 7: Serialization (GraphML + JSON)");
        Console.WriteLine("  ✓ Phase 6: Keyboard Shortcuts & Commands");
        Console.WriteLine("  ✓ Phase 5: Mouse Interaction");
        Console.WriteLine("  ✓ Phase 4: Connection Rendering");
        Console.WriteLine("  ✓ Phase 3: Basic Terminal Rendering");
        Console.WriteLine("  ✓ Phase 2: Command Pattern & Undo/Redo");
        Console.WriteLine("  ✓ Phase 1: Core Domain Model");
        Console.WriteLine("\nNext: Phase 10 - Polish & Documentation");
    }

    private static GraphModel CreateSampleGraph()
    {
        var model = new GraphModel();

        // Create sample nodes at different positions
        var node1 = model.AddNode("Input", typeof(string), new Point(5, 3));
        node1.Color = NodeColor.Primary;
        node1.Size = new Size(15, 5);

        var node2 = model.AddNode("Process", typeof(int), new Point(25, 3));
        node2.Color = NodeColor.Info;
        node2.Size = new Size(15, 5);

        var node3 = model.AddNode("Output", typeof(string), new Point(45, 3));
        node3.Color = NodeColor.Success;
        node3.Size = new Size(15, 5);

        var node4 = model.AddNode("Validator", typeof(bool), new Point(5, 12));
        node4.Color = NodeColor.Warning;
        node4.Size = new Size(15, 5);

        var node5 = model.AddNode("Logger", typeof(object), new Point(35, 12));
        node5.Color = NodeColor.Info;
        node5.Size = new Size(15, 5);

        // Create some connections
        model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Directed);
        model.ConnectNodes(node2.GraphNode, node3.GraphNode, Directedness.Directed);
        model.ConnectNodes(node2.GraphNode, node4.GraphNode, Directedness.Directed);
        model.ConnectNodes(node4.GraphNode, node5.GraphNode, Directedness.Directed);

        // Select the first node to demonstrate selection rendering
        model.SelectNode(node1.GraphNode);

        return model;
    }

    private static void RenderToConsole(GraphModel model, Viewport viewport)
    {
        // Create character buffer
        var buffer = new char[viewport.ViewportSize.Height, viewport.ViewportSize.Width];

        // Initialize with spaces
        for (int y = 0; y < viewport.ViewportSize.Height; y++)
        {
            for (int x = 0; x < viewport.ViewportSize.Width; x++)
            {
                buffer[y, x] = ' ';
            }
        }

        // Render connections FIRST (so nodes draw on top)
        foreach (var connection in model.GetAllConnections())
        {
            var sourceNode = model.GetMetadata(model.Graph.U(connection.GraphArc));
            var targetNode = model.GetMetadata(model.Graph.V(connection.GraphArc));

            if (sourceNode != null && targetNode != null)
            {
                RenderConnectionToBuffer(sourceNode, targetNode, viewport, buffer, connection, model);
            }
        }

        // Render each visible node (on top of connections)
        foreach (var node in model.Nodes)
        {
            if (viewport.IsVisible(node.Position, node.Size))
            {
                RenderNodeToBuffer(node, viewport, buffer);
            }
        }

        // Output buffer to console
        for (int y = 0; y < viewport.ViewportSize.Height; y++)
        {
            for (int x = 0; x < viewport.ViewportSize.Width; x++)
            {
                Console.Write(buffer[y, x]);
            }
            Console.WriteLine();
        }

        // Stats line
        Console.WriteLine($"\nNodes: {model.NodeCount} | Connections: {model.ArcCount}");
    }

    private static void RenderConnectionToBuffer(NodeMetadata source, NodeMetadata target, Viewport viewport, char[,] buffer, ConnectionMetadata connection, GraphModel model)
    {
        // Route the connection
        var path = ConnectionRouter.RouteAutomatic(source, target);

        // Convert world coordinates to screen coordinates
        var screenPath = path.Select(p => viewport.WorldToScreen(p)).ToList();

        // Render to buffer
        var isDirected = !model.Graph.IsEdge(connection.GraphArc);
        ConnectionRenderer.RenderToBuffer(screenPath, buffer, isDirected);
    }

    private static void RenderNodeToBuffer(NodeMetadata node, Viewport viewport, char[,] buffer)
    {
        var screenPos = viewport.WorldToScreen(node.Position);
        var lines = node.IsSelected
            ? NodeRenderer.RenderSelected(node)
            : NodeRenderer.Render(node);

        for (int row = 0; row < lines.Length; row++)
        {
            var y = screenPos.Y + row;
            if (y < 0 || y >= buffer.GetLength(0)) continue;

            var line = lines[row];
            for (int col = 0; col < line.Length; col++)
            {
                var x = screenPos.X + col;
                if (x < 0 || x >= buffer.GetLength(1)) continue;

                buffer[y, x] = line[col];
            }
        }
    }
}
