namespace Plate.GridGraph.Core.Models;

/// <summary>
/// Represents a position in 2D space using character cell coordinates.
/// </summary>
public readonly struct Point : IEquatable<Point>
{
    /// <summary>
    /// X coordinate (column in character cells)
    /// </summary>
    public int X { get; init; }

    /// <summary>
    /// Y coordinate (row in character cells)
    /// </summary>
    public int Y { get; init; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Point at origin (0, 0)
    /// </summary>
    public static Point Empty => new(0, 0);

    public bool Equals(Point other) => X == other.X && Y == other.Y;

    public override bool Equals(object? obj) => obj is Point point && Equals(point);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    public override string ToString() => $"({X}, {Y})";

    public static bool operator ==(Point left, Point right) => left.Equals(right);

    public static bool operator !=(Point left, Point right) => !left.Equals(right);

    /// <summary>
    /// Add two points (vector addition)
    /// </summary>
    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);

    /// <summary>
    /// Subtract two points (vector subtraction)
    /// </summary>
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);

    /// <summary>
    /// Calculate Euclidean distance to another point
    /// </summary>
    public double DistanceTo(Point other)
    {
        var dx = X - other.X;
        var dy = Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>
    /// Calculate Manhattan distance to another point
    /// </summary>
    public int ManhattanDistanceTo(Point other)
    {
        return Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
    }
}
