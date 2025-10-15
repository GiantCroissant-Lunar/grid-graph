using Plate.GridGraph.UI;

namespace Plate.GridGraph.Tests.UI;

public class CommandPaletteTests
{
    [Fact]
    public void Register_AddsCommand()
    {
        // Arrange
        var palette = new CommandPalette();

        // Act
        palette.Register("test.cmd", "Test Command", "A test command", () => { });

        // Assert
        var commands = palette.GetAllCommands();
        Assert.Single(commands);
        Assert.Equal("Test Command", commands.First().DisplayName);
    }

    [Fact]
    public void Execute_ExistingCommand_ExecutesHandler()
    {
        // Arrange
        var palette = new CommandPalette();
        var executed = false;
        palette.Register("test.cmd", "Test", "Test", () => executed = true);

        // Act
        var result = palette.Execute("test.cmd");

        // Assert
        Assert.True(result);
        Assert.True(executed);
    }

    [Fact]
    public void Execute_NonExistentCommand_ReturnsFalse()
    {
        // Arrange
        var palette = new CommandPalette();

        // Act
        var result = palette.Execute("nonexistent");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Execute_CaseInsensitive_Works()
    {
        // Arrange
        var palette = new CommandPalette();
        var executed = false;
        palette.Register("TEST.CMD", "Test", "Test", () => executed = true);

        // Act
        var result = palette.Execute("test.cmd");

        // Assert
        Assert.True(result);
        Assert.True(executed);
    }

    [Fact]
    public void Unregister_RemovesCommand()
    {
        // Arrange
        var palette = new CommandPalette();
        palette.Register("test.cmd", "Test", "Test", () => { });

        // Act
        palette.Unregister("test.cmd");

        // Assert
        var commands = palette.GetAllCommands();
        Assert.Empty(commands);
    }

    [Fact]
    public void Search_EmptyQuery_ReturnsAllCommands()
    {
        // Arrange
        var palette = new CommandPalette();
        palette.Register("cmd1", "Command 1", "First", () => { });
        palette.Register("cmd2", "Command 2", "Second", () => { });

        // Act
        var results = palette.Search("");

        // Assert
        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void Search_MatchingQuery_ReturnsRelevantCommands()
    {
        // Arrange
        var palette = new CommandPalette();
        palette.Register("edit.undo", "Undo", "Undo last action", () => { });
        palette.Register("edit.redo", "Redo", "Redo last action", () => { });
        palette.Register("file.save", "Save", "Save file", () => { });

        // Act
        var results = palette.Search("undo");

        // Assert
        Assert.Single(results);
        Assert.Equal("Undo", results[0].DisplayName);
    }

    [Fact]
    public void Search_PartialMatch_ReturnsResults()
    {
        // Arrange
        var palette = new CommandPalette();
        palette.Register("edit.undo", "Edit Undo", "Undo last action", () => { });
        palette.Register("edit.redo", "Edit Redo", "Redo last action", () => { });

        // Act
        var results = palette.Search("edit");

        // Assert
        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void Search_NoMatch_ReturnsEmpty()
    {
        // Arrange
        var palette = new CommandPalette();
        palette.Register("edit.undo", "Undo", "Undo", () => { });

        // Act
        var results = palette.Search("nonexistent");

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void Search_CaseInsensitive_Works()
    {
        // Arrange
        var palette = new CommandPalette();
        palette.Register("edit.undo", "Undo Action", "Undo", () => { });

        // Act
        var results = palette.Search("UNDO");

        // Assert
        Assert.Single(results);
    }

    [Fact]
    public void Search_AcronymMatch_Works()
    {
        // Arrange
        var palette = new CommandPalette();
        palette.Register("edit.deleteNode", "Delete Node", "Delete a node", () => { });

        // Act
        var results = palette.Search("dn");

        // Assert
        Assert.Single(results);
        Assert.Equal("Delete Node", results[0].DisplayName);
    }

    [Fact]
    public void Search_SortsByRelevance_ExactMatchFirst()
    {
        // Arrange
        var palette = new CommandPalette();
        palette.Register("cmd1", "Test Other", "Contains test", () => { });
        palette.Register("cmd2", "Contains Test Word", "Other", () => { });
        palette.Register("cmd3", "Test", "Exact match", () => { });

        // Act
        var results = palette.Search("test");

        // Assert - exact match should be first
        Assert.Equal("Test", results[0].DisplayName);
    }

    [Fact]
    public void GetAllCommands_ReturnsSortedCommands()
    {
        // Arrange
        var palette = new CommandPalette();
        palette.Register("cmd3", "Zebra", "Last", () => { });
        palette.Register("cmd1", "Apple", "First", () => { });
        palette.Register("cmd2", "Banana", "Second", () => { });

        // Act
        var commands = palette.GetAllCommands();

        // Assert
        Assert.Equal(3, commands.Count);
        Assert.Equal("Apple", commands.ElementAt(0).DisplayName);
        Assert.Equal("Banana", commands.ElementAt(1).DisplayName);
        Assert.Equal("Zebra", commands.ElementAt(2).DisplayName);
    }

    [Fact]
    public void CommandDefinition_ToString_IncludesShortcut()
    {
        // Arrange
        var shortcut = new KeyboardShortcut(Key.Z, KeyModifiers.Ctrl);
        var command = new CommandDefinition
        {
            Id = "edit.undo",
            DisplayName = "Undo",
            Description = "Undo last action",
            Handler = () => { },
            Shortcut = shortcut
        };

        // Act
        var str = command.ToString();

        // Assert
        Assert.Contains("Undo", str);
        Assert.Contains("Ctrl", str);
    }

    [Fact]
    public void CommandDefinition_ToString_WithoutShortcut()
    {
        // Arrange
        var command = new CommandDefinition
        {
            Id = "test",
            DisplayName = "Test Command",
            Description = "Test",
            Handler = () => { }
        };

        // Act
        var str = command.ToString();

        // Assert
        Assert.Equal("Test Command", str);
    }
}
