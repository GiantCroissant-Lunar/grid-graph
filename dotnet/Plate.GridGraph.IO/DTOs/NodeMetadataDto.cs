using System.Text.Json;
using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.IO.DTOs;

/// <summary>
/// Data transfer object for NodeMetadata serialization.
/// Contains all serializable properties of a node.
/// </summary>
public class NodeMetadataDto
{
    /// <summary>
    /// Stable unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Position in character cell coordinates
    /// </summary>
    public PointDto Position { get; set; } = new();

    /// <summary>
    /// Size in character cells
    /// </summary>
    public SizeDto Size { get; set; } = new();

    /// <summary>
    /// User-visible display name
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Fully-qualified type name
    /// </summary>
    public string TypeName { get; set; } = string.Empty;

    /// <summary>
    /// Visual color scheme
    /// </summary>
    public string Color { get; set; } = nameof(NodeColor.Default);

    /// <summary>
    /// Custom properties (extensible data)
    /// Stored as JsonElement for flexible serialization
    /// </summary>
    public Dictionary<string, JsonElement>? Properties { get; set; }

    /// <summary>
    /// Whether this node is locked (prevents editing)
    /// </summary>
    public bool IsLocked { get; set; }

    /// <summary>
    /// Optional group identifier
    /// </summary>
    public string? Group { get; set; }

    /// <summary>
    /// Create DTO from NodeMetadata
    /// </summary>
    public static NodeMetadataDto FromMetadata(NodeMetadata metadata)
    {
        // Convert properties to JsonElement for serialization
        Dictionary<string, JsonElement>? props = null;
        if (metadata.Properties.Count > 0)
        {
            props = new Dictionary<string, JsonElement>();
            foreach (var (key, value) in metadata.Properties)
            {
                props[key] = JsonSerializer.SerializeToElement(value);
            }
        }

        return new NodeMetadataDto
        {
            Id = metadata.Id,
            Position = new PointDto { X = metadata.Position.X, Y = metadata.Position.Y },
            Size = new SizeDto { Width = metadata.Size.Width, Height = metadata.Size.Height },
            DisplayName = metadata.DisplayName,
            TypeName = metadata.TypeName,
            Color = metadata.Color.ToString(),
            Properties = props,
            IsLocked = metadata.IsLocked,
            Group = metadata.Group
        };
    }

    /// <summary>
    /// Convert DTO back to domain model properties
    /// (Note: GraphNode must be set separately during load)
    /// </summary>
    public void ApplyToMetadata(NodeMetadata metadata)
    {
        // Note: Id and GraphNode are immutable, set during construction
        metadata.Position = new Point(Position.X, Position.Y);
        metadata.Size = new Size(Size.Width, Size.Height);
        metadata.DisplayName = DisplayName;
        metadata.TypeName = TypeName;
        metadata.Color = Enum.TryParse<NodeColor>(Color, out var color) ? color : NodeColor.Default;

        // Convert JsonElement properties back to objects
        metadata.Properties.Clear();
        if (Properties != null)
        {
            foreach (var (key, jsonElement) in Properties)
            {
                // Try to deserialize back to appropriate type
                metadata.Properties[key] = DeserializeJsonElement(jsonElement);
            }
        }

        metadata.IsLocked = IsLocked;
        metadata.Group = Group;
    }

    private static object DeserializeJsonElement(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString() ?? "",
            JsonValueKind.Number => element.TryGetInt32(out var i) ? i :
                                   element.TryGetInt64(out var l) ? l :
                                   element.GetDouble(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null!,
            _ => element.GetRawText()
        };
    }
}

/// <summary>
/// DTO for Point serialization
/// </summary>
public class PointDto
{
    public int X { get; set; }
    public int Y { get; set; }
}

/// <summary>
/// DTO for Size serialization
/// </summary>
public class SizeDto
{
    public int Width { get; set; }
    public int Height { get; set; }
}
