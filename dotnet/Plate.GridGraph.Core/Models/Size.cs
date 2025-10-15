namespace Plate.GridGraph.Core.Models;

/// <summary>
/// Represents dimensions in character cells.
/// </summary>
public readonly struct Size : IEquatable<Size>
{
    /// <summary>
    /// Width in character cells
    /// </summary>
    public int Width { get; init; }

    /// <summary>
    /// Height in character cells
    /// </summary>
    public int Height { get; init; }

    public Size(int width, int height)
    {
        if (width < 0) throw new ArgumentException("Width cannot be negative", nameof(width));
        if (height < 0) throw new ArgumentException("Height cannot be negative", nameof(height));

        Width = width;
        Height = height;
    }

    /// <summary>
    /// Empty size (0, 0)
    /// </summary>
    public static Size Empty => new(0, 0);

    /// <summary>
    /// Default node size (15 wide, 5 tall)
    /// </summary>
    public static Size DefaultNode => new(15, 5);

    /// <summary>
    /// Minimum node size (10 wide, 3 tall)
    /// </summary>
    public static Size MinimumNode => new(10, 3);

    /// <summary>
    /// Total area (width * height)
    /// </summary>
    public int Area => Width * Height;

    public bool Equals(Size other) => Width == other.Width && Height == other.Height;

    public override bool Equals(object? obj) => obj is Size size && Equals(size);

    public override int GetHashCode() => HashCode.Combine(Width, Height);

    public override string ToString() => $"{Width}x{Height}";

    public static bool operator ==(Size left, Size right) => left.Equals(right);

    public static bool operator !=(Size left, Size right) => !left.Equals(right);
}
