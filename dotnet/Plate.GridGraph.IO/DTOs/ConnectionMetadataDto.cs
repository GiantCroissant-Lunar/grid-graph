using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.IO.DTOs;

/// <summary>
/// Data transfer object for ConnectionMetadata serialization.
/// Contains all serializable properties of a connection.
/// </summary>
public class ConnectionMetadataDto
{
    /// <summary>
    /// Stable unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// ID of the source node
    /// </summary>
    public Guid SourceNodeId { get; set; }

    /// <summary>
    /// ID of the target node
    /// </summary>
    public Guid TargetNodeId { get; set; }

    /// <summary>
    /// Whether this is a directed arc (true) or undirected edge (false)
    /// </summary>
    public bool IsDirected { get; set; }

    /// <summary>
    /// Visual style for rendering
    /// </summary>
    public string Style { get; set; } = nameof(ConnectionStyle.Solid);

    /// <summary>
    /// Color scheme for rendering
    /// </summary>
    public string Color { get; set; } = "Default";

    /// <summary>
    /// Optional label displayed on the connection
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// Optional custom routing waypoints
    /// </summary>
    public List<PointDto>? Waypoints { get; set; }

    /// <summary>
    /// Create DTO from ConnectionMetadata and node metadata
    /// </summary>
    public static ConnectionMetadataDto FromMetadata(
        ConnectionMetadata metadata,
        Guid sourceNodeId,
        Guid targetNodeId,
        bool isDirected)
    {
        return new ConnectionMetadataDto
        {
            Id = metadata.Id,
            SourceNodeId = sourceNodeId,
            TargetNodeId = targetNodeId,
            IsDirected = isDirected,
            Style = metadata.Style.ToString(),
            Color = metadata.Color.ToString(),
            Label = metadata.Label,
            Waypoints = metadata.Waypoints?.Select(p => new PointDto { X = p.X, Y = p.Y }).ToList()
        };
    }

    /// <summary>
    /// Convert DTO back to domain model properties
    /// (Note: GraphArc must be set separately during load)
    /// </summary>
    public void ApplyToMetadata(ConnectionMetadata metadata)
    {
        // Note: Id and GraphArc are immutable, set during construction
        metadata.Style = Enum.TryParse<ConnectionStyle>(Style, out var style) ? style : ConnectionStyle.Solid;
        metadata.Color = Enum.TryParse<ConnectionColor>(Color, out var color) ? color : ConnectionColor.Default;
        metadata.Label = Label;
        metadata.Waypoints = Waypoints?.Select(p => new Point(p.X, p.Y)).ToList();
    }
}
