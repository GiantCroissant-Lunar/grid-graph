using Plate.GridGraph.Core.Models;
using Plate.GridGraph.UI;

namespace Plate.GridGraph.Tests.UI;

public class ViewportTests
{
    [Fact]
    public void Constructor_InitializesWithCorrectSize()
    {
        // Arrange & Act
        var viewport = new Viewport(new Size(80, 24));

        // Assert
        Assert.Equal(80, viewport.ViewportSize.Width);
        Assert.Equal(24, viewport.ViewportSize.Height);
    }

    [Fact]
    public void Constructor_InitializesCameraAtOrigin()
    {
        // Arrange & Act
        var viewport = new Viewport(new Size(80, 24));

        // Assert
        Assert.Equal(Point.Empty, viewport.CameraPosition);
    }

    [Fact]
    public void WorldToScreen_WithCameraAtOrigin_ReturnsUnchanged()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        var worldPoint = new Point(10, 20);

        // Act
        var screenPoint = viewport.WorldToScreen(worldPoint);

        // Assert
        Assert.Equal(worldPoint, screenPoint);
    }

    [Fact]
    public void WorldToScreen_WithCameraOffset_AdjustsCorrectly()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        viewport.CameraPosition = new Point(5, 10);
        var worldPoint = new Point(10, 20);

        // Act
        var screenPoint = viewport.WorldToScreen(worldPoint);

        // Assert
        Assert.Equal(new Point(5, 10), screenPoint); // 10-5, 20-10
    }

    [Fact]
    public void ScreenToWorld_WithCameraAtOrigin_ReturnsUnchanged()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        var screenPoint = new Point(10, 20);

        // Act
        var worldPoint = viewport.ScreenToWorld(screenPoint);

        // Assert
        Assert.Equal(screenPoint, worldPoint);
    }

    [Fact]
    public void ScreenToWorld_WithCameraOffset_AdjustsCorrectly()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        viewport.CameraPosition = new Point(5, 10);
        var screenPoint = new Point(10, 20);

        // Act
        var worldPoint = viewport.ScreenToWorld(screenPoint);

        // Assert
        Assert.Equal(new Point(15, 30), worldPoint); // 10+5, 20+10
    }

    [Fact]
    public void IsVisible_NodeInViewport_ReturnsTrue()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        var position = new Point(10, 10);
        var size = new Size(15, 5);

        // Act
        var visible = viewport.IsVisible(position, size);

        // Assert
        Assert.True(visible);
    }

    [Fact]
    public void IsVisible_NodeCompletelyLeft_ReturnsFalse()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        viewport.CameraPosition = new Point(100, 0);
        var position = new Point(10, 10);
        var size = new Size(15, 5);

        // Act
        var visible = viewport.IsVisible(position, size);

        // Assert
        Assert.False(visible);
    }

    [Fact]
    public void IsVisible_NodeCompletelyRight_ReturnsFalse()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        var position = new Point(100, 10);
        var size = new Size(15, 5);

        // Act
        var visible = viewport.IsVisible(position, size);

        // Assert
        Assert.False(visible);
    }

    [Fact]
    public void IsVisible_NodeCompletelyAbove_ReturnsFalse()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        viewport.CameraPosition = new Point(0, 100);
        var position = new Point(10, 10);
        var size = new Size(15, 5);

        // Act
        var visible = viewport.IsVisible(position, size);

        // Assert
        Assert.False(visible);
    }

    [Fact]
    public void IsVisible_NodeCompletelyBelow_ReturnsFalse()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        var position = new Point(10, 100);
        var size = new Size(15, 5);

        // Act
        var visible = viewport.IsVisible(position, size);

        // Assert
        Assert.False(visible);
    }

    [Fact]
    public void IsVisible_NodePartiallyVisible_ReturnsTrue()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        var position = new Point(75, 10); // Partially off right edge
        var size = new Size(15, 5);

        // Act
        var visible = viewport.IsVisible(position, size);

        // Assert
        Assert.True(visible); // Should be visible even if partially clipped
    }

    [Fact]
    public void Pan_AdjustsCameraPosition()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        viewport.CameraPosition = new Point(10, 10);

        // Act
        viewport.Pan(5, -3);

        // Assert
        Assert.Equal(new Point(15, 7), viewport.CameraPosition);
    }

    [Fact]
    public void Pan_NegativeValues_WorksCorrectly()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        viewport.CameraPosition = new Point(10, 10);

        // Act
        viewport.Pan(-5, -10);

        // Assert
        Assert.Equal(new Point(5, 0), viewport.CameraPosition);
    }

    [Fact]
    public void CenterOn_PositionsCameraCorrectly()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        var worldPoint = new Point(100, 100);

        // Act
        viewport.CenterOn(worldPoint);

        // Assert
        // Camera should be offset so worldPoint is in center of viewport
        // X: 100 - 80/2 = 60
        // Y: 100 - 24/2 = 88
        Assert.Equal(new Point(60, 88), viewport.CameraPosition);
    }

    [Fact]
    public void CenterOn_WithOddViewportSize_RoundsDown()
    {
        // Arrange
        var viewport = new Viewport(new Size(81, 25)); // Odd dimensions
        var worldPoint = new Point(100, 100);

        // Act
        viewport.CenterOn(worldPoint);

        // Assert
        // X: 100 - 81/2 = 100 - 40 = 60 (integer division)
        // Y: 100 - 25/2 = 100 - 12 = 88
        Assert.Equal(new Point(60, 88), viewport.CameraPosition);
    }

    [Fact]
    public void WorldToScreen_RoundTrip_RestoresOriginal()
    {
        // Arrange
        var viewport = new Viewport(new Size(80, 24));
        viewport.CameraPosition = new Point(15, 25);
        var original = new Point(50, 60);

        // Act
        var screenPoint = viewport.WorldToScreen(original);
        var worldPoint = viewport.ScreenToWorld(screenPoint);

        // Assert
        Assert.Equal(original, worldPoint);
    }
}
