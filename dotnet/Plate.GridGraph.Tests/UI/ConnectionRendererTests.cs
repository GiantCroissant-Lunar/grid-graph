using Plate.GridGraph.Core.Models;
using Plate.GridGraph.UI;

namespace Plate.GridGraph.Tests.UI;

public class ConnectionRendererTests
{
    [Fact]
    public void RenderToBuffer_HorizontalLine_RendersCorrectly()
    {
        // Arrange
        var buffer = CreateBuffer(20, 10);
        var path = new List<Point>
        {
            new Point(5, 5),
            new Point(15, 5)
        };

        // Act
        ConnectionRenderer.RenderToBuffer(path, buffer, directed: false);

        // Assert - should have horizontal line characters
        for (int x = 5; x <= 15; x++)
        {
            Assert.NotEqual(' ', buffer[5, x]);
        }
    }

    [Fact]
    public void RenderToBuffer_VerticalLine_RendersCorrectly()
    {
        // Arrange
        var buffer = CreateBuffer(20, 20);
        var path = new List<Point>
        {
            new Point(10, 5),
            new Point(10, 15)
        };

        // Act
        ConnectionRenderer.RenderToBuffer(path, buffer, directed: false);

        // Assert - should have vertical line characters
        for (int y = 5; y <= 15; y++)
        {
            Assert.NotEqual(' ', buffer[y, 10]);
        }
    }

    [Fact]
    public void RenderToBuffer_DirectedConnection_HasArrow()
    {
        // Arrange
        var buffer = CreateBuffer(20, 10);
        var path = new List<Point>
        {
            new Point(5, 5),
            new Point(15, 5)
        };

        // Act
        ConnectionRenderer.RenderToBuffer(path, buffer, directed: true);

        // Assert - last character should be an arrow
        var lastChar = buffer[5, 15];
        Assert.True(lastChar == '►' || lastChar == '◄' || lastChar == '▲' || lastChar == '▼',
            $"Expected arrow character, got '{lastChar}'");
    }

    [Fact]
    public void RenderToBuffer_UndirectedConnection_NoArrow()
    {
        // Arrange
        var buffer = CreateBuffer(20, 10);
        var path = new List<Point>
        {
            new Point(5, 5),
            new Point(15, 5)
        };

        // Act
        ConnectionRenderer.RenderToBuffer(path, buffer, directed: false);

        // Assert - should have line character, not arrow
        var lastChar = buffer[5, 15];
        Assert.True(lastChar == '─' || lastChar == '│',
            $"Expected line character, got '{lastChar}'");
    }

    [Fact]
    public void RenderToBuffer_EmptyPath_DoesNotCrash()
    {
        // Arrange
        var buffer = CreateBuffer(20, 10);
        var path = new List<Point>();

        // Act & Assert - should not throw
        ConnectionRenderer.RenderToBuffer(path, buffer, directed: false);
    }

    [Fact]
    public void RenderToBuffer_SinglePoint_DoesNotCrash()
    {
        // Arrange
        var buffer = CreateBuffer(20, 10);
        var path = new List<Point> { new Point(10, 5) };

        // Act & Assert - should not throw
        ConnectionRenderer.RenderToBuffer(path, buffer, directed: false);
    }

    [Fact]
    public void RenderToBuffer_ManhattanPath_RendersAllSegments()
    {
        // Arrange
        var buffer = CreateBuffer(40, 30);
        var path = new List<Point>
        {
            new Point(5, 10),   // Start
            new Point(15, 10),  // Horizontal
            new Point(15, 20),  // Vertical
            new Point(25, 20)   // Horizontal to end
        };

        // Act
        ConnectionRenderer.RenderToBuffer(path, buffer, directed: false);

        // Assert - check that all segments have characters
        // First horizontal segment
        for (int x = 5; x <= 15; x++)
        {
            Assert.NotEqual(' ', buffer[10, x]);
        }

        // Vertical segment
        for (int y = 10; y <= 20; y++)
        {
            Assert.NotEqual(' ', buffer[y, 15]);
        }

        // Second horizontal segment
        for (int x = 15; x <= 25; x++)
        {
            Assert.NotEqual(' ', buffer[20, x]);
        }
    }

    [Fact]
    public void RenderToBuffer_OutOfBounds_DoesNotCrash()
    {
        // Arrange
        var buffer = CreateBuffer(10, 10);
        var path = new List<Point>
        {
            new Point(-5, 5),
            new Point(20, 5)
        };

        // Act & Assert - should clip gracefully
        ConnectionRenderer.RenderToBuffer(path, buffer, directed: false);

        // Should have rendered what was in bounds
        bool hasContent = false;
        for (int x = 0; x < 10; x++)
        {
            if (buffer[5, x] != ' ')
            {
                hasContent = true;
                break;
            }
        }
        Assert.True(hasContent);
    }

    [Fact]
    public void GetLineChar_Horizontal_ReturnsHorizontalChar()
    {
        // Arrange
        var from = new Point(5, 10);
        var to = new Point(15, 10);

        // Act
        var ch = ConnectionRenderer.GetLineChar(from, to);

        // Assert
        Assert.Equal('─', ch);
    }

    [Fact]
    public void GetLineChar_Vertical_ReturnsVerticalChar()
    {
        // Arrange
        var from = new Point(10, 5);
        var to = new Point(10, 15);

        // Act
        var ch = ConnectionRenderer.GetLineChar(from, to);

        // Assert
        Assert.Equal('│', ch);
    }

    [Fact]
    public void GetLineChar_Diagonal_ReturnsSpace()
    {
        // Arrange
        var from = new Point(5, 5);
        var to = new Point(15, 15);

        // Act
        var ch = ConnectionRenderer.GetLineChar(from, to);

        // Assert - diagonal not supported, returns space
        Assert.Equal(' ', ch);
    }

    [Fact]
    public void RenderStraight_CreatesDirectPath()
    {
        // Arrange
        var buffer = CreateBuffer(20, 20);
        var start = new Point(5, 10);
        var end = new Point(15, 10);

        // Act
        ConnectionRenderer.RenderStraight(start, end, buffer);

        // Assert
        for (int x = 5; x <= 15; x++)
        {
            Assert.NotEqual(' ', buffer[10, x]);
        }
    }

    [Fact]
    public void CreateLabel_ReturnsFormattedString()
    {
        // Act
        var label = ConnectionRenderer.CreateLabel(42);

        // Assert
        Assert.Equal("[42]", label);
    }

    private static char[,] CreateBuffer(int width, int height)
    {
        var buffer = new char[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                buffer[y, x] = ' ';
            }
        }
        return buffer;
    }
}
