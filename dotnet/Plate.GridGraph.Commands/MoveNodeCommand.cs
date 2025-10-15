using Plate.GridGraph.Core.Models;

namespace Plate.GridGraph.Commands;

/// <summary>
/// Command to move a node to a new position
/// </summary>
public class MoveNodeCommand : ICommand
{
    private readonly NodeMetadata _node;
    private readonly Point _newPosition;
    private Point _oldPosition;

    public string Description => $"Move node '{_node.DisplayName}'";

    public MoveNodeCommand(NodeMetadata node, Point newPosition)
    {
        _node = node ?? throw new ArgumentNullException(nameof(node));
        _newPosition = newPosition;
    }

    public void Execute()
    {
        _oldPosition = _node.Position;
        _node.Position = _newPosition;
    }

    public void Undo()
    {
        _node.Position = _oldPosition;
    }

    public bool CanExecute()
    {
        return !_node.IsLocked && _newPosition != _node.Position;
    }
}
