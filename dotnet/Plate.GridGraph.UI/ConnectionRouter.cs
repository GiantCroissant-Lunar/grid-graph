using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.UI;

/// <summary>
/// Routes connections between nodes using Manhattan (orthogonal) paths.
/// Creates paths that use only horizontal and vertical segments.
/// </summary>
public static class ConnectionRouter
{
    /// <summary>
    /// Computes a Manhattan route between two nodes.
    /// Returns a list of points forming the path.
    /// </summary>
    public static List<Point> RouteManhattan(NodeMetadata source, NodeMetadata target)
    {
        var path = new List<Point>();

        // Calculate connection points (center-right of source, center-left of target)
        var sourcePoint = GetConnectionPoint(source, ConnectionSide.Right);
        var targetPoint = GetConnectionPoint(target, ConnectionSide.Left);

        path.Add(sourcePoint);

        // Simple 3-segment Manhattan routing
        // 1. Exit horizontally from source
        // 2. Turn vertically to target's Y level
        // 3. Enter horizontally to target

        var midX = (sourcePoint.X + targetPoint.X) / 2;

        // Add horizontal segment from source
        path.Add(new Point(midX, sourcePoint.Y));

        // Add vertical segment
        path.Add(new Point(midX, targetPoint.Y));

        // Add horizontal segment to target
        path.Add(targetPoint);

        return path;
    }

    /// <summary>
    /// Gets the connection point on a specific side of a node.
    /// </summary>
    public static Point GetConnectionPoint(NodeMetadata node, ConnectionSide side)
    {
        var centerY = node.Position.Y + node.Size.Height / 2;
        var centerX = node.Position.X + node.Size.Width / 2;

        return side switch
        {
            ConnectionSide.Left => new Point(node.Position.X, centerY),
            ConnectionSide.Right => new Point(node.Position.X + node.Size.Width - 1, centerY),
            ConnectionSide.Top => new Point(centerX, node.Position.Y),
            ConnectionSide.Bottom => new Point(centerX, node.Position.Y + node.Size.Height - 1),
            _ => new Point(centerX, centerY)
        };
    }

    /// <summary>
    /// Routes a connection with automatic side selection based on relative positions.
    /// </summary>
    public static List<Point> RouteAutomatic(NodeMetadata source, NodeMetadata target)
    {
        // Determine which sides to connect based on relative positions
        var sourceSide = DetermineSourceSide(source, target);
        var targetSide = DetermineTargetSide(source, target);

        var sourcePoint = GetConnectionPoint(source, sourceSide);
        var targetPoint = GetConnectionPoint(target, targetSide);

        return RouteBetweenPoints(sourcePoint, targetPoint, sourceSide, targetSide);
    }

    private static ConnectionSide DetermineSourceSide(NodeMetadata source, NodeMetadata target)
    {
        var sourceCenterX = source.Position.X + source.Size.Width / 2;
        var targetCenterX = target.Position.X + target.Size.Width / 2;

        // If target is significantly to the right, exit from right
        if (targetCenterX > sourceCenterX + 5)
            return ConnectionSide.Right;

        // If target is significantly to the left, exit from left
        if (targetCenterX < sourceCenterX - 5)
            return ConnectionSide.Left;

        // If target is above, exit from top
        if (target.Position.Y < source.Position.Y)
            return ConnectionSide.Top;

        // Otherwise exit from bottom
        return ConnectionSide.Bottom;
    }

    private static ConnectionSide DetermineTargetSide(NodeMetadata source, NodeMetadata target)
    {
        var sourceCenterX = source.Position.X + source.Size.Width / 2;
        var targetCenterX = target.Position.X + target.Size.Width / 2;

        // If source is significantly to the left, enter from left
        if (sourceCenterX < targetCenterX - 5)
            return ConnectionSide.Left;

        // If source is significantly to the right, enter from right
        if (sourceCenterX > targetCenterX + 5)
            return ConnectionSide.Right;

        // If source is below, enter from bottom
        if (source.Position.Y > target.Position.Y)
            return ConnectionSide.Bottom;

        // Otherwise enter from top
        return ConnectionSide.Top;
    }

    private static List<Point> RouteBetweenPoints(Point start, Point end, ConnectionSide startSide, ConnectionSide endSide)
    {
        var path = new List<Point> { start };

        // Determine routing based on sides
        if ((startSide == ConnectionSide.Right && endSide == ConnectionSide.Left) ||
            (startSide == ConnectionSide.Left && endSide == ConnectionSide.Right))
        {
            // Horizontal connection with optional vertical adjustment
            var midX = (start.X + end.X) / 2;
            path.Add(new Point(midX, start.Y));
            path.Add(new Point(midX, end.Y));
            path.Add(end);
        }
        else if ((startSide == ConnectionSide.Top && endSide == ConnectionSide.Bottom) ||
                 (startSide == ConnectionSide.Bottom && endSide == ConnectionSide.Top))
        {
            // Vertical connection with optional horizontal adjustment
            var midY = (start.Y + end.Y) / 2;
            path.Add(new Point(start.X, midY));
            path.Add(new Point(end.X, midY));
            path.Add(end);
        }
        else
        {
            // Mixed direction - use 2-segment path
            if (startSide == ConnectionSide.Right || startSide == ConnectionSide.Left)
            {
                // Exit horizontally first
                path.Add(new Point(end.X, start.Y));
                path.Add(end);
            }
            else
            {
                // Exit vertically first
                path.Add(new Point(start.X, end.Y));
                path.Add(end);
            }
        }

        return path;
    }
}

/// <summary>
/// Sides of a node where connections can attach.
/// </summary>
public enum ConnectionSide
{
    Left,
    Right,
    Top,
    Bottom
}
