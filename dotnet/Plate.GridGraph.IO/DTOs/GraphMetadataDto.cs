namespace Plate.GridGraph.IO.DTOs;

/// <summary>
/// Root DTO for graph metadata serialization.
/// Contains all nodes and connections metadata.
/// </summary>
public class GraphMetadataDto
{
    /// <summary>
    /// Version of the metadata format (for future compatibility)
    /// </summary>
    public string Version { get; set; } = "1.0";

    /// <summary>
    /// Timestamp when the graph was saved
    /// </summary>
    public DateTime SavedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// All node metadata
    /// </summary>
    public List<NodeMetadataDto> Nodes { get; set; } = new();

    /// <summary>
    /// All connection metadata
    /// </summary>
    public List<ConnectionMetadataDto> Connections { get; set; } = new();

    /// <summary>
    /// Optional custom graph-level properties
    /// </summary>
    public Dictionary<string, object>? GraphProperties { get; set; }
}
