using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.Commands;
using Plate.GridGraph.UI;

namespace Plate.GridGraph.Tests.UI;

public class KeyboardShortcutHandlerTests
{
    [Fact]
    public void HandleKeyPress_Undo_ExecutesUndo()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        var moveCmd = new MoveNodeCommand(node, new Point(20, 20));
        executor.Execute(moveCmd);

        // Act
        var handled = handler.HandleKeyPress(Key.Z, KeyModifiers.Ctrl);

        // Assert
        Assert.True(handled);
        Assert.Equal(new Point(10, 10), node.Position);
    }

    [Fact]
    public void HandleKeyPress_Redo_ExecutesRedo()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        var moveCmd = new MoveNodeCommand(node, new Point(20, 20));
        executor.Execute(moveCmd);
        executor.Undo();

        // Act
        var handled = handler.HandleKeyPress(Key.Y, KeyModifiers.Ctrl);

        // Assert
        Assert.True(handled);
        Assert.Equal(new Point(20, 20), node.Position);
    }

    [Fact]
    public void HandleKeyPress_Delete_DeletesSelectedNodes()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        model.SelectNode(node.GraphNode);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        var handled = handler.HandleKeyPress(Key.Delete);

        // Assert
        Assert.True(handled);
        Assert.Equal(0, model.NodeCount);
    }

    [Fact]
    public void HandleKeyPress_SelectAll_SelectsAllNodes()
    {
        // Arrange
        var model = new GraphModel();
        model.AddNode("Node1", typeof(string), new Point(10, 10));
        model.AddNode("Node2", typeof(string), new Point(20, 20));
        model.AddNode("Node3", typeof(string), new Point(30, 30));

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        var handled = handler.HandleKeyPress(Key.A, KeyModifiers.Ctrl);

        // Assert
        Assert.True(handled);
        Assert.Equal(3, model.GetSelectedNodes().Count());
    }

    [Fact]
    public void HandleKeyPress_Escape_ClearsSelection()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        model.SelectNode(node.GraphNode);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        var handled = handler.HandleKeyPress(Key.Escape);

        // Assert
        Assert.True(handled);
        Assert.Equal(0, model.GetSelectedNodes().Count());
    }

    [Fact]
    public void HandleKeyPress_ArrowRight_MovesSelectedNode()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        model.SelectNode(node.GraphNode);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        var handled = handler.HandleKeyPress(Key.Right);

        // Assert
        Assert.True(handled);
        Assert.Equal(new Point(11, 10), node.Position); // Moved by 1
    }

    [Fact]
    public void HandleKeyPress_ShiftArrowRight_MovesSelectedNodeByLargeStep()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        model.SelectNode(node.GraphNode);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        var handled = handler.HandleKeyPress(Key.Right, KeyModifiers.Shift);

        // Assert
        Assert.True(handled);
        Assert.Equal(new Point(15, 10), node.Position); // Moved by 5
    }

    [Fact]
    public void HandleKeyPress_CtrlArrowLeft_PansViewport()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        var originalCameraPos = viewport.CameraPosition;

        // Act
        var handled = handler.HandleKeyPress(Key.Left, KeyModifiers.Ctrl);

        // Assert
        Assert.True(handled);
        Assert.NotEqual(originalCameraPos, viewport.CameraPosition);
    }

    [Fact]
    public void HandleKeyPress_Home_ResetsCamera()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        viewport.CameraPosition = new Point(100, 100);

        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        var handled = handler.HandleKeyPress(Key.Home);

        // Assert
        Assert.True(handled);
        Assert.Equal(Point.Empty, viewport.CameraPosition);
    }

    [Fact]
    public void HandleKeyPress_CtrlF_FocusesSelection()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(100, 100));
        node.Size = new Size(15, 5);
        model.SelectNode(node.GraphNode);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        var handled = handler.HandleKeyPress(Key.F, KeyModifiers.Ctrl);

        // Assert
        Assert.True(handled);
        Assert.NotEqual(Point.Empty, viewport.CameraPosition);
    }

    [Fact]
    public void HandleKeyPress_UnknownShortcut_ReturnsFalse()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        var handled = handler.HandleKeyPress(Key.Q, KeyModifiers.Ctrl | KeyModifiers.Alt);

        // Assert
        Assert.False(handled);
    }

    [Fact]
    public void HandleKeyPress_MoveLockedNode_DoesNotMove()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.IsLocked = true;
        model.SelectNode(node.GraphNode);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        handler.HandleKeyPress(Key.Right);

        // Assert
        Assert.Equal(new Point(10, 10), node.Position); // Should not move
    }

    [Fact]
    public void Register_CustomShortcut_WorksCorrectly()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        var executed = false;
        handler.Register(new KeyboardShortcut(Key.T, KeyModifiers.Ctrl), () => executed = true);

        // Act
        var handled = handler.HandleKeyPress(Key.T, KeyModifiers.Ctrl);

        // Assert
        Assert.True(handled);
        Assert.True(executed);
    }

    [Fact]
    public void Unregister_RemovesShortcut()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        var shortcut = new KeyboardShortcut(Key.T, KeyModifiers.Ctrl);
        handler.Register(shortcut, () => { });
        handler.Unregister(shortcut);

        // Act
        var handled = handler.HandleKeyPress(Key.T, KeyModifiers.Ctrl);

        // Assert
        Assert.False(handled);
    }

    [Fact]
    public void GetShortcutDescriptions_ReturnsAllShortcuts()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new KeyboardShortcutHandler(model, executor, viewport);

        // Act
        var descriptions = handler.GetShortcutDescriptions();

        // Assert
        Assert.NotEmpty(descriptions);
        Assert.Contains(descriptions, kvp => kvp.Value.Contains("Undo"));
        Assert.Contains(descriptions, kvp => kvp.Value.Contains("Redo"));
    }
}
