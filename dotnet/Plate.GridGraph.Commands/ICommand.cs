namespace Plate.GridGraph.Commands;

/// <summary>
/// Interface for all graph commands that support undo/redo.
/// Implements the Command pattern for graph operations.
/// </summary>
public interface ICommand
{
    /// <summary>
    /// Human-readable description of the command
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Execute the command
    /// </summary>
    void Execute();

    /// <summary>
    /// Undo the command, reverting to previous state
    /// </summary>
    void Undo();

    /// <summary>
    /// Check if the command can be executed
    /// </summary>
    bool CanExecute();
}
