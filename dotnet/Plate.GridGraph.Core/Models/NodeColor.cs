namespace Plate.GridGraph.Core.Models;

/// <summary>
/// Color schemes for nodes in the terminal UI.
/// </summary>
public enum NodeColor
{
    /// <summary>
    /// Default terminal colors
    /// </summary>
    Default,

    /// <summary>
    /// Primary color (typically blue)
    /// </summary>
    Primary,

    /// <summary>
    /// Success/positive color (typically green)
    /// </summary>
    Success,

    /// <summary>
    /// Warning color (typically yellow/orange)
    /// </summary>
    Warning,

    /// <summary>
    /// Danger/error color (typically red)
    /// </summary>
    Danger,

    /// <summary>
    /// Info color (typically cyan)
    /// </summary>
    Info,

    /// <summary>
    /// Muted/disabled color (typically gray)
    /// </summary>
    Muted
}
