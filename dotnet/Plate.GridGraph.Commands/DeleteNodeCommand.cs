using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.Commands;

/// <summary>
/// Command to delete a node and all its connections.
/// Saves full state for restoration on undo.
/// </summary>
public class DeleteNodeCommand : ICommand
{
    private readonly GraphModel _model;
    private readonly Node _node;

    // Saved state for undo
    private NodeMetadata? _savedMetadata;
    private List<SavedConnection>? _savedConnections;

    public string Description => $"Delete node";

    public DeleteNodeCommand(GraphModel model, Node node)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _node = node;
    }

    public void Execute()
    {
        // Save state before deleting
        _savedMetadata = _model.GetMetadata(_node);
        if (_savedMetadata == null)
            throw new InvalidOperationException($"Node {_node.Id} not found in graph");

        // Save all connections
        _savedConnections = new List<SavedConnection>();
        foreach (var arc in _model.Graph.Arcs(_node))
        {
            var u = _model.Graph.U(arc);
            var v = _model.Graph.V(arc);
            var isEdge = _model.Graph.IsEdge(arc);
            var metadata = _model.GetConnectionMetadata(arc);

            _savedConnections.Add(new SavedConnection
            {
                SourceNode = u,
                TargetNode = v,
                Directedness = isEdge ? Directedness.Undirected : Directedness.Directed,
                Metadata = metadata
            });
        }

        // Delete the node
        _model.DeleteNode(_node);
    }

    public void Undo()
    {
        if (_savedMetadata == null)
            throw new InvalidOperationException("Cannot undo: command has not been executed");

        // Recreate the node
        var recreated = _model.AddNode(
            _savedMetadata.DisplayName,
            _savedMetadata.NodeType ?? typeof(object),
            _savedMetadata.Position
        );

        // Restore all metadata properties
        recreated.Size = _savedMetadata.Size;
        recreated.Color = _savedMetadata.Color;
        recreated.IsLocked = _savedMetadata.IsLocked;
        recreated.Group = _savedMetadata.Group;

        // Restore custom properties
        foreach (var (key, value) in _savedMetadata.Properties)
        {
            recreated.Properties[key] = value;
        }

        // Restore connections
        if (_savedConnections != null)
        {
            foreach (var conn in _savedConnections)
            {
                // Determine actual nodes (recreated node might be source or target)
                var source = conn.SourceNode == _node ? recreated.GraphNode : conn.SourceNode;
                var target = conn.TargetNode == _node ? recreated.GraphNode : conn.TargetNode;

                // Only restore if both nodes still exist
                if (_model.Graph.HasNode(source) && _model.Graph.HasNode(target))
                {
                    var arc = _model.ConnectNodes(source, target, conn.Directedness);

                    // Restore connection metadata if it existed
                    if (conn.Metadata != null)
                    {
                        var arcMetadata = _model.GetConnectionMetadata(arc);
                        if (arcMetadata != null)
                        {
                            arcMetadata.Style = conn.Metadata.Style;
                            arcMetadata.Color = conn.Metadata.Color;
                            arcMetadata.Label = conn.Metadata.Label;
                        }
                    }
                }
            }
        }
    }

    public bool CanExecute()
    {
        return _model.GetMetadata(_node) != null;
    }

    private class SavedConnection
    {
        public Node SourceNode { get; init; }
        public Node TargetNode { get; init; }
        public Directedness Directedness { get; init; }
        public ConnectionMetadata? Metadata { get; init; }
    }
}
