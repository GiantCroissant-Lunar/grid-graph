using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.Commands;

namespace Plate.GridGraph.UI;

/// <summary>
/// Handles mouse interactions for the graph view.
/// Supports click-to-select, drag-to-move nodes, and viewport panning.
/// </summary>
public class MouseInteractionHandler
{
    private readonly GraphModel _model;
    private readonly Viewport _viewport;
    private readonly CommandExecutor _commandExecutor;

    // Drag state
    private NodeMetadata? _draggedNode;
    private Point _dragStartMousePos;
    private Point _dragStartNodePos;
    private bool _isDraggingViewport;
    private Point _viewportDragStart;

    public MouseInteractionHandler(GraphModel model, Viewport viewport, CommandExecutor commandExecutor)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _viewport = viewport ?? throw new ArgumentNullException(nameof(viewport));
        _commandExecutor = commandExecutor ?? throw new ArgumentNullException(nameof(commandExecutor));
    }

    /// <summary>
    /// Handles mouse button press events.
    /// Returns true if the event was handled.
    /// </summary>
    public bool OnMouseDown(Point screenPos, MouseButton button)
    {
        var worldPos = _viewport.ScreenToWorld(screenPos);

        if (button == MouseButton.Left)
        {
            // Try to find node at position
            var node = HitTestNode(worldPos);

            if (node != null)
            {
                // Start dragging node
                _draggedNode = node;
                _dragStartMousePos = worldPos;
                _dragStartNodePos = node.Position;

                // Select the node
                _model.SelectNode(node.GraphNode, clearOthers: true);
                return true;
            }
            else
            {
                // Start dragging viewport
                _isDraggingViewport = true;
                _viewportDragStart = screenPos;
                _model.ClearSelection();
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Handles mouse movement events.
    /// Returns true if the event was handled.
    /// </summary>
    public bool OnMouseMove(Point screenPos)
    {
        if (_draggedNode != null)
        {
            // Drag node
            var worldPos = _viewport.ScreenToWorld(screenPos);
            var delta = new Point(
                worldPos.X - _dragStartMousePos.X,
                worldPos.Y - _dragStartMousePos.Y
            );

            // Update node position (will be committed on mouse up)
            _draggedNode.Position = new Point(
                _dragStartNodePos.X + delta.X,
                _dragStartNodePos.Y + delta.Y
            );

            return true;
        }
        else if (_isDraggingViewport)
        {
            // Pan viewport
            var delta = new Point(
                screenPos.X - _viewportDragStart.X,
                screenPos.Y - _viewportDragStart.Y
            );

            // Pan in opposite direction of mouse movement
            _viewport.Pan(-delta.X, -delta.Y);
            _viewportDragStart = screenPos;

            return true;
        }

        return false;
    }

    /// <summary>
    /// Handles mouse button release events.
    /// Returns true if the event was handled.
    /// </summary>
    public bool OnMouseUp(Point screenPos, MouseButton button)
    {
        if (button == MouseButton.Left)
        {
            if (_draggedNode != null)
            {
                // Commit node movement as a command
                var finalPos = _draggedNode.Position;

                if (finalPos != _dragStartNodePos)
                {
                    // Create undo/redo command for the move
                    var moveCommand = new MoveNodeCommand(_draggedNode, finalPos);

                    // Reset to start position first, then execute command
                    _draggedNode.Position = _dragStartNodePos;
                    _commandExecutor.Execute(moveCommand);
                }

                _draggedNode = null;
                return true;
            }
            else if (_isDraggingViewport)
            {
                _isDraggingViewport = false;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Handles mouse click events (full click = down + up at same position).
    /// Returns true if the event was handled.
    /// </summary>
    public bool OnClick(Point screenPos, MouseButton button)
    {
        var worldPos = _viewport.ScreenToWorld(screenPos);

        if (button == MouseButton.Left)
        {
            var node = HitTestNode(worldPos);

            if (node != null)
            {
                _model.SelectNode(node.GraphNode, clearOthers: true);
                return true;
            }
            else
            {
                _model.ClearSelection();
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Finds the topmost node at a given world position.
    /// Returns null if no node is found.
    /// </summary>
    public NodeMetadata? HitTestNode(Point worldPos)
    {
        // Iterate in reverse order to find topmost node
        // (later nodes in collection are drawn on top)
        var nodes = _model.Nodes.Reverse();

        foreach (var node in nodes)
        {
            if (IsPointInNode(worldPos, node))
            {
                return node;
            }
        }

        return null;
    }

    /// <summary>
    /// Tests if a point is inside a node's bounding box.
    /// </summary>
    public static bool IsPointInNode(Point point, NodeMetadata node)
    {
        return point.X >= node.Position.X &&
               point.X < node.Position.X + node.Size.Width &&
               point.Y >= node.Position.Y &&
               point.Y < node.Position.Y + node.Size.Height;
    }

    /// <summary>
    /// Cancels any ongoing drag operation.
    /// </summary>
    public void CancelDrag()
    {
        if (_draggedNode != null)
        {
            // Restore original position
            _draggedNode.Position = _dragStartNodePos;
            _draggedNode = null;
        }

        _isDraggingViewport = false;
    }

    /// <summary>
    /// Gets whether a node is currently being dragged.
    /// </summary>
    public bool IsDraggingNode => _draggedNode != null;

    /// <summary>
    /// Gets whether the viewport is currently being dragged.
    /// </summary>
    public bool IsDraggingViewport => _isDraggingViewport;

    /// <summary>
    /// Gets the currently dragged node, if any.
    /// </summary>
    public NodeMetadata? DraggedNode => _draggedNode;
}

/// <summary>
/// Mouse button enumeration.
/// </summary>
public enum MouseButton
{
    Left,
    Right,
    Middle
}
