using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.IO.DTOs;
using Plate.GridGraph.IO.Repositories;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.IO;

/// <summary>
/// Coordinates loading a GraphModel from disk using dual-file format:
/// - .graphml file for graph structure (ModernSatsuma topology)
/// - .meta.json file for UI metadata (positions, colors, properties)
/// </summary>
public class GraphLoader
{
    private readonly GraphMLRepository _graphMLRepository;
    private readonly MetadataRepository _metadataRepository;

    public GraphLoader()
    {
        _graphMLRepository = new GraphMLRepository();
        _metadataRepository = new MetadataRepository();
    }

    /// <summary>
    /// Load graph from dual-file format
    /// </summary>
    /// <param name="basePath">
    /// Base file path (extension will be replaced).
    /// Example: "/path/to/mygraph.gg" will load from:
    /// - /path/to/mygraph.graphml
    /// - /path/to/mygraph.meta.json
    /// </param>
    /// <returns>Fully reconstructed GraphModel</returns>
    public GraphModel Load(string basePath)
    {
        if (string.IsNullOrWhiteSpace(basePath))
            throw new ArgumentException("Base path cannot be empty", nameof(basePath));

        // Generate file paths
        var graphMLPath = System.IO.Path.ChangeExtension(basePath, ".graphml");
        var metadataPath = GetMetadataPath(basePath);

        // Validate files exist
        if (!File.Exists(graphMLPath))
            throw new FileNotFoundException($"GraphML file not found: {graphMLPath}");

        if (!File.Exists(metadataPath))
            throw new FileNotFoundException($"Metadata file not found: {metadataPath}");

        // Load graph structure from GraphML
        var graphData = _graphMLRepository.Load(graphMLPath);

        // Load metadata from JSON
        var metadataDto = _metadataRepository.Load(metadataPath);

        // Reconstruct GraphModel
        return ReconstructGraphModel(graphData, metadataDto);
    }

    /// <summary>
    /// Reconstruct GraphModel from loaded data
    /// </summary>
    private GraphModel ReconstructGraphModel(LoadedGraphData graphData, GraphMetadataDto metadataDto)
    {
        // Create new model with the loaded graph
        // Note: We can't directly assign the graph, so we need to rebuild it
        var model = new GraphModel();

        // First pass: Create all nodes with metadata
        var nodeMapping = new Dictionary<Guid, NodeMetadata>();

        foreach (var nodeDto in metadataDto.Nodes)
        {
            // Find corresponding ModernSatsuma node
            if (!graphData.NodeIdLookup.TryGetValue(nodeDto.Id, out var satsumaNode))
            {
                // Node in metadata but not in graph - skip or warn
                continue;
            }

            // Get position and size from GraphML or DTO (prefer GraphML if available)
            var position = graphData.NodePositions.TryGetValue(satsumaNode, out var pos)
                ? pos.Position
                : new Point(nodeDto.Position.X, nodeDto.Position.Y);

            var size = graphData.NodePositions.TryGetValue(satsumaNode, out var sizeData)
                ? sizeData.Size
                : new Size(nodeDto.Size.Width, nodeDto.Size.Height);

            // Get display name (prefer GraphML if available)
            var displayName = graphData.NodeDisplayNames.TryGetValue(satsumaNode, out var name)
                ? name
                : nodeDto.DisplayName;

            // Resolve Type from TypeName
            var nodeType = ResolveType(nodeDto.TypeName);

            // Add node to model
            var metadata = model.AddNode(displayName, nodeType, position);

            // Apply remaining DTO properties
            metadata.Size = size;
            nodeDto.ApplyToMetadata(metadata);

            nodeMapping[nodeDto.Id] = metadata;
        }

        // Second pass: Create all connections
        foreach (var connDto in metadataDto.Connections)
        {
            if (!nodeMapping.TryGetValue(connDto.SourceNodeId, out var sourceMeta))
                continue;

            if (!nodeMapping.TryGetValue(connDto.TargetNodeId, out var targetMeta))
                continue;

            var directedness = connDto.IsDirected ? Directedness.Directed : Directedness.Undirected;

            // Create connection
            var arc = model.ConnectNodes(sourceMeta.GraphNode, targetMeta.GraphNode, directedness);

            // Apply metadata to connection
            var connectionMetadata = model.GetConnectionMetadata(arc);
            if (connectionMetadata != null)
            {
                connDto.ApplyToMetadata(connectionMetadata);
            }
        }

        return model;
    }

    /// <summary>
    /// Resolve a type from its name
    /// </summary>
    private Type ResolveType(string typeName)
    {
        // Try to resolve from common types first
        return typeName switch
        {
            "String" => typeof(string),
            "Int32" => typeof(int),
            "Boolean" => typeof(bool),
            "Double" => typeof(double),
            "Object" => typeof(object),
            _ => typeof(object) // Default fallback
        };

        // For more advanced scenarios, could use Type.GetType(typeName)
        // or maintain a type registry
    }

    /// <summary>
    /// Get the metadata file path for a given base path
    /// </summary>
    private static string GetMetadataPath(string basePath)
    {
        var directory = System.IO.Path.GetDirectoryName(basePath) ?? "";
        var fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(basePath);
        return System.IO.Path.Combine(directory, $"{fileNameWithoutExtension}.meta.json");
    }
}
