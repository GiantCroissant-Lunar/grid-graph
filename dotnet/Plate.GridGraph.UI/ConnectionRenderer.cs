using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.UI;

/// <summary>
/// Renders connections (arcs) between nodes using Unicode line-drawing characters.
/// Supports directed (with arrows) and undirected connections.
/// </summary>
public static class ConnectionRenderer
{
    // Unicode line-drawing characters
    private const char Horizontal = '─';
    private const char Vertical = '│';
    private const char CornerTopLeft = '┌';
    private const char CornerTopRight = '┐';
    private const char CornerBottomLeft = '└';
    private const char CornerBottomRight = '┘';
    private const char TeeUp = '┴';
    private const char TeeDown = '┬';
    private const char TeeLeft = '┤';
    private const char TeeRight = '├';
    private const char Cross = '┼';

    // Arrow characters for directed connections
    private const char ArrowRight = '►';
    private const char ArrowLeft = '◄';
    private const char ArrowUp = '▲';
    private const char ArrowDown = '▼';

    /// <summary>
    /// Renders a connection path to a 2D character buffer.
    /// </summary>
    public static void RenderToBuffer(List<Point> path, char[,] buffer, bool directed = true)
    {
        if (path.Count < 2) return;

        for (int i = 0; i < path.Count - 1; i++)
        {
            var start = path[i];
            var end = path[i + 1];
            var isLastSegment = (i == path.Count - 2);

            RenderSegment(start, end, buffer, directed && isLastSegment);
        }
    }

    /// <summary>
    /// Renders a single line segment between two points.
    /// </summary>
    private static void RenderSegment(Point start, Point end, char[,] buffer, bool addArrow)
    {
        if (start.X == end.X)
        {
            // Vertical line
            RenderVerticalLine(start.X, Math.Min(start.Y, end.Y), Math.Max(start.Y, end.Y), buffer, addArrow, start.Y > end.Y);
        }
        else if (start.Y == end.Y)
        {
            // Horizontal line
            RenderHorizontalLine(start.Y, Math.Min(start.X, end.X), Math.Max(start.X, end.X), buffer, addArrow, start.X > end.X);
        }
    }

    private static void RenderHorizontalLine(int y, int x1, int x2, char[,] buffer, bool addArrow, bool leftward)
    {
        if (y < 0 || y >= buffer.GetLength(0)) return;

        for (int x = x1; x <= x2; x++)
        {
            if (x < 0 || x >= buffer.GetLength(1)) continue;

            // Add arrow at the end if directed
            if (addArrow && x == x2)
            {
                SetChar(buffer, x, y, leftward ? ArrowLeft : ArrowRight);
            }
            else
            {
                // Merge with existing character
                var existing = buffer[y, x];
                buffer[y, x] = MergeLineCharacters(existing, Horizontal, false);
            }
        }
    }

    private static void RenderVerticalLine(int x, int y1, int y2, char[,] buffer, bool addArrow, bool upward)
    {
        if (x < 0 || x >= buffer.GetLength(1)) return;

        for (int y = y1; y <= y2; y++)
        {
            if (y < 0 || y >= buffer.GetLength(0)) continue;

            // Add arrow at the end if directed
            if (addArrow && y == y2)
            {
                SetChar(buffer, x, y, upward ? ArrowUp : ArrowDown);
            }
            else
            {
                // Merge with existing character
                var existing = buffer[y, x];
                buffer[y, x] = MergeLineCharacters(existing, Vertical, true);
            }
        }
    }

    /// <summary>
    /// Merges line characters when connections overlap.
    /// Creates corners and junctions automatically.
    /// </summary>
    private static char MergeLineCharacters(char existing, char newChar, bool isVertical)
    {
        // If space, just use new character
        if (existing == ' ') return newChar;

        // If same character, keep it
        if (existing == newChar) return existing;

        // Handle intersections
        if (existing == Horizontal && newChar == Vertical)
            return Cross;
        if (existing == Vertical && newChar == Horizontal)
            return Cross;

        // Handle corners based on context
        // For now, use cross for any intersection
        if ((existing == Horizontal || existing == Vertical) &&
            (newChar == Horizontal || newChar == Vertical))
        {
            return Cross;
        }

        // Keep existing if it's already a junction
        if (existing == Cross || existing == TeeUp || existing == TeeDown ||
            existing == TeeLeft || existing == TeeRight)
        {
            return existing;
        }

        // Default: keep new character
        return newChar;
    }

    /// <summary>
    /// Sets a character in the buffer with bounds checking.
    /// </summary>
    private static void SetChar(char[,] buffer, int x, int y, char c)
    {
        if (y >= 0 && y < buffer.GetLength(0) &&
            x >= 0 && x < buffer.GetLength(1))
        {
            buffer[y, x] = c;
        }
    }

    /// <summary>
    /// Renders a simple straight connection (for testing/debugging).
    /// </summary>
    public static void RenderStraight(Point start, Point end, char[,] buffer)
    {
        var path = new List<Point> { start, end };
        RenderToBuffer(path, buffer, directed: false);
    }

    /// <summary>
    /// Gets the line character to use based on direction.
    /// </summary>
    public static char GetLineChar(Point from, Point to)
    {
        if (from.X == to.X)
            return Vertical;
        if (from.Y == to.Y)
            return Horizontal;

        // Diagonal - use space for now (not supported in basic rendering)
        return ' ';
    }

    /// <summary>
    /// Creates a simple label for a connection (for debugging).
    /// </summary>
    public static string CreateLabel(int connectionIndex)
    {
        return $"[{connectionIndex}]";
    }
}
