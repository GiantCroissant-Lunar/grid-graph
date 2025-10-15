using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.Commands;

/// <summary>
/// Command to add a new node to the graph
/// </summary>
public class AddNodeCommand : ICommand
{
    private readonly GraphModel _model;
    private readonly string _name;
    private readonly Type _nodeType;
    private readonly Point _position;
    private NodeMetadata? _createdNode;

    public string Description => $"Add node '{_name}'";

    public AddNodeCommand(GraphModel model, string name, Type nodeType, Point position)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _name = name ?? throw new ArgumentNullException(nameof(name));
        _nodeType = nodeType ?? throw new ArgumentNullException(nameof(nodeType));
        _position = position;
    }

    public void Execute()
    {
        _createdNode = _model.AddNode(_name, _nodeType, _position);
    }

    public void Undo()
    {
        if (_createdNode == null)
            throw new InvalidOperationException("Cannot undo: command has not been executed");

        _model.DeleteNode(_createdNode.GraphNode);
        _createdNode = null;
    }

    public bool CanExecute()
    {
        return !string.IsNullOrWhiteSpace(_name);
    }
}
