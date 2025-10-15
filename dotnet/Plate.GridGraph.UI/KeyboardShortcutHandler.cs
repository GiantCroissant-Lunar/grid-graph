using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.Commands;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.UI;

/// <summary>
/// Handles keyboard shortcuts and commands for the graph editor.
/// Supports undo/redo, delete, navigation, and custom commands.
/// </summary>
public class KeyboardShortcutHandler
{
    private readonly GraphModel _model;
    private readonly CommandExecutor _commandExecutor;
    private readonly Viewport _viewport;
    private readonly Dictionary<KeyboardShortcut, Action> _shortcuts;

    // Navigation settings
    private const int SmallStep = 1;
    private const int LargeStep = 5;

    public KeyboardShortcutHandler(GraphModel model, CommandExecutor commandExecutor, Viewport viewport)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _commandExecutor = commandExecutor ?? throw new ArgumentNullException(nameof(commandExecutor));
        _viewport = viewport ?? throw new ArgumentNullException(nameof(viewport));
        _shortcuts = new Dictionary<KeyboardShortcut, Action>();

        RegisterDefaultShortcuts();
    }

    /// <summary>
    /// Registers default keyboard shortcuts.
    /// </summary>
    private void RegisterDefaultShortcuts()
    {
        // Edit operations
        Register(KeyboardShortcut.Undo, HandleUndo);
        Register(KeyboardShortcut.Redo, HandleRedo);
        Register(KeyboardShortcut.Delete, HandleDelete);
        Register(KeyboardShortcut.SelectAll, HandleSelectAll);
        Register(KeyboardShortcut.Escape, HandleEscape);

        // Navigation (arrow keys without modifiers)
        Register(new KeyboardShortcut(Key.Left), () => HandleMoveSelection(-SmallStep, 0));
        Register(new KeyboardShortcut(Key.Right), () => HandleMoveSelection(SmallStep, 0));
        Register(new KeyboardShortcut(Key.Up), () => HandleMoveSelection(0, -SmallStep));
        Register(new KeyboardShortcut(Key.Down), () => HandleMoveSelection(0, SmallStep));

        // Large steps with Shift
        Register(new KeyboardShortcut(Key.Left, KeyModifiers.Shift), () => HandleMoveSelection(-LargeStep, 0));
        Register(new KeyboardShortcut(Key.Right, KeyModifiers.Shift), () => HandleMoveSelection(LargeStep, 0));
        Register(new KeyboardShortcut(Key.Up, KeyModifiers.Shift), () => HandleMoveSelection(0, -LargeStep));
        Register(new KeyboardShortcut(Key.Down, KeyModifiers.Shift), () => HandleMoveSelection(0, LargeStep));

        // Viewport panning with Ctrl+Arrow
        Register(new KeyboardShortcut(Key.Left, KeyModifiers.Ctrl), () => HandlePanViewport(-LargeStep, 0));
        Register(new KeyboardShortcut(Key.Right, KeyModifiers.Ctrl), () => HandlePanViewport(LargeStep, 0));
        Register(new KeyboardShortcut(Key.Up, KeyModifiers.Ctrl), () => HandlePanViewport(0, -LargeStep));
        Register(new KeyboardShortcut(Key.Down, KeyModifiers.Ctrl), () => HandlePanViewport(0, LargeStep));

        // View operations
        Register(new KeyboardShortcut(Key.Home), HandleResetCamera);
        Register(new KeyboardShortcut(Key.F, KeyModifiers.Ctrl), HandleFocusSelection);
    }

    /// <summary>
    /// Registers a custom keyboard shortcut.
    /// </summary>
    public void Register(KeyboardShortcut shortcut, Action handler)
    {
        _shortcuts[shortcut] = handler;
    }

    /// <summary>
    /// Unregisters a keyboard shortcut.
    /// </summary>
    public void Unregister(KeyboardShortcut shortcut)
    {
        _shortcuts.Remove(shortcut);
    }

    /// <summary>
    /// Handles a key press event.
    /// Returns true if the key was handled by a shortcut.
    /// </summary>
    public bool HandleKeyPress(Key key, KeyModifiers modifiers = KeyModifiers.None)
    {
        // Find matching shortcut
        var shortcut = _shortcuts.Keys.FirstOrDefault(s => s.Matches(key, modifiers));

        if (shortcut != null && _shortcuts.TryGetValue(shortcut, out var handler))
        {
            handler();
            return true;
        }

        return false;
    }

    /// <summary>
    /// Gets all registered shortcuts with their descriptions.
    /// </summary>
    public Dictionary<KeyboardShortcut, string> GetShortcutDescriptions()
    {
        return new Dictionary<KeyboardShortcut, string>
        {
            [KeyboardShortcut.Undo] = "Undo last action",
            [KeyboardShortcut.Redo] = "Redo last undone action",
            [KeyboardShortcut.Delete] = "Delete selected nodes",
            [KeyboardShortcut.SelectAll] = "Select all nodes",
            [KeyboardShortcut.Escape] = "Clear selection",
            [new KeyboardShortcut(Key.Left)] = "Move selection left",
            [new KeyboardShortcut(Key.Right)] = "Move selection right",
            [new KeyboardShortcut(Key.Up)] = "Move selection up",
            [new KeyboardShortcut(Key.Down)] = "Move selection down",
            [new KeyboardShortcut(Key.Left, KeyModifiers.Shift)] = "Move selection left (large step)",
            [new KeyboardShortcut(Key.Right, KeyModifiers.Shift)] = "Move selection right (large step)",
            [new KeyboardShortcut(Key.Up, KeyModifiers.Shift)] = "Move selection up (large step)",
            [new KeyboardShortcut(Key.Down, KeyModifiers.Shift)] = "Move selection down (large step)",
            [new KeyboardShortcut(Key.Left, KeyModifiers.Ctrl)] = "Pan viewport left",
            [new KeyboardShortcut(Key.Right, KeyModifiers.Ctrl)] = "Pan viewport right",
            [new KeyboardShortcut(Key.Up, KeyModifiers.Ctrl)] = "Pan viewport up",
            [new KeyboardShortcut(Key.Down, KeyModifiers.Ctrl)] = "Pan viewport down",
            [new KeyboardShortcut(Key.Home)] = "Reset camera to origin",
            [new KeyboardShortcut(Key.F, KeyModifiers.Ctrl)] = "Focus on selection"
        };
    }

    #region Command Handlers

    private void HandleUndo()
    {
        if (_commandExecutor.CanUndo)
        {
            _commandExecutor.Undo();
        }
    }

    private void HandleRedo()
    {
        if (_commandExecutor.CanRedo)
        {
            _commandExecutor.Redo();
        }
    }

    private void HandleDelete()
    {
        var selected = _model.GetSelectedNodes().ToList();

        if (selected.Count == 0)
            return;

        // Create delete commands for all selected nodes
        foreach (var node in selected)
        {
            var deleteCmd = new DeleteNodeCommand(_model, node.GraphNode);
            _commandExecutor.Execute(deleteCmd);
        }
    }

    private void HandleSelectAll()
    {
        foreach (var node in _model.Nodes)
        {
            node.IsSelected = true;
        }
    }

    private void HandleEscape()
    {
        _model.ClearSelection();
    }

    private void HandleMoveSelection(int deltaX, int deltaY)
    {
        var selected = _model.GetSelectedNodes().ToList();

        if (selected.Count == 0)
            return;

        // Move all selected nodes
        foreach (var node in selected)
        {
            if (node.IsLocked)
                continue;

            var newPosition = new Point(
                node.Position.X + deltaX,
                node.Position.Y + deltaY
            );

            var moveCmd = new MoveNodeCommand(node, newPosition);
            _commandExecutor.Execute(moveCmd);
        }
    }

    private void HandlePanViewport(int deltaX, int deltaY)
    {
        _viewport.Pan(deltaX, deltaY);
    }

    private void HandleResetCamera()
    {
        _viewport.CameraPosition = Point.Empty;
    }

    private void HandleFocusSelection()
    {
        var selected = _model.GetSelectedNodes().ToList();

        if (selected.Count == 0)
            return;

        // Calculate bounding box of selection
        var minX = selected.Min(n => n.Position.X);
        var minY = selected.Min(n => n.Position.Y);
        var maxX = selected.Max(n => n.Position.X + n.Size.Width);
        var maxY = selected.Max(n => n.Position.Y + n.Size.Height);

        var centerX = (minX + maxX) / 2;
        var centerY = (minY + maxY) / 2;

        _viewport.CenterOn(new Point(centerX, centerY));
    }

    #endregion
}
