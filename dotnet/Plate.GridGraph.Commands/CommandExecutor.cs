namespace Plate.GridGraph.Commands;

/// <summary>
/// Executes commands and maintains undo/redo stacks.
/// Provides command history management for the graph editor.
/// </summary>
public class CommandExecutor
{
    private readonly Stack<ICommand> _undoStack;
    private readonly Stack<ICommand> _redoStack;
    private readonly int _maxUndoLevels;

    /// <summary>
    /// Event raised when a command is executed
    /// </summary>
    public event EventHandler<CommandExecutedEventArgs>? CommandExecuted;

    /// <summary>
    /// Event raised when a command is undone
    /// </summary>
    public event EventHandler<CommandExecutedEventArgs>? CommandUndone;

    /// <summary>
    /// Event raised when a command is redone
    /// </summary>
    public event EventHandler<CommandExecutedEventArgs>? CommandRedone;

    /// <summary>
    /// Can undo operation be performed?
    /// </summary>
    public bool CanUndo => _undoStack.Count > 0;

    /// <summary>
    /// Can redo operation be performed?
    /// </summary>
    public bool CanRedo => _redoStack.Count > 0;

    /// <summary>
    /// Number of commands in undo history
    /// </summary>
    public int UndoCount => _undoStack.Count;

    /// <summary>
    /// Number of commands in redo history
    /// </summary>
    public int RedoCount => _redoStack.Count;

    public CommandExecutor(int maxUndoLevels = 50)
    {
        if (maxUndoLevels < 1)
            throw new ArgumentException("Max undo levels must be at least 1", nameof(maxUndoLevels));

        _maxUndoLevels = maxUndoLevels;
        _undoStack = new Stack<ICommand>(maxUndoLevels);
        _redoStack = new Stack<ICommand>();
    }

    /// <summary>
    /// Execute a command and add it to the undo stack
    /// </summary>
    public void Execute(ICommand command)
    {
        if (command == null)
            throw new ArgumentNullException(nameof(command));

        if (!command.CanExecute())
            throw new InvalidOperationException($"Cannot execute command: {command.Description}");

        // Execute the command
        command.Execute();

        // Add to undo stack
        _undoStack.Push(command);

        // Clear redo stack (executing a new command invalidates redo history)
        _redoStack.Clear();

        // Limit undo stack size
        TrimUndoStack();

        // Raise event
        CommandExecuted?.Invoke(this, new CommandExecutedEventArgs(command));
    }

    /// <summary>
    /// Undo the last command
    /// </summary>
    public void Undo()
    {
        if (!CanUndo)
            throw new InvalidOperationException("Nothing to undo");

        var command = _undoStack.Pop();
        command.Undo();

        _redoStack.Push(command);

        CommandUndone?.Invoke(this, new CommandExecutedEventArgs(command));
    }

    /// <summary>
    /// Redo the last undone command
    /// </summary>
    public void Redo()
    {
        if (!CanRedo)
            throw new InvalidOperationException("Nothing to redo");

        var command = _redoStack.Pop();
        command.Execute();

        _undoStack.Push(command);

        CommandRedone?.Invoke(this, new CommandExecutedEventArgs(command));
    }

    /// <summary>
    /// Clear all undo/redo history
    /// </summary>
    public void Clear()
    {
        _undoStack.Clear();
        _redoStack.Clear();
    }

    /// <summary>
    /// Get description of next undo operation
    /// </summary>
    public string? GetUndoDescription()
    {
        return CanUndo ? _undoStack.Peek().Description : null;
    }

    /// <summary>
    /// Get description of next redo operation
    /// </summary>
    public string? GetRedoDescription()
    {
        return CanRedo ? _redoStack.Peek().Description : null;
    }

    private void TrimUndoStack()
    {
        if (_undoStack.Count <= _maxUndoLevels)
            return;

        // Create new stack with only the most recent commands
        var commands = _undoStack.Take(_maxUndoLevels).Reverse().ToList();
        _undoStack.Clear();

        foreach (var command in commands)
        {
            _undoStack.Push(command);
        }
    }
}

/// <summary>
/// Event arguments for command execution events
/// </summary>
public class CommandExecutedEventArgs : EventArgs
{
    public ICommand Command { get; }
    public string Description => Command.Description;

    public CommandExecutedEventArgs(ICommand command)
    {
        Command = command;
    }
}
