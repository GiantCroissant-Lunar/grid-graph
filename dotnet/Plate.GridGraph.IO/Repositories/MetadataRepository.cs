using System.Text.Json;
using System.Text.Json.Serialization;
using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.IO.DTOs;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.IO.Repositories;

/// <summary>
/// Repository for saving and loading graph metadata to/from JSON format.
/// Handles all UI-specific data (positions, colors, custom properties, etc.).
/// </summary>
public class MetadataRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
        }
    };

    /// <summary>
    /// Save metadata to JSON file
    /// </summary>
    /// <param name="graphModel">The graph model containing all metadata</param>
    /// <param name="filePath">Output JSON file path</param>
    public void Save(GraphModel graphModel, string filePath)
    {
        var dto = new GraphMetadataDto
        {
            Version = "1.0",
            SavedAt = DateTime.UtcNow,
            Nodes = new List<NodeMetadataDto>(),
            Connections = new List<ConnectionMetadataDto>()
        };

        // Save node metadata
        foreach (var nodeMetadata in graphModel.Nodes)
        {
            dto.Nodes.Add(NodeMetadataDto.FromMetadata(nodeMetadata));
        }

        // Save connection metadata
        var metadataLookup = graphModel.Nodes.ToDictionary(n => n.GraphNode, n => n);

        foreach (var connectionMetadata in graphModel.GetAllConnections())
        {
            var arc = connectionMetadata.GraphArc;
            var sourceNode = graphModel.Graph.U(arc);
            var targetNode = graphModel.Graph.V(arc);

            if (metadataLookup.TryGetValue(sourceNode, out var sourceMeta) &&
                metadataLookup.TryGetValue(targetNode, out var targetMeta))
            {
                var isDirected = !graphModel.Graph.IsEdge(arc);

                dto.Connections.Add(ConnectionMetadataDto.FromMetadata(
                    connectionMetadata,
                    sourceMeta.Id,
                    targetMeta.Id,
                    isDirected
                ));
            }
        }

        // Write to file
        var json = JsonSerializer.Serialize(dto, JsonOptions);
        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// Load metadata from JSON file
    /// </summary>
    /// <param name="filePath">Input JSON file path</param>
    /// <returns>Deserialized metadata DTO</returns>
    public GraphMetadataDto Load(string filePath)
    {
        var json = File.ReadAllText(filePath);
        var dto = JsonSerializer.Deserialize<GraphMetadataDto>(json, JsonOptions);

        if (dto == null)
        {
            throw new InvalidOperationException($"Failed to deserialize metadata from {filePath}");
        }

        return dto;
    }
}
