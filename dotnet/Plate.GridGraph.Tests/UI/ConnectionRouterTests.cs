using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.UI;

namespace Plate.GridGraph.Tests.UI;

public class ConnectionRouterTests
{
    [Fact]
    public void RouteManhattan_SimpleHorizontal_CreatesThreeSegments()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(0, 10));
        source.Size = new Size(15, 5);

        var target = model.AddNode("Target", typeof(string), new Point(30, 10));
        target.Size = new Size(15, 5);

        // Act
        var path = ConnectionRouter.RouteManhattan(source, target);

        // Assert
        Assert.Equal(4, path.Count); // Start, mid-horizontal, mid-vertical, end
    }

    [Fact]
    public void RouteManhattan_StartsAtSourceEdge()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(0, 10));
        source.Size = new Size(15, 5);

        var target = model.AddNode("Target", typeof(string), new Point(30, 10));
        target.Size = new Size(15, 5);

        // Act
        var path = ConnectionRouter.RouteManhattan(source, target);

        // Assert - first point should be at right edge of source
        Assert.Equal(14, path[0].X); // Position + Width - 1 = 0 + 15 - 1
        Assert.Equal(12, path[0].Y); // Position + Height / 2 = 10 + 5/2
    }

    [Fact]
    public void RouteManhattan_EndsAtTargetEdge()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(0, 10));
        source.Size = new Size(15, 5);

        var target = model.AddNode("Target", typeof(string), new Point(30, 10));
        target.Size = new Size(15, 5);

        // Act
        var path = ConnectionRouter.RouteManhattan(source, target);

        // Assert - last point should be at left edge of target
        Assert.Equal(30, path[^1].X); // Target position
        Assert.Equal(12, path[^1].Y); // Target position + Height / 2
    }

    [Fact]
    public void GetConnectionPoint_LeftSide_ReturnsCorrectPoint()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node", typeof(string), new Point(10, 20));
        node.Size = new Size(15, 5);

        // Act
        var point = ConnectionRouter.GetConnectionPoint(node, ConnectionSide.Left);

        // Assert
        Assert.Equal(10, point.X); // Left edge
        Assert.Equal(22, point.Y); // Center Y: 20 + 5/2 = 22
    }

    [Fact]
    public void GetConnectionPoint_RightSide_ReturnsCorrectPoint()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node", typeof(string), new Point(10, 20));
        node.Size = new Size(15, 5);

        // Act
        var point = ConnectionRouter.GetConnectionPoint(node, ConnectionSide.Right);

        // Assert
        Assert.Equal(24, point.X); // Right edge: 10 + 15 - 1 = 24
        Assert.Equal(22, point.Y); // Center Y: 20 + 5/2 = 22
    }

    [Fact]
    public void GetConnectionPoint_TopSide_ReturnsCorrectPoint()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node", typeof(string), new Point(10, 20));
        node.Size = new Size(15, 5);

        // Act
        var point = ConnectionRouter.GetConnectionPoint(node, ConnectionSide.Top);

        // Assert
        Assert.Equal(17, point.X); // Center X: 10 + 15/2 = 17
        Assert.Equal(20, point.Y); // Top edge
    }

    [Fact]
    public void GetConnectionPoint_BottomSide_ReturnsCorrectPoint()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node", typeof(string), new Point(10, 20));
        node.Size = new Size(15, 5);

        // Act
        var point = ConnectionRouter.GetConnectionPoint(node, ConnectionSide.Bottom);

        // Assert
        Assert.Equal(17, point.X); // Center X: 10 + 15/2 = 17
        Assert.Equal(24, point.Y); // Bottom edge: 20 + 5 - 1 = 24
    }

    [Fact]
    public void RouteAutomatic_TargetToRight_ExitsFromRight()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(0, 10));
        source.Size = new Size(15, 5);

        var target = model.AddNode("Target", typeof(string), new Point(30, 10));
        target.Size = new Size(15, 5);

        // Act
        var path = ConnectionRouter.RouteAutomatic(source, target);

        // Assert - should start at right edge of source
        Assert.True(path.Count >= 2);
        Assert.True(path[0].X > source.Position.X + source.Size.Width / 2);
    }

    [Fact]
    public void RouteAutomatic_TargetAbove_ExitsFromTop()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(10, 20));
        source.Size = new Size(15, 5);

        var target = model.AddNode("Target", typeof(string), new Point(10, 0));
        target.Size = new Size(15, 5);

        // Act
        var path = ConnectionRouter.RouteAutomatic(source, target);

        // Assert - should start at top edge of source
        Assert.True(path.Count >= 2);
        Assert.True(path[0].Y <= source.Position.Y);
    }

    [Fact]
    public void RouteAutomatic_TargetBelow_ExitsFromBottom()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(10, 0));
        source.Size = new Size(15, 5);

        var target = model.AddNode("Target", typeof(string), new Point(10, 20));
        target.Size = new Size(15, 5);

        // Act
        var path = ConnectionRouter.RouteAutomatic(source, target);

        // Assert - should start at bottom edge of source
        Assert.True(path.Count >= 2);
        Assert.True(path[0].Y >= source.Position.Y + source.Size.Height - 1);
    }

    [Fact]
    public void RouteAutomatic_AlwaysStartsAndEnds()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(0, 0));
        var target = model.AddNode("Target", typeof(string), new Point(50, 50));

        // Act
        var path = ConnectionRouter.RouteAutomatic(source, target);

        // Assert
        Assert.True(path.Count >= 2);
        Assert.NotEqual(Point.Empty, path[0]);
        Assert.NotEqual(Point.Empty, path[^1]);
    }

    [Fact]
    public void RouteAutomatic_PathIsOrthogonal()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(0, 0));
        var target = model.AddNode("Target", typeof(string), new Point(30, 20));

        // Act
        var path = ConnectionRouter.RouteAutomatic(source, target);

        // Assert - all segments should be either horizontal or vertical
        for (int i = 0; i < path.Count - 1; i++)
        {
            var from = path[i];
            var to = path[i + 1];

            bool isHorizontal = from.Y == to.Y;
            bool isVertical = from.X == to.X;

            Assert.True(isHorizontal || isVertical,
                $"Segment {i} from ({from.X},{from.Y}) to ({to.X},{to.Y}) is neither horizontal nor vertical");
        }
    }
}
