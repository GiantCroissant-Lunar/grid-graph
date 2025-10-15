using Plate.ModernSatsuma;
using Plate.ModernSatsuma.IO;
using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.IO.Repositories;

/// <summary>
/// Repository for saving and loading graph structure to/from GraphML format.
/// Handles the ModernSatsuma graph topology only (not UI metadata).
/// </summary>
public class GraphMLRepository
{
    /// <summary>
    /// Save graph structure to GraphML file
    /// </summary>
    /// <param name="graph">The ModernSatsuma graph to save</param>
    /// <param name="nodeMetadata">Node metadata for assigning IDs and positions</param>
    /// <param name="filePath">Output GraphML file path</param>
    public void Save(IGraph graph, IEnumerable<NodeMetadata> nodeMetadata, string filePath)
    {
        var format = new GraphMLFormat
        {
            Graph = graph
        };

        // Create node ID mapping using stable GUIDs from metadata
        var metadataLookup = nodeMetadata.ToDictionary(m => m.GraphNode, m => m);
        format.NodeId = new Dictionary<Node, string>();

        foreach (var node in graph.Nodes())
        {
            if (metadataLookup.TryGetValue(node, out var metadata))
            {
                // Use stable GUID as GraphML node ID
                format.NodeId[node] = metadata.Id.ToString();
            }
        }

        // Add node positions as GraphML properties (yEd-compatible)
        var nodeGraphics = new NodeGraphicsProperty();
        foreach (var node in graph.Nodes())
        {
            if (metadataLookup.TryGetValue(node, out var metadata))
            {
                nodeGraphics.Values[node] = new NodeGraphics
                {
                    X = metadata.Position.X,
                    Y = metadata.Position.Y,
                    Width = metadata.Size.Width,
                    Height = metadata.Size.Height,
                    Shape = NodeShape.Rectangle
                };
            }
        }
        format.Properties.Add(nodeGraphics);

        // Add node display names as GraphML properties
        format.AddStandardNodeProperty("displayName", node =>
        {
            if (metadataLookup.TryGetValue(node, out var metadata))
                return metadata.DisplayName;
            return $"Node {node.Id}";
        });

        // Save to file
        format.Save(filePath);
    }

    /// <summary>
    /// Load graph structure from GraphML file
    /// </summary>
    /// <returns>
    /// Tuple containing:
    /// - The loaded graph
    /// - Dictionary mapping node GUIDs to their ModernSatsuma nodes
    /// - Dictionary mapping arc IDs to their ModernSatsuma arcs
    /// </returns>
    public LoadedGraphData Load(string filePath)
    {
        var format = new GraphMLFormat();
        format.Load(filePath);

        // Build reverse lookup: GraphML ID → Node
        var nodeIdLookup = new Dictionary<Guid, Node>();
        if (format.NodeId != null)
        {
            foreach (var kvp in format.NodeId)
            {
                if (Guid.TryParse(kvp.Value, out var guid))
                {
                    nodeIdLookup[guid] = kvp.Key;
                }
            }
        }

        // Extract node positions from GraphML properties
        var nodePositions = new Dictionary<Node, (Point Position, Size Size)>();
        var nodeGraphicsProp = format.Properties
            .OfType<NodeGraphicsProperty>()
            .FirstOrDefault();

        if (nodeGraphicsProp != null)
        {
            foreach (var node in format.Graph.Nodes())
            {
                if (nodeGraphicsProp.TryGetValue(node, out var graphics))
                {
                    nodePositions[node] = (
                        new Point((int)graphics.X, (int)graphics.Y),
                        new Size((int)graphics.Width, (int)graphics.Height)
                    );
                }
            }
        }

        // Extract node display names
        var nodeNames = new Dictionary<Node, string>();
        var displayNameProp = format.Properties
            .OfType<StandardProperty<string>>()
            .FirstOrDefault(p => p.Name == "displayName");

        if (displayNameProp != null)
        {
            foreach (var node in format.Graph.Nodes())
            {
                if (displayNameProp.TryGetValue(node, out var name))
                {
                    nodeNames[node] = name;
                }
            }
        }

        return new LoadedGraphData
        {
            Graph = format.Graph,
            NodeIdLookup = nodeIdLookup,
            NodePositions = nodePositions,
            NodeDisplayNames = nodeNames
        };
    }
}

/// <summary>
/// Data returned from loading a GraphML file
/// </summary>
public class LoadedGraphData
{
    /// <summary>
    /// The loaded ModernSatsuma graph
    /// </summary>
    public required IGraph Graph { get; init; }

    /// <summary>
    /// Mapping from stable node GUIDs to ModernSatsuma nodes
    /// </summary>
    public required Dictionary<Guid, Node> NodeIdLookup { get; init; }

    /// <summary>
    /// Node positions and sizes extracted from GraphML
    /// </summary>
    public required Dictionary<Node, (Point Position, Size Size)> NodePositions { get; init; }

    /// <summary>
    /// Node display names extracted from GraphML
    /// </summary>
    public required Dictionary<Node, string> NodeDisplayNames { get; init; }
}
