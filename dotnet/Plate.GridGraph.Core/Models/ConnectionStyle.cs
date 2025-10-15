namespace Plate.GridGraph.Core.Models;

/// <summary>
/// Visual style for rendering connections between nodes.
/// </summary>
public enum ConnectionStyle
{
    /// <summary>
    /// Solid line (────)
    /// </summary>
    Solid,

    /// <summary>
    /// Dashed line (┄┄┄┄)
    /// </summary>
    Dashed,

    /// <summary>
    /// Dotted line (····)
    /// </summary>
    Dotted,

    /// <summary>
    /// Bold/thick line (━━━━)
    /// </summary>
    Bold
}

/// <summary>
/// Color for rendering connections.
/// </summary>
public enum ConnectionColor
{
    /// <summary>
    /// Default terminal color
    /// </summary>
    Default,

    /// <summary>
    /// Highlighted (for selection or path visualization)
    /// </summary>
    Highlight,

    /// <summary>
    /// Muted/dimmed (for inactive connections)
    /// </summary>
    Muted,

    /// <summary>
    /// Success (for valid/successful paths)
    /// </summary>
    Success,

    /// <summary>
    /// Error (for invalid/problematic connections)
    /// </summary>
    Error
}
