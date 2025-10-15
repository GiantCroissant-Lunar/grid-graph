using Plate.GridGraph.Core;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.Commands;

/// <summary>
/// Command to create a connection (arc) between two nodes
/// </summary>
public class ConnectNodesCommand : ICommand
{
    private readonly GraphModel _model;
    private readonly Node _source;
    private readonly Node _target;
    private readonly Directedness _directedness;
    private Arc _createdArc;

    public string Description => _directedness == Directedness.Directed
        ? $"Connect nodes (directed)"
        : $"Connect nodes (undirected)";

    public ConnectNodesCommand(GraphModel model, Node source, Node target, Directedness directedness)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _source = source;
        _target = target;
        _directedness = directedness;
    }

    public void Execute()
    {
        _createdArc = _model.ConnectNodes(_source, _target, _directedness);
    }

    public void Undo()
    {
        if (_createdArc == Arc.Invalid)
            throw new InvalidOperationException("Cannot undo: command has not been executed");

        _model.DeleteConnection(_createdArc);
        _createdArc = Arc.Invalid;
    }

    public bool CanExecute()
    {
        return _model.GetMetadata(_source) != null &&
               _model.GetMetadata(_target) != null;
    }
}
