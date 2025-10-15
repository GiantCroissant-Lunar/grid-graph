using Plate.GridGraph.Commands;
using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.Tests.Commands;

public class CommandExecutorTests
{
    [Fact]
    public void Constructor_WithInvalidMaxLevels_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new CommandExecutor(0));
        Assert.Throws<ArgumentException>(() => new CommandExecutor(-1));
    }

    [Fact]
    public void Execute_AddsCommandToUndoStack()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);

        // Act
        executor.Execute(command);

        // Assert
        Assert.True(executor.CanUndo);
        Assert.False(executor.CanRedo);
        Assert.Equal(1, executor.UndoCount);
    }

    [Fact]
    public void Execute_ClearsRedoStack()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command1 = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);
        var command2 = new AddNodeCommand(model, "Node2", typeof(string), Point.Empty);

        executor.Execute(command1);
        executor.Undo();

        // Act
        executor.Execute(command2);

        // Assert
        Assert.False(executor.CanRedo);
        Assert.Equal(0, executor.RedoCount);
    }

    [Fact]
    public void Execute_ThrowsException_WhenCannotExecute()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "", typeof(string), Point.Empty); // Empty name

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => executor.Execute(command));
    }

    [Fact]
    public void Undo_RevertsLastCommand()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);

        executor.Execute(command);
        var initialCount = model.NodeCount;

        // Act
        executor.Undo();

        // Assert
        Assert.Equal(initialCount - 1, model.NodeCount);
        Assert.False(executor.CanUndo);
        Assert.True(executor.CanRedo);
    }

    [Fact]
    public void Undo_ThrowsException_WhenNothingToUndo()
    {
        // Arrange
        var executor = new CommandExecutor();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => executor.Undo());
    }

    [Fact]
    public void Redo_ReappliesUndoneCommand()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);

        executor.Execute(command);
        executor.Undo();
        var countAfterUndo = model.NodeCount;

        // Act
        executor.Redo();

        // Assert
        Assert.Equal(countAfterUndo + 1, model.NodeCount);
        Assert.True(executor.CanUndo);
        Assert.False(executor.CanRedo);
    }

    [Fact]
    public void Redo_ThrowsException_WhenNothingToRedo()
    {
        // Arrange
        var executor = new CommandExecutor();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => executor.Redo());
    }

    [Fact]
    public void MaxUndoLevels_LimitsStackSize()
    {
        // Arrange
        var executor = new CommandExecutor(maxUndoLevels: 3);
        var model = new GraphModel();

        // Act - Execute 5 commands
        for (int i = 0; i < 5; i++)
        {
            var command = new AddNodeCommand(model, $"Node{i}", typeof(string), Point.Empty);
            executor.Execute(command);
        }

        // Assert - Only 3 commands in undo stack
        Assert.Equal(3, executor.UndoCount);
    }

    [Fact]
    public void Clear_RemovesAllHistory()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);

        executor.Execute(command);
        executor.Undo();

        // Act
        executor.Clear();

        // Assert
        Assert.False(executor.CanUndo);
        Assert.False(executor.CanRedo);
        Assert.Equal(0, executor.UndoCount);
        Assert.Equal(0, executor.RedoCount);
    }

    [Fact]
    public void GetUndoDescription_ReturnsCorrectDescription()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "TestNode", typeof(string), Point.Empty);

        executor.Execute(command);

        // Act
        var description = executor.GetUndoDescription();

        // Assert
        Assert.NotNull(description);
        Assert.Contains("TestNode", description);
    }

    [Fact]
    public void GetRedoDescription_ReturnsCorrectDescription()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "TestNode", typeof(string), Point.Empty);

        executor.Execute(command);
        executor.Undo();

        // Act
        var description = executor.GetRedoDescription();

        // Assert
        Assert.NotNull(description);
        Assert.Contains("TestNode", description);
    }

    [Fact]
    public void CommandExecuted_EventRaised()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);
        var eventRaised = false;

        executor.CommandExecuted += (sender, e) =>
        {
            eventRaised = true;
            Assert.Equal(command.Description, e.Description);
        };

        // Act
        executor.Execute(command);

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public void CommandUndone_EventRaised()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);
        var eventRaised = false;

        executor.Execute(command);

        executor.CommandUndone += (sender, e) =>
        {
            eventRaised = true;
        };

        // Act
        executor.Undo();

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public void CommandRedone_EventRaised()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);
        var eventRaised = false;

        executor.Execute(command);
        executor.Undo();

        executor.CommandRedone += (sender, e) =>
        {
            eventRaised = true;
        };

        // Act
        executor.Redo();

        // Assert
        Assert.True(eventRaised);
    }
}
