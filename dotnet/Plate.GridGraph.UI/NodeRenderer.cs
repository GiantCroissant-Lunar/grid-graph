using Plate.GridGraph.Core.Models;
using System.Text;

namespace Plate.GridGraph.UI;

/// <summary>
/// Renders nodes using Unicode box-drawing characters.
/// Creates a visual representation suitable for terminal display.
/// </summary>
public static class NodeRenderer
{
    // Unicode box-drawing characters
    private const char TopLeft = '┌';
    private const char TopRight = '┐';
    private const char BottomLeft = '└';
    private const char BottomRight = '┘';
    private const char Horizontal = '─';
    private const char Vertical = '│';

    /// <summary>
    /// Renders a node to a 2D character buffer.
    /// Returns array of strings, one per line.
    /// </summary>
    public static string[] Render(NodeMetadata node)
    {
        var lines = new string[node.Size.Height];
        var width = node.Size.Width;

        for (int row = 0; row < node.Size.Height; row++)
        {
            var line = new StringBuilder(width);

            if (row == 0)
            {
                // Top border
                line.Append(TopLeft);
                line.Append(Horizontal, width - 2);
                line.Append(TopRight);
            }
            else if (row == node.Size.Height - 1)
            {
                // Bottom border
                line.Append(BottomLeft);
                line.Append(Horizontal, width - 2);
                line.Append(BottomRight);
            }
            else if (row == 1 && node.Size.Height >= 3)
            {
                // Title row (second row if height >= 3)
                line.Append(Vertical);
                var title = TruncateOrPad(node.DisplayName, width - 2);
                line.Append(title);
                line.Append(Vertical);
            }
            else
            {
                // Empty middle rows
                line.Append(Vertical);
                line.Append(' ', width - 2);
                line.Append(Vertical);
            }

            lines[row] = line.ToString();
        }

        return lines;
    }

    /// <summary>
    /// Renders a node with highlight (for algorithm visualization)
    /// Uses rounded corners to distinguish from selection
    /// </summary>
    public static string[] RenderHighlighted(NodeMetadata node)
    {
        var lines = new string[node.Size.Height];
        var width = node.Size.Width;

        // Rounded box drawing characters for highlighting
        const char rTopLeft = '╭';
        const char rTopRight = '╮';
        const char rBottomLeft = '╰';
        const char rBottomRight = '╯';
        const char rHorizontal = '─';
        const char rVertical = '│';

        for (int row = 0; row < node.Size.Height; row++)
        {
            var line = new StringBuilder(width);

            if (row == 0)
            {
                line.Append(rTopLeft);
                line.Append(rHorizontal, width - 2);
                line.Append(rTopRight);
            }
            else if (row == node.Size.Height - 1)
            {
                line.Append(rBottomLeft);
                line.Append(rHorizontal, width - 2);
                line.Append(rBottomRight);
            }
            else if (row == 1 && node.Size.Height >= 3)
            {
                line.Append(rVertical);
                var title = TruncateOrPad(node.DisplayName, width - 2);
                line.Append(title);
                line.Append(rVertical);
            }
            else
            {
                line.Append(rVertical);
                line.Append(' ', width - 2);
                line.Append(rVertical);
            }

            lines[row] = line.ToString();
        }

        return lines;
    }

    /// <summary>
    /// Renders a node with selection highlight (double borders)
    /// </summary>
    public static string[] RenderSelected(NodeMetadata node)
    {
        var lines = new string[node.Size.Height];
        var width = node.Size.Width;

        // Double-line box drawing characters for selection
        const char dTopLeft = '╔';
        const char dTopRight = '╗';
        const char dBottomLeft = '╚';
        const char dBottomRight = '╝';
        const char dHorizontal = '═';
        const char dVertical = '║';

        for (int row = 0; row < node.Size.Height; row++)
        {
            var line = new StringBuilder(width);

            if (row == 0)
            {
                line.Append(dTopLeft);
                line.Append(dHorizontal, width - 2);
                line.Append(dTopRight);
            }
            else if (row == node.Size.Height - 1)
            {
                line.Append(dBottomLeft);
                line.Append(dHorizontal, width - 2);
                line.Append(dBottomRight);
            }
            else if (row == 1 && node.Size.Height >= 3)
            {
                line.Append(dVertical);
                var title = TruncateOrPad(node.DisplayName, width - 2);
                line.Append(title);
                line.Append(dVertical);
            }
            else
            {
                line.Append(dVertical);
                line.Append(' ', width - 2);
                line.Append(dVertical);
            }

            lines[row] = line.ToString();
        }

        return lines;
    }

    /// <summary>
    /// Creates a simple compact representation for small nodes
    /// </summary>
    public static string[] RenderCompact(NodeMetadata node)
    {
        if (node.Size.Height < 3 || node.Size.Width < 10)
        {
            // For very small nodes, just show a filled box
            var lines = new string[node.Size.Height];
            for (int row = 0; row < node.Size.Height; row++)
            {
                lines[row] = new string('█', node.Size.Width);
            }
            return lines;
        }

        return Render(node);
    }

    /// <summary>
    /// Truncates text to fit width, or pads with spaces if shorter
    /// </summary>
    private static string TruncateOrPad(string text, int width)
    {
        if (text.Length > width)
        {
            // Truncate and add ellipsis if room
            if (width >= 3)
            {
                return text.Substring(0, width - 1) + "…";
            }
            return text.Substring(0, width);
        }

        // Center the text
        var padding = width - text.Length;
        var leftPad = padding / 2;
        var rightPad = padding - leftPad;

        return new string(' ', leftPad) + text + new string(' ', rightPad);
    }
}
