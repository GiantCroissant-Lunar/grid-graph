using Plate.ModernSatsuma;

namespace Plate.GridGraph.Core.Models;

/// <summary>
/// UI-specific metadata for a graph arc (connection).
/// Stores visual properties for rendering connections between nodes.
/// </summary>
public class ConnectionMetadata
{
    /// <summary>
    /// Reference to the underlying ModernSatsuma arc
    /// </summary>
    public Arc GraphArc { get; init; }

    /// <summary>
    /// Stable unique identifier for serialization
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Visual style for rendering
    /// </summary>
    public ConnectionStyle Style { get; set; }

    /// <summary>
    /// Color scheme for rendering
    /// </summary>
    public ConnectionColor Color { get; set; }

    /// <summary>
    /// Optional label displayed on the connection
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// Optional custom routing waypoints (for manual path adjustment)
    /// Future feature: allow users to manually route connections
    /// </summary>
    public List<Point>? Waypoints { get; set; }

    /// <summary>
    /// Whether this connection is currently highlighted
    /// </summary>
    public bool IsHighlighted { get; set; }

    public ConnectionMetadata(Arc graphArc)
    {
        GraphArc = graphArc;
        Id = Guid.NewGuid();
        Style = ConnectionStyle.Solid;
        Color = ConnectionColor.Default;
        IsHighlighted = false;
    }

    public override string ToString()
    {
        var labelPart = string.IsNullOrEmpty(Label) ? "" : $" '{Label}'";
        return $"Connection {GraphArc.Id}{labelPart}";
    }
}
