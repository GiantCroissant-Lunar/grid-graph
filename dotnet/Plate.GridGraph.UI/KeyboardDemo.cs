using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.Commands;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.UI;

/// <summary>
/// Demonstrates keyboard shortcuts and command palette functionality.
/// </summary>
public static class KeyboardDemo
{
    public static void Run()
    {
        var model = CreateSampleGraph();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var keyboardHandler = new KeyboardShortcutHandler(model, executor, viewport);
        var commandPalette = CreateCommandPalette(model, executor, viewport);

        Console.WriteLine("=== Grid-Graph Keyboard Shortcuts Demo ===\n");

        // Test 1: Undo/Redo
        Console.WriteLine("Test 1: Undo/Redo (Ctrl+Z, Ctrl+Y)");
        var node = model.Nodes.First();
        var originalPos = node.Position;

        var moveCmd = new MoveNodeCommand(node, new Point(50, 50));
        executor.Execute(moveCmd);
        Console.WriteLine($"  Node moved to: ({node.Position.X}, {node.Position.Y})");

        keyboardHandler.HandleKeyPress(Key.Z, KeyModifiers.Ctrl); // Undo
        Console.WriteLine($"  After Undo: ({node.Position.X}, {node.Position.Y})");
        Console.WriteLine($"  ✓ Restored: {node.Position == originalPos}");

        keyboardHandler.HandleKeyPress(Key.Y, KeyModifiers.Ctrl); // Redo
        Console.WriteLine($"  After Redo: ({node.Position.X}, {node.Position.Y})");
        Console.WriteLine($"  ✓ Reapplied: {node.Position != originalPos}");
        Console.WriteLine();

        // Test 2: Arrow key navigation
        Console.WriteLine("Test 2: Arrow Key Navigation");
        model.SelectNode(node.GraphNode);
        var posBeforeMove = node.Position;

        keyboardHandler.HandleKeyPress(Key.Right); // Move right by 1
        keyboardHandler.HandleKeyPress(Key.Down);  // Move down by 1

        Console.WriteLine($"  Position before: ({posBeforeMove.X}, {posBeforeMove.Y})");
        Console.WriteLine($"  Position after arrows: ({node.Position.X}, {node.Position.Y})");
        Console.WriteLine($"  ✓ Moved by: ({node.Position.X - posBeforeMove.X}, {node.Position.Y - posBeforeMove.Y})");
        Console.WriteLine();

        // Test 3: Large steps with Shift
        Console.WriteLine("Test 3: Large Steps (Shift+Arrow)");
        executor.Clear(); // Clear command history
        model.ClearSelection();
        node.Position = new Point(10, 10);
        model.SelectNode(node.GraphNode);

        keyboardHandler.HandleKeyPress(Key.Right, KeyModifiers.Shift); // Move right by 5

        Console.WriteLine($"  Moved from (10, 10) to ({node.Position.X}, {node.Position.Y})");
        Console.WriteLine($"  ✓ Large step: {node.Position.X - 10 == 5}");
        Console.WriteLine();

        // Test 4: Viewport panning
        Console.WriteLine("Test 4: Viewport Panning (Ctrl+Arrow)");
        var camBefore = viewport.CameraPosition;

        keyboardHandler.HandleKeyPress(Key.Left, KeyModifiers.Ctrl);  // Pan left
        keyboardHandler.HandleKeyPress(Key.Up, KeyModifiers.Ctrl);    // Pan up

        Console.WriteLine($"  Camera before: ({camBefore.X}, {camBefore.Y})");
        Console.WriteLine($"  Camera after: ({viewport.CameraPosition.X}, {viewport.CameraPosition.Y})");
        Console.WriteLine($"  ✓ Camera moved: {viewport.CameraPosition != camBefore}");
        Console.WriteLine();

        // Test 5: Select All
        Console.WriteLine("Test 5: Select All (Ctrl+A)");
        model.ClearSelection();
        keyboardHandler.HandleKeyPress(Key.A, KeyModifiers.Ctrl);

        var selectedCount = model.GetSelectedNodes().Count();
        Console.WriteLine($"  Total nodes: {model.NodeCount}");
        Console.WriteLine($"  Selected: {selectedCount}");
        Console.WriteLine($"  ✓ All selected: {selectedCount == model.NodeCount}");
        Console.WriteLine();

        // Test 6: Escape to clear selection
        Console.WriteLine("Test 6: Clear Selection (Escape)");
        keyboardHandler.HandleKeyPress(Key.Escape);

        Console.WriteLine($"  Selected after Escape: {model.GetSelectedNodes().Count()}");
        Console.WriteLine($"  ✓ Selection cleared: {model.GetSelectedNodes().Count() == 0}");
        Console.WriteLine();

        // Test 7: Delete
        Console.WriteLine("Test 7: Delete Selected (Delete)");
        var nodeToDelete = model.Nodes.First();
        model.SelectNode(nodeToDelete.GraphNode);
        var countBefore = model.NodeCount;

        keyboardHandler.HandleKeyPress(Key.Delete);

        Console.WriteLine($"  Nodes before: {countBefore}");
        Console.WriteLine($"  Nodes after: {model.NodeCount}");
        Console.WriteLine($"  ✓ Node deleted: {model.NodeCount == countBefore - 1}");
        Console.WriteLine();

        // Test 8: Command Palette Search
        Console.WriteLine("Test 8: Command Palette Search");
        var searchResults = commandPalette.Search("undo");

        Console.WriteLine($"  Search for 'undo':");
        foreach (var cmd in searchResults.Take(3))
        {
            Console.WriteLine($"    - {cmd}");
        }
        Console.WriteLine($"  ✓ Found {searchResults.Count} results");
        Console.WriteLine();

        // Test 9: Command Palette Execution
        Console.WriteLine("Test 9: Execute Command via Palette");
        var executed = commandPalette.Execute("edit.undo");

        Console.WriteLine($"  Executed 'edit.undo': {executed}");
        Console.WriteLine($"  Nodes after undo: {model.NodeCount}");
        Console.WriteLine($"  ✓ Delete was undone: {model.NodeCount == countBefore}");
        Console.WriteLine();

        // Test 10: Shortcut Descriptions
        Console.WriteLine("Test 10: Available Shortcuts");
        var shortcuts = keyboardHandler.GetShortcutDescriptions();

        Console.WriteLine($"  Total shortcuts registered: {shortcuts.Count}");
        Console.WriteLine("  Sample shortcuts:");
        foreach (var (shortcut, desc) in shortcuts.Take(5))
        {
            Console.WriteLine($"    {shortcut,-20} - {desc}");
        }
        Console.WriteLine();

        Console.WriteLine("=== Summary ===");
        Console.WriteLine("Phase 6 Features Demonstrated:");
        Console.WriteLine("  ✓ Undo/Redo shortcuts (Ctrl+Z, Ctrl+Y)");
        Console.WriteLine("  ✓ Arrow key navigation (1px steps)");
        Console.WriteLine("  ✓ Large steps (Shift+Arrow = 5px)");
        Console.WriteLine("  ✓ Viewport panning (Ctrl+Arrow)");
        Console.WriteLine("  ✓ Select All (Ctrl+A)");
        Console.WriteLine("  ✓ Clear selection (Escape)");
        Console.WriteLine("  ✓ Delete selected (Delete)");
        Console.WriteLine("  ✓ Command palette with search");
        Console.WriteLine("  ✓ Customizable shortcuts");
        Console.WriteLine($"\nTotal shortcuts: {shortcuts.Count}");
        Console.WriteLine($"Total commands: {commandPalette.GetAllCommands().Count}");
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

    private static CommandPalette CreateCommandPalette(GraphModel model, CommandExecutor executor, Viewport viewport)
    {
        var palette = new CommandPalette();

        // Edit commands
        palette.Register("edit.undo", "Undo", "Undo the last action",
            () => { if (executor.CanUndo) executor.Undo(); },
            KeyboardShortcut.Undo);

        palette.Register("edit.redo", "Redo", "Redo the last undone action",
            () => { if (executor.CanRedo) executor.Redo(); },
            KeyboardShortcut.Redo);

        palette.Register("edit.delete", "Delete Selected", "Delete all selected nodes",
            () =>
            {
                foreach (var node in model.GetSelectedNodes().ToList())
                {
                    var cmd = new DeleteNodeCommand(model, node.GraphNode);
                    executor.Execute(cmd);
                }
            },
            KeyboardShortcut.Delete);

        palette.Register("edit.selectAll", "Select All", "Select all nodes in the graph",
            () =>
            {
                foreach (var node in model.Nodes)
                {
                    node.IsSelected = true;
                }
            },
            KeyboardShortcut.SelectAll);

        palette.Register("edit.clearSelection", "Clear Selection", "Deselect all nodes",
            () => model.ClearSelection(),
            KeyboardShortcut.Escape);

        // View commands
        palette.Register("view.resetCamera", "Reset Camera", "Reset camera to origin (0, 0)",
            () => viewport.CameraPosition = Point.Empty,
            new KeyboardShortcut(Key.Home));

        palette.Register("view.focusSelection", "Focus Selection", "Center camera on selected nodes",
            () =>
            {
                var selected = model.GetSelectedNodes().ToList();
                if (selected.Count > 0)
                {
                    var avgX = (int)selected.Average(n => n.Position.X + n.Size.Width / 2);
                    var avgY = (int)selected.Average(n => n.Position.Y + n.Size.Height / 2);
                    viewport.CenterOn(new Point(avgX, avgY));
                }
            },
            new KeyboardShortcut(Key.F, KeyModifiers.Ctrl));

        // Help command
        palette.Register("help.shortcuts", "Show Keyboard Shortcuts", "Display all available keyboard shortcuts",
            () => Console.WriteLine("Shortcuts help goes here..."));

        return palette;
    }
}
