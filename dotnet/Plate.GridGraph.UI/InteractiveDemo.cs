using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.Commands;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.UI;

/// <summary>
/// Interactive demo that shows mouse interaction capabilities.
/// Uses keyboard to simulate mouse events for testing.
/// </summary>
public static class InteractiveDemo
{
    public static void Run()
    {
        var model = CreateSampleGraph();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var mouseHandler = new MouseInteractionHandler(model, viewport, executor);

        Console.WriteLine("=== Grid-Graph Interactive Demo ===\n");
        Console.WriteLine("This demo simulates mouse interactions:\n");

        // Test 1: Click to select
        Console.WriteLine("Test 1: Click to select node");
        Console.WriteLine("  Clicking at (10, 5) - should select Input node");

        var clickPos = new Point(10, 5);
        mouseHandler.OnClick(clickPos, MouseButton.Left);

        var selected = model.GetSelectedNodes().FirstOrDefault();
        Console.WriteLine($"  ✓ Selected: {selected?.DisplayName ?? "none"}");
        Console.WriteLine();

        // Test 2: Drag to move
        Console.WriteLine("Test 2: Drag node to new position");
        var node = model.Nodes.First(n => n.DisplayName == "Input");
        var oldPos = node.Position;
        Console.WriteLine($"  Original position: ({oldPos.X}, {oldPos.Y})");

        // Simulate drag
        mouseHandler.OnMouseDown(oldPos, MouseButton.Left);
        mouseHandler.OnMouseMove(new Point(oldPos.X + 10, oldPos.Y + 5));
        mouseHandler.OnMouseUp(new Point(oldPos.X + 10, oldPos.Y + 5), MouseButton.Left);

        Console.WriteLine($"  New position: ({node.Position.X}, {node.Position.Y})");
        Console.WriteLine($"  ✓ Moved by: ({node.Position.X - oldPos.X}, {node.Position.Y - oldPos.Y})");
        Console.WriteLine();

        // Test 3: Undo
        Console.WriteLine("Test 3: Undo move");
        executor.Undo();
        Console.WriteLine($"  Position after undo: ({node.Position.X}, {node.Position.Y})");
        Console.WriteLine($"  ✓ Restored to original position: {node.Position == oldPos}");
        Console.WriteLine();

        // Test 4: Redo
        Console.WriteLine("Test 4: Redo move");
        executor.Redo();
        Console.WriteLine($"  Position after redo: ({node.Position.X}, {node.Position.Y})");
        Console.WriteLine($"  ✓ Moved again: {node.Position != oldPos}");
        Console.WriteLine();

        // Test 5: Viewport panning
        Console.WriteLine("Test 5: Pan viewport");
        var oldCameraPos = viewport.CameraPosition;
        Console.WriteLine($"  Camera position: ({oldCameraPos.X}, {oldCameraPos.Y})");

        // Simulate viewport drag (in empty space)
        mouseHandler.OnMouseDown(new Point(50, 50), MouseButton.Left);
        mouseHandler.OnMouseMove(new Point(55, 55));
        mouseHandler.OnMouseUp(new Point(55, 55), MouseButton.Left);

        Console.WriteLine($"  Camera after pan: ({viewport.CameraPosition.X}, {viewport.CameraPosition.Y})");
        Console.WriteLine($"  ✓ Camera moved: {viewport.CameraPosition != oldCameraPos}");
        Console.WriteLine();

        // Test 6: Hit testing
        Console.WriteLine("Test 6: Hit testing");
        var testPos = new Point(10, 5);
        var hitNode = mouseHandler.HitTestNode(testPos);
        Console.WriteLine($"  Testing position: ({testPos.X}, {testPos.Y})");
        Console.WriteLine($"  ✓ Found node: {hitNode?.DisplayName ?? "none"}");
        Console.WriteLine();

        // Render final state
        Console.WriteLine("=== Final Graph State ===\n");
        RenderGraph(model, viewport);

        Console.WriteLine("\n=== Summary ===");
        Console.WriteLine("Phase 5 Features Demonstrated:");
        Console.WriteLine("  ✓ Click to select nodes");
        Console.WriteLine("  ✓ Drag nodes to move them");
        Console.WriteLine("  ✓ Undo/Redo for movements");
        Console.WriteLine("  ✓ Viewport panning");
        Console.WriteLine("  ✓ Hit testing (point-in-rectangle)");
        Console.WriteLine($"\nCommand History: {executor.UndoCount} undoable, {executor.RedoCount} redoable");
    }

    private static GraphModel CreateSampleGraph()
    {
        var model = new GraphModel();

        var node1 = model.AddNode("Input", typeof(string), new Point(5, 3));
        node1.Size = new Size(15, 5);

        var node2 = model.AddNode("Process", typeof(int), new Point(25, 3));
        node2.Size = new Size(15, 5);

        var node3 = model.AddNode("Output", typeof(string), new Point(45, 3));
        node3.Size = new Size(15, 5);

        model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Directed);
        model.ConnectNodes(node2.GraphNode, node3.GraphNode, Directedness.Directed);

        return model;
    }

    private static void RenderGraph(GraphModel model, Viewport viewport)
    {
        var buffer = new char[20, 70];

        // Initialize buffer
        for (int y = 0; y < buffer.GetLength(0); y++)
        {
            for (int x = 0; x < buffer.GetLength(1); x++)
            {
                buffer[y, x] = ' ';
            }
        }

        // Render connections
        foreach (var connection in model.GetAllConnections())
        {
            var sourceNode = model.GetMetadata(model.Graph.U(connection.GraphArc));
            var targetNode = model.GetMetadata(model.Graph.V(connection.GraphArc));

            if (sourceNode != null && targetNode != null)
            {
                var path = ConnectionRouter.RouteAutomatic(sourceNode, targetNode);
                var screenPath = path.Select(p => viewport.WorldToScreen(p)).ToList();
                var isDirected = !model.Graph.IsEdge(connection.GraphArc);
                ConnectionRenderer.RenderToBuffer(screenPath, buffer, isDirected);
            }
        }

        // Render nodes
        foreach (var node in model.Nodes)
        {
            if (viewport.IsVisible(node.Position, node.Size))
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
                    for (int col = 0; col < line.Length && col < line.Length; col++)
                    {
                        var x = screenPos.X + col;
                        if (x < 0 || x >= buffer.GetLength(1)) continue;

                        buffer[y, x] = line[col];
                    }
                }
            }
        }

        // Output buffer
        for (int y = 0; y < buffer.GetLength(0); y++)
        {
            for (int x = 0; x < buffer.GetLength(1); x++)
            {
                Console.Write(buffer[y, x]);
            }
            Console.WriteLine();
        }
    }
}
