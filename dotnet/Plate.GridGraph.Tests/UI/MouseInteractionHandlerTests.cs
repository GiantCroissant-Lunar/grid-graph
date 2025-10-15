using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.Commands;
using Plate.GridGraph.UI;

namespace Plate.GridGraph.Tests.UI;

public class MouseInteractionHandlerTests
{
    [Fact]
    public void IsPointInNode_PointInside_ReturnsTrue()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        // Act & Assert
        Assert.True(MouseInteractionHandler.IsPointInNode(new Point(10, 10), node)); // Top-left corner
        Assert.True(MouseInteractionHandler.IsPointInNode(new Point(15, 12), node)); // Center
        Assert.True(MouseInteractionHandler.IsPointInNode(new Point(24, 14), node)); // Bottom-right (inside)
    }

    [Fact]
    public void IsPointInNode_PointOutside_ReturnsFalse()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        // Act & Assert
        Assert.False(MouseInteractionHandler.IsPointInNode(new Point(9, 10), node));   // Left of node
        Assert.False(MouseInteractionHandler.IsPointInNode(new Point(25, 10), node));  // Right of node
        Assert.False(MouseInteractionHandler.IsPointInNode(new Point(10, 9), node));   // Above node
        Assert.False(MouseInteractionHandler.IsPointInNode(new Point(10, 15), node));  // Below node
    }

    [Fact]
    public void HitTestNode_FindsNode()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        var hit = handler.HitTestNode(new Point(15, 12));

        // Assert
        Assert.NotNull(hit);
        Assert.Equal("Test", hit.DisplayName);
    }

    [Fact]
    public void HitTestNode_NoNode_ReturnsNull()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        var hit = handler.HitTestNode(new Point(50, 50));

        // Assert
        Assert.Null(hit);
    }

    [Fact]
    public void HitTestNode_OverlappingNodes_ReturnsTopmost()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Bottom", typeof(string), new Point(10, 10));
        node1.Size = new Size(15, 5);

        var node2 = model.AddNode("Top", typeof(string), new Point(12, 11));
        node2.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act - click in overlapping region
        var hit = handler.HitTestNode(new Point(15, 12));

        // Assert - should return the later node (drawn on top)
        Assert.NotNull(hit);
        Assert.Equal("Top", hit.DisplayName);
    }

    [Fact]
    public void OnClick_OnNode_SelectsNode()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnClick(new Point(15, 12), MouseButton.Left);

        // Assert
        Assert.True(node.IsSelected);
    }

    [Fact]
    public void OnClick_OnEmptySpace_ClearsSelection()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);
        node.IsSelected = true;

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnClick(new Point(50, 50), MouseButton.Left);

        // Assert
        Assert.False(node.IsSelected);
    }

    [Fact]
    public void OnMouseDown_OnNode_StartsNodeDrag()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnMouseDown(new Point(15, 12), MouseButton.Left);

        // Assert
        Assert.True(handler.IsDraggingNode);
        Assert.NotNull(handler.DraggedNode);
        Assert.Equal("Test", handler.DraggedNode.DisplayName);
    }

    [Fact]
    public void OnMouseDown_OnEmptySpace_StartsViewportDrag()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnMouseDown(new Point(50, 50), MouseButton.Left);

        // Assert
        Assert.True(handler.IsDraggingViewport);
        Assert.False(handler.IsDraggingNode);
    }

    [Fact]
    public void DragNode_UpdatesPosition()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnMouseDown(new Point(15, 12), MouseButton.Left);
        handler.OnMouseMove(new Point(20, 17)); // Move by (5, 5)

        // Assert
        Assert.Equal(new Point(15, 15), node.Position); // Original (10,10) + delta (5,5)
    }

    [Fact]
    public void DragNode_OnMouseUp_CreatesCommand()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnMouseDown(new Point(15, 12), MouseButton.Left);
        handler.OnMouseMove(new Point(20, 17));
        handler.OnMouseUp(new Point(20, 17), MouseButton.Left);

        // Assert
        Assert.False(handler.IsDraggingNode);
        Assert.True(executor.CanUndo);
        Assert.Equal(new Point(15, 15), node.Position);
    }

    [Fact]
    public void DragNode_NoMovement_DoesNotCreateCommand()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnMouseDown(new Point(15, 12), MouseButton.Left);
        handler.OnMouseUp(new Point(15, 12), MouseButton.Left); // Same position

        // Assert
        Assert.False(handler.IsDraggingNode);
        Assert.False(executor.CanUndo); // No command should be created
    }

    [Fact]
    public void DragViewport_PansCamera()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        var originalCameraPos = viewport.CameraPosition;

        // Act
        handler.OnMouseDown(new Point(40, 12), MouseButton.Left);
        handler.OnMouseMove(new Point(45, 17)); // Move by (5, 5)

        // Assert
        Assert.NotEqual(originalCameraPos, viewport.CameraPosition);
        Assert.True(handler.IsDraggingViewport);
    }

    [Fact]
    public void DragViewport_OnMouseUp_StopsDragging()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnMouseDown(new Point(40, 12), MouseButton.Left);
        handler.OnMouseMove(new Point(45, 17));
        handler.OnMouseUp(new Point(45, 17), MouseButton.Left);

        // Assert
        Assert.False(handler.IsDraggingViewport);
    }

    [Fact]
    public void CancelDrag_WhileDraggingNode_RestoresPosition()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnMouseDown(new Point(15, 12), MouseButton.Left);
        handler.OnMouseMove(new Point(25, 22)); // Move far away
        handler.CancelDrag();

        // Assert
        Assert.Equal(new Point(10, 10), node.Position); // Back to original
        Assert.False(handler.IsDraggingNode);
    }

    [Fact]
    public void CancelDrag_WhileDraggingViewport_StopsDragging()
    {
        // Arrange
        var model = new GraphModel();
        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act
        handler.OnMouseDown(new Point(40, 12), MouseButton.Left);
        handler.CancelDrag();

        // Assert
        Assert.False(handler.IsDraggingViewport);
    }

    [Fact]
    public void UndoRedo_AfterDrag_WorksCorrectly()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), new Point(10, 10));
        node.Size = new Size(15, 5);

        var viewport = new Viewport(new Size(80, 24));
        var executor = new CommandExecutor();
        var handler = new MouseInteractionHandler(model, viewport, executor);

        // Act - drag
        handler.OnMouseDown(new Point(15, 12), MouseButton.Left);
        handler.OnMouseMove(new Point(20, 17));
        handler.OnMouseUp(new Point(20, 17), MouseButton.Left);

        var positionAfterDrag = node.Position;

        // Undo
        executor.Undo();
        Assert.Equal(new Point(10, 10), node.Position);

        // Redo
        executor.Redo();
        Assert.Equal(positionAfterDrag, node.Position);
    }
}
