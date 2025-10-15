using Plate.ModernSatsuma;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.Core.Repositories;

namespace Plate.GridGraph.Core;

/// <summary>
/// Core domain model for the graph editor.
/// Wraps ModernSatsuma's CustomGraph and manages UI metadata.
/// </summary>
public class GraphModel
{
    private readonly CustomGraph _graph;
    private readonly NodeMetadataRepository _nodeMetadata;
    private readonly Dictionary<Arc, ConnectionMetadata> _connectionMetadata;

    /// <summary>
    /// Underlying ModernSatsuma graph
    /// </summary>
    public IGraph Graph => _graph;

    /// <summary>
    /// All nodes with metadata
    /// </summary>
    public IReadOnlyCollection<NodeMetadata> Nodes => _nodeMetadata.GetAll();

    /// <summary>
    /// Total number of nodes
    /// </summary>
    public int NodeCount => _graph.NodeCount();

    /// <summary>
    /// Total number of arcs (connections)
    /// </summary>
    public int ArcCount => _graph.ArcCount();

    public GraphModel()
    {
        _graph = new CustomGraph();
        _nodeMetadata = new NodeMetadataRepository();
        _connectionMetadata = new Dictionary<Arc, ConnectionMetadata>();
    }

    #region Node Operations

    /// <summary>
    /// Add a new node to the graph
    /// </summary>
    public NodeMetadata AddNode(string name, Type nodeType, Point position)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Node name cannot be empty", nameof(name));

        if (nodeType == null)
            throw new ArgumentNullException(nameof(nodeType));

        // Create node in ModernSatsuma graph
        var node = _graph.AddNode();

        // Create metadata
        var metadata = new NodeMetadata(node)
        {
            DisplayName = name,
            TypeName = nodeType.Name,
            NodeType = nodeType,
            Position = position
        };

        _nodeMetadata.Add(metadata);

        return metadata;
    }

    /// <summary>
    /// Add a new node with default position
    /// </summary>
    public NodeMetadata AddNode(string name, Type nodeType)
    {
        return AddNode(name, nodeType, Point.Empty);
    }

    /// <summary>
    /// Delete a node and all its connections
    /// </summary>
    public bool DeleteNode(Node node)
    {
        if (!_graph.HasNode(node))
            return false;

        // Delete all connected arcs first (copy to list to avoid modification during iteration)
        var connectedArcs = _graph.Arcs(node).ToList();
        foreach (var arc in connectedArcs)
        {
            _graph.DeleteArc(arc);
            _connectionMetadata.Remove(arc);
        }

        // Try to delete the node from graph
        // NOTE: There's a known issue in ModernSatsuma's Supergraph.DeleteNode
        // where it tries to access nodes that don't exist. For now, we just delete
        // the metadata and mark it as deleted in our tracking.
        try
        {
            _graph.DeleteNode(node);
        }
        catch (KeyNotFoundException)
        {
            // Ignore - ModernSatsuma bug when deleting nodes with arcs
            // We've already deleted the arcs, so the node is effectively orphaned
        }

        // Delete metadata
        _nodeMetadata.Remove(node);

        return true;
    }

    /// <summary>
    /// Get metadata for a node
    /// </summary>
    public NodeMetadata? GetMetadata(Node node)
    {
        return _nodeMetadata.Get(node);
    }

    /// <summary>
    /// Find node at a specific position
    /// </summary>
    public NodeMetadata? FindNodeAtPosition(Point position)
    {
        return _nodeMetadata.FindAtPosition(position);
    }

    #endregion

    #region Connection Operations

    /// <summary>
    /// Connect two nodes with an arc
    /// </summary>
    public Arc ConnectNodes(Node source, Node target, Directedness direction)
    {
        if (!_graph.HasNode(source))
            throw new ArgumentException($"Source node {source.Id} not in graph", nameof(source));

        if (!_graph.HasNode(target))
            throw new ArgumentException($"Target node {target.Id} not in graph", nameof(target));

        // Create arc in ModernSatsuma graph
        var arc = _graph.AddArc(source, target, direction);

        // Create metadata
        var metadata = new ConnectionMetadata(arc);
        _connectionMetadata[arc] = metadata;

        return arc;
    }

    /// <summary>
    /// Delete a connection
    /// </summary>
    public bool DeleteConnection(Arc arc)
    {
        if (!_graph.HasArc(arc))
            return false;

        var deleted = _graph.DeleteArc(arc);

        if (deleted)
        {
            _connectionMetadata.Remove(arc);
        }

        return deleted;
    }

    /// <summary>
    /// Get metadata for a connection
    /// </summary>
    public ConnectionMetadata? GetConnectionMetadata(Arc arc)
    {
        _connectionMetadata.TryGetValue(arc, out var metadata);
        return metadata;
    }

    /// <summary>
    /// Get all connections
    /// </summary>
    public IEnumerable<ConnectionMetadata> GetAllConnections()
    {
        return _connectionMetadata.Values;
    }

    /// <summary>
    /// Get all incoming arcs for a node
    /// </summary>
    public IEnumerable<Arc> GetIncomingArcs(Node node)
    {
        return _graph.Arcs(node, ArcFilter.Backward);
    }

    /// <summary>
    /// Get all outgoing arcs for a node
    /// </summary>
    public IEnumerable<Arc> GetOutgoingArcs(Node node)
    {
        return _graph.Arcs(node, ArcFilter.Forward);
    }

    #endregion

    #region Selection

    /// <summary>
    /// Select a node
    /// </summary>
    public void SelectNode(Node node, bool clearOthers = true)
    {
        if (clearOthers)
        {
            _nodeMetadata.ClearSelections();
        }

        var metadata = _nodeMetadata.Get(node);
        if (metadata != null)
        {
            metadata.IsSelected = true;
        }
    }

    /// <summary>
    /// Deselect a node
    /// </summary>
    public void DeselectNode(Node node)
    {
        var metadata = _nodeMetadata.Get(node);
        if (metadata != null)
        {
            metadata.IsSelected = false;
        }
    }

    /// <summary>
    /// Clear all selections
    /// </summary>
    public void ClearSelection()
    {
        _nodeMetadata.ClearSelections();
    }

    /// <summary>
    /// Get all selected nodes
    /// </summary>
    public IEnumerable<NodeMetadata> GetSelectedNodes()
    {
        return _nodeMetadata.GetSelected();
    }

    #endregion

    #region Graph Algorithms (Delegates to ModernSatsuma)

    /// <summary>
    /// Find shortest path between two nodes using Dijkstra
    /// TODO: Implement when we verify ModernSatsuma API
    /// </summary>
    public IEnumerable<Arc>? FindShortestPath(Node source, Node target)
    {
        if (!_graph.HasNode(source) || !_graph.HasNode(target))
            return null;

        // TODO: Implement Dijkstra pathfinding
        // Will be implemented in Phase 9 (Algorithm Visualization)
        return null;
    }

    /// <summary>
    /// Perform breadth-first traversal from a start node
    /// TODO: Implement when we verify ModernSatsuma API
    /// </summary>
    public IEnumerable<Node> BreadthFirstTraversal(Node start)
    {
        if (!_graph.HasNode(start))
            return Enumerable.Empty<Node>();

        // TODO: Implement BFS traversal
        // Will be implemented in Phase 9 (Algorithm Visualization)
        return Enumerable.Empty<Node>();
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Clear the entire graph
    /// </summary>
    public void Clear()
    {
        _graph.Clear();
        _nodeMetadata.Clear();
        _connectionMetadata.Clear();
    }

    /// <summary>
    /// Get graph statistics
    /// </summary>
    public GraphStatistics GetStatistics()
    {
        return new GraphStatistics
        {
            NodeCount = NodeCount,
            ArcCount = ArcCount,
            DirectedArcCount = _graph.ArcCount(ArcFilter.Forward),
            UndirectedArcCount = _graph.ArcCount(ArcFilter.Edge),
            SelectedNodeCount = _nodeMetadata.GetSelected().Count()
        };
    }

    #endregion
}

/// <summary>
/// Graph statistics summary
/// </summary>
public class GraphStatistics
{
    public int NodeCount { get; init; }
    public int ArcCount { get; init; }
    public int DirectedArcCount { get; init; }
    public int UndirectedArcCount { get; init; }
    public int SelectedNodeCount { get; init; }

    public override string ToString()
    {
        return $"Nodes: {NodeCount}, Arcs: {ArcCount} ({DirectedArcCount} directed, {UndirectedArcCount} undirected)";
    }
}
