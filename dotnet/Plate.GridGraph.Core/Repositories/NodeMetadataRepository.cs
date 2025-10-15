using Plate.ModernSatsuma;
using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.Core.Repositories;

/// <summary>
/// In-memory repository for node metadata.
/// Maintains 1:1 mapping between ModernSatsuma nodes and UI metadata.
/// </summary>
public class NodeMetadataRepository
{
    private readonly Dictionary<Node, NodeMetadata> _metadataByNode;
    private readonly Dictionary<Guid, NodeMetadata> _metadataById;

    public NodeMetadataRepository()
    {
        _metadataByNode = new Dictionary<Node, NodeMetadata>();
        _metadataById = new Dictionary<Guid, NodeMetadata>();
    }

    /// <summary>
    /// Add metadata for a node
    /// </summary>
    public void Add(NodeMetadata metadata)
    {
        if (metadata == null)
            throw new ArgumentNullException(nameof(metadata));

        if (_metadataByNode.ContainsKey(metadata.GraphNode))
            throw new InvalidOperationException($"Metadata for node {metadata.GraphNode.Id} already exists");

        _metadataByNode[metadata.GraphNode] = metadata;
        _metadataById[metadata.Id] = metadata;
    }

    /// <summary>
    /// Remove metadata for a node
    /// </summary>
    public bool Remove(Node node)
    {
        if (_metadataByNode.TryGetValue(node, out var metadata))
        {
            _metadataByNode.Remove(node);
            _metadataById.Remove(metadata.Id);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Get metadata for a node
    /// </summary>
    public NodeMetadata? Get(Node node)
    {
        _metadataByNode.TryGetValue(node, out var metadata);
        return metadata;
    }

    /// <summary>
    /// Get metadata by ID
    /// </summary>
    public NodeMetadata? GetById(Guid id)
    {
        _metadataById.TryGetValue(id, out var metadata);
        return metadata;
    }

    /// <summary>
    /// Get all metadata
    /// </summary>
    public IReadOnlyCollection<NodeMetadata> GetAll()
    {
        return _metadataByNode.Values.ToList().AsReadOnly();
    }

    /// <summary>
    /// Check if metadata exists for a node
    /// </summary>
    public bool Contains(Node node)
    {
        return _metadataByNode.ContainsKey(node);
    }

    /// <summary>
    /// Get count of metadata entries
    /// </summary>
    public int Count => _metadataByNode.Count;

    /// <summary>
    /// Clear all metadata
    /// </summary>
    public void Clear()
    {
        _metadataByNode.Clear();
        _metadataById.Clear();
    }

    /// <summary>
    /// Find nodes by predicate
    /// </summary>
    public IEnumerable<NodeMetadata> Find(Func<NodeMetadata, bool> predicate)
    {
        return _metadataByNode.Values.Where(predicate);
    }

    /// <summary>
    /// Find node at a specific position
    /// </summary>
    public NodeMetadata? FindAtPosition(Point position)
    {
        return _metadataByNode.Values
            .FirstOrDefault(m => m.ContainsPoint(position));
    }

    /// <summary>
    /// Find all nodes in a rectangular region
    /// </summary>
    public IEnumerable<NodeMetadata> FindInRegion(Point topLeft, Point bottomRight)
    {
        return _metadataByNode.Values.Where(m =>
            m.Position.X >= topLeft.X &&
            m.Position.Y >= topLeft.Y &&
            m.Position.X + m.Size.Width <= bottomRight.X &&
            m.Position.Y + m.Size.Height <= bottomRight.Y
        );
    }

    /// <summary>
    /// Get all selected nodes
    /// </summary>
    public IEnumerable<NodeMetadata> GetSelected()
    {
        return Find(m => m.IsSelected);
    }

    /// <summary>
    /// Clear all selections
    /// </summary>
    public void ClearSelections()
    {
        foreach (var metadata in _metadataByNode.Values)
        {
            metadata.IsSelected = false;
        }
    }
}
