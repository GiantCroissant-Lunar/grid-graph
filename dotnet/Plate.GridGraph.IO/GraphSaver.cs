using Plate.GridGraph.Core;
using Plate.GridGraph.IO.Repositories;

namespace Plate.GridGraph.IO;

/// <summary>
/// Coordinates saving a GraphModel to disk using dual-file format:
/// - .graphml file for graph structure (ModernSatsuma topology)
/// - .meta.json file for UI metadata (positions, colors, properties)
/// </summary>
public class GraphSaver
{
    private readonly GraphMLRepository _graphMLRepository;
    private readonly MetadataRepository _metadataRepository;

    public GraphSaver()
    {
        _graphMLRepository = new GraphMLRepository();
        _metadataRepository = new MetadataRepository();
    }

    /// <summary>
    /// Save graph to dual-file format
    /// </summary>
    /// <param name="graphModel">The graph model to save</param>
    /// <param name="basePath">
    /// Base file path (extension will be replaced).
    /// Example: "/path/to/mygraph.gg" will create:
    /// - /path/to/mygraph.graphml
    /// - /path/to/mygraph.meta.json
    /// </param>
    public void Save(GraphModel graphModel, string basePath)
    {
        if (graphModel == null)
            throw new ArgumentNullException(nameof(graphModel));

        if (string.IsNullOrWhiteSpace(basePath))
            throw new ArgumentException("Base path cannot be empty", nameof(basePath));

        // Generate file paths
        var graphMLPath = System.IO.Path.ChangeExtension(basePath, ".graphml");
        var metadataPath = GetMetadataPath(basePath);

        // Ensure directory exists
        var directory = System.IO.Path.GetDirectoryName(basePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Save graph structure
        _graphMLRepository.Save(graphModel.Graph, graphModel.Nodes, graphMLPath);

        // Save metadata
        _metadataRepository.Save(graphModel, metadataPath);
    }

    /// <summary>
    /// Check if both required files exist for a graph
    /// </summary>
    public bool Exists(string basePath)
    {
        var graphMLPath = System.IO.Path.ChangeExtension(basePath, ".graphml");
        var metadataPath = GetMetadataPath(basePath);

        return File.Exists(graphMLPath) && File.Exists(metadataPath);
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
