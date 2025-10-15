using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.UI;

namespace Plate.GridGraph.Tests.UI;

public class NodeRendererTests
{
    [Fact]
    public void Render_CreatesCorrectNumberOfLines()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), Point.Empty);
        node.Size = new Size(15, 5);

        // Act
        var lines = NodeRenderer.Render(node);

        // Assert
        Assert.Equal(5, lines.Length);
    }

    [Fact]
    public void Render_TopLineHasCorrectBorders()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), Point.Empty);
        node.Size = new Size(10, 3);

        // Act
        var lines = NodeRenderer.Render(node);

        // Assert - top line should be ┌────────┐
        Assert.Equal(10, lines[0].Length);
        Assert.Equal('┌', lines[0][0]);
        Assert.Equal('┐', lines[0][9]);
        Assert.Contains('─', lines[0]);
    }

    [Fact]
    public void Render_BottomLineHasCorrectBorders()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), Point.Empty);
        node.Size = new Size(10, 3);

        // Act
        var lines = NodeRenderer.Render(node);

        // Assert - bottom line should be └────────┘
        Assert.Equal(10, lines[2].Length);
        Assert.Equal('└', lines[2][0]);
        Assert.Equal('┘', lines[2][9]);
        Assert.Contains('─', lines[2]);
    }

    [Fact]
    public void Render_TitleLineContainsDisplayName()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("MyNode", typeof(string), Point.Empty);
        node.Size = new Size(15, 5);

        // Act
        var lines = NodeRenderer.Render(node);

        // Assert - title should be in second line
        Assert.Contains("MyNode", lines[1]);
    }

    [Fact]
    public void Render_AllLinesHaveCorrectWidth()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Test", typeof(string), Point.Empty);
        node.Size = new Size(20, 7);

        // Act
        var lines = NodeRenderer.Render(node);

        // Assert - all lines should have width 20
        foreach (var line in lines)
        {
            Assert.Equal(20, line.Length);
        }
    }

    [Fact]
    public void RenderSelected_UsesDoubleBorders()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Selected", typeof(string), Point.Empty);
        node.Size = new Size(15, 5);

        // Act
        var lines = NodeRenderer.RenderSelected(node);

        // Assert - double borders: ╔═╗ and ╚═╝
        Assert.Equal('╔', lines[0][0]);
        Assert.Equal('╗', lines[0][14]);
        Assert.Contains('═', lines[0]);

        Assert.Equal('╚', lines[4][0]);
        Assert.Equal('╝', lines[4][14]);
        Assert.Contains('═', lines[4]);
    }

    [Fact]
    public void RenderSelected_TitleLineContainsDisplayName()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Selected", typeof(string), Point.Empty);
        node.Size = new Size(15, 5);

        // Act
        var lines = NodeRenderer.RenderSelected(node);

        // Assert
        Assert.Contains("Selected", lines[1]);
    }

    [Fact]
    public void RenderCompact_SmallNode_ReturnsFilled()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Tiny", typeof(string), Point.Empty);
        node.Size = new Size(5, 2);

        // Act
        var lines = NodeRenderer.RenderCompact(node);

        // Assert - should be filled blocks
        Assert.Equal(2, lines.Length);
        Assert.Equal("█████", lines[0]);
        Assert.Equal("█████", lines[1]);
    }

    [Fact]
    public void RenderCompact_NormalNode_UsesStandardRender()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Normal", typeof(string), Point.Empty);
        node.Size = new Size(15, 5);

        // Act
        var linesCompact = NodeRenderer.RenderCompact(node);
        var linesStandard = NodeRenderer.Render(node);

        // Assert - should be the same
        Assert.Equal(linesStandard.Length, linesCompact.Length);
        for (int i = 0; i < linesStandard.Length; i++)
        {
            Assert.Equal(linesStandard[i], linesCompact[i]);
        }
    }

    [Fact]
    public void Render_LongName_TruncatesWithEllipsis()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("VeryLongNodeNameThatWillNotFit", typeof(string), Point.Empty);
        node.Size = new Size(15, 5);

        // Act
        var lines = NodeRenderer.Render(node);

        // Assert - title line should contain ellipsis
        Assert.Contains("…", lines[1]);
        Assert.Equal(15, lines[1].Length); // Width should still be correct
    }

    [Fact]
    public void Render_ShortName_CentersText()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Hi", typeof(string), Point.Empty);
        node.Size = new Size(15, 5);

        // Act
        var lines = NodeRenderer.Render(node);

        // Assert - "Hi" should be centered in width 13 (15 - 2 borders)
        var titleLine = lines[1];
        var contentStart = titleLine.IndexOf('H');
        var contentEnd = titleLine.IndexOf('i');

        Assert.True(contentStart > 1); // Should have left padding
        Assert.True(contentEnd < 13); // Should have right padding
    }
}
