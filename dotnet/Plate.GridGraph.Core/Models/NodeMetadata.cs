using Plate.ModernSatsuma;

namespace Plate.GridGraph.Core.Models;

/// <summary>
/// UI-specific metadata for a graph node.
/// Stores visual properties not contained in ModernSatsuma's graph structure.
/// </summary>
public class NodeMetadata
{
    /// <summary>
    /// Reference to the underlying ModernSatsuma node
    /// </summary>
    public Node GraphNode { get; init; }

    /// <summary>
    /// Stable unique identifier for serialization
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Position in character cell coordinates
    /// </summary>
    public Point Position { get; set; }

    /// <summary>
    /// Size in character cells
    /// </summary>
    public Size Size { get; set; }

    /// <summary>
    /// User-visible display name
    /// </summary>
    public string DisplayName { get; set; }

    /// <summary>
    /// Fully-qualified type name (for serialization)
    /// </summary>
    public string TypeName { get; set; }

    /// <summary>
    /// Runtime type (not serialized)
    /// </summary>
    public Type? NodeType { get; set; }

    /// <summary>
    /// Visual color scheme
    /// </summary>
    public NodeColor Color { get; set; }

    /// <summary>
    /// Custom properties (extensible data)
    /// </summary>
    public Dictionary<string, object> Properties { get; set; }

    /// <summary>
    /// Whether this node is currently selected
    /// </summary>
    public bool IsSelected { get; set; }

    /// <summary>
    /// Whether this node is highlighted (for algorithm visualization)
    /// </summary>
    public bool IsHighlighted { get; set; }

    /// <summary>
    /// Whether this node is locked (prevents editing)
    /// </summary>
    public bool IsLocked { get; set; }

    /// <summary>
    /// Optional group identifier for visual organization
    /// </summary>
    public string? Group { get; set; }

    public NodeMetadata(Node graphNode)
    {
        GraphNode = graphNode;
        Id = Guid.NewGuid();
        Position = Point.Empty;
        Size = Size.DefaultNode;
        DisplayName = $"Node {graphNode.Id}";
        TypeName = "Default";
        Color = NodeColor.Default;
        Properties = new Dictionary<string, object>();
        IsSelected = false;
        IsHighlighted = false;
        IsLocked = false;
    }

    /// <summary>
    /// Calculate the center point of the node
    /// </summary>
    public Point Center => new(
        Position.X + Size.Width / 2,
        Position.Y + Size.Height / 2
    );

    /// <summary>
    /// Check if a point is within the node's bounds
    /// </summary>
    public bool ContainsPoint(Point point)
    {
        return point.X >= Position.X &&
               point.X < Position.X + Size.Width &&
               point.Y >= Position.Y &&
               point.Y < Position.Y + Size.Height;
    }

    /// <summary>
    /// Get a property value by key, or default if not found
    /// </summary>
    public T? GetProperty<T>(string key, T? defaultValue = default)
    {
        if (Properties.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }
        return defaultValue;
    }

    /// <summary>
    /// Set a property value
    /// </summary>
    public void SetProperty<T>(string key, T value)
    {
        if (value != null)
        {
            Properties[key] = value;
        }
        else
        {
            Properties.Remove(key);
        }
    }

    public override string ToString() => $"{DisplayName} @ {Position}";
}
