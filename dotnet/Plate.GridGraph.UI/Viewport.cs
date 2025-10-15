using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.UI;

/// <summary>
/// Manages the viewport and camera for the graph view.
/// Handles coordinate transformation between world space (graph coordinates)
/// and screen space (terminal character cells).
/// </summary>
public class Viewport
{
    /// <summary>
    /// Camera position in world coordinates (top-left of viewport)
    /// </summary>
    public Point CameraPosition { get; set; }

    /// <summary>
    /// Size of the viewport in screen coordinates (character cells)
    /// </summary>
    public Size ViewportSize { get; set; }

    public Viewport(Size viewportSize)
    {
        ViewportSize = viewportSize;
        CameraPosition = Point.Empty;
    }

    /// <summary>
    /// Converts world coordinates to screen coordinates
    /// </summary>
    public Point WorldToScreen(Point worldPoint)
    {
        return new Point(
            worldPoint.X - CameraPosition.X,
            worldPoint.Y - CameraPosition.Y
        );
    }

    /// <summary>
    /// Converts screen coordinates to world coordinates
    /// </summary>
    public Point ScreenToWorld(Point screenPoint)
    {
        return new Point(
            screenPoint.X + CameraPosition.X,
            screenPoint.Y + CameraPosition.Y
        );
    }

    /// <summary>
    /// Checks if a world-space rectangle is visible in the viewport
    /// </summary>
    public bool IsVisible(Point position, Size size)
    {
        var screenPos = WorldToScreen(position);

        // Check if any part of the rectangle overlaps with the viewport
        if (screenPos.X + size.Width < 0) return false;
        if (screenPos.Y + size.Height < 0) return false;
        if (screenPos.X >= ViewportSize.Width) return false;
        if (screenPos.Y >= ViewportSize.Height) return false;

        return true;
    }

    /// <summary>
    /// Pans the camera by a delta
    /// </summary>
    public void Pan(int deltaX, int deltaY)
    {
        CameraPosition = new Point(
            CameraPosition.X + deltaX,
            CameraPosition.Y + deltaY
        );
    }

    /// <summary>
    /// Centers the camera on a specific world position
    /// </summary>
    public void CenterOn(Point worldPoint)
    {
        CameraPosition = new Point(
            worldPoint.X - ViewportSize.Width / 2,
            worldPoint.Y - ViewportSize.Height / 2
        );
    }
}
