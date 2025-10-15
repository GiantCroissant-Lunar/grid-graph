using Terminal.Gui;
using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using TGuiSize = Terminal.Gui.Size;
using TGuiPoint = Terminal.Gui.Point;
using GraphSize = Plate.GridGraph.Core.Models.Size;
using GraphPoint = Plate.GridGraph.Core.Models.Point;

namespace Plate.GridGraph.UI;

/// <summary>
/// Terminal.Gui view for rendering and interacting with a graph
/// </summary>
public class GraphView : View
{
    private readonly GraphModel _model;
    private readonly Viewport _viewport;
    private NodeMetadata? _selectedNode;

    public event EventHandler<NodeMetadata>? NodeSelected;

    public GraphView(GraphModel model)
    {
        _model = model;
        _viewport = new Viewport(new GraphSize(80, 24)); // Will be updated on layout

        CanFocus = true;
        WantMousePositionReports = true;
    }

    public override void OnDrawContent(Rect contentArea)
    {
        base.OnDrawContent(contentArea);

        // Update viewport size based on actual content area
        _viewport.ViewportSize = new GraphSize(contentArea.Width, contentArea.Height);

        // Create character buffer for rendering
        var buffer = new char[contentArea.Height, contentArea.Width];

        // Initialize with spaces
        for (int y = 0; y < contentArea.Height; y++)
        {
            for (int x = 0; x < contentArea.Width; x++)
            {
                buffer[y, x] = ' ';
            }
        }

        // Render connections first (so nodes draw on top)
        foreach (var connection in _model.GetAllConnections())
        {
            var sourceNode = _model.GetMetadata(_model.Graph.U(connection.GraphArc));
            var targetNode = _model.GetMetadata(_model.Graph.V(connection.GraphArc));

            if (sourceNode != null && targetNode != null)
            {
                RenderConnectionToBuffer(sourceNode, targetNode, buffer, connection);
            }
        }

        // Render each visible node
        foreach (var node in _model.Nodes)
        {
            if (_viewport.IsVisible(node.Position, node.Size))
            {
                RenderNodeToBuffer(node, buffer);
            }
        }

        // Draw buffer to Terminal.Gui
        for (int y = 0; y < buffer.GetLength(0) && y < contentArea.Height; y++)
        {
            for (int x = 0; x < buffer.GetLength(1) && x < contentArea.Width; x++)
            {
                var ch = buffer[y, x];
                if (ch != ' ')
                {
                    Move(x, y);
                    Driver.AddRune(ch);
                }
            }
        }
    }

    private void RenderConnectionToBuffer(NodeMetadata source, NodeMetadata target, char[,] buffer, ConnectionMetadata connection)
    {
        // Route the connection
        var path = ConnectionRouter.RouteAutomatic(source, target);

        // Convert world coordinates to screen coordinates
        var screenPath = path.Select(p => _viewport.WorldToScreen(p)).ToList();

        // Render to buffer
        var isDirected = !_model.Graph.IsEdge(connection.GraphArc);
        ConnectionRenderer.RenderToBuffer(screenPath, buffer, isDirected);
    }

    private void RenderNodeToBuffer(NodeMetadata node, char[,] buffer)
    {
        var screenPos = _viewport.WorldToScreen(node.Position);
        var lines = node.IsSelected
            ? NodeRenderer.RenderSelected(node)
            : node.IsHighlighted
                ? NodeRenderer.RenderHighlighted(node)
                : NodeRenderer.Render(node);

        for (int row = 0; row < lines.Length; row++)
        {
            var y = screenPos.Y + row;
            if (y < 0 || y >= buffer.GetLength(0)) continue;

            var line = lines[row];
            for (int col = 0; col < line.Length; col++)
            {
                var x = screenPos.X + col;
                if (x < 0 || x >= buffer.GetLength(1)) continue;

                buffer[y, x] = line[col];
            }
        }
    }

    public override bool OnMouseEvent(MouseEvent mouseEvent)
    {
        if (mouseEvent.Flags.HasFlag(MouseFlags.Button1Clicked))
        {
            // Convert screen position to world position
            var worldPos = _viewport.ScreenToWorld(new GraphPoint(mouseEvent.X, mouseEvent.Y));

            // Find node at position
            var clickedNode = _model.FindNodeAtPosition(worldPos);

            if (clickedNode != null)
            {
                // Deselect previous
                if (_selectedNode != null)
                {
                    _selectedNode.IsSelected = false;
                }

                // Select new node
                clickedNode.IsSelected = true;
                _selectedNode = clickedNode;

                // Notify listeners
                NodeSelected?.Invoke(this, clickedNode);

                // Refresh display
                SetNeedsDisplay();
                return true;
            }
            else
            {
                // Clear selection if clicking empty space
                if (_selectedNode != null)
                {
                    _selectedNode.IsSelected = false;
                    _selectedNode = null;
                    NodeSelected?.Invoke(this, null!);
                    SetNeedsDisplay();
                    return true;
                }
            }
        }

        return base.OnMouseEvent(mouseEvent);
    }

    public override bool ProcessKey(KeyEvent keyEvent)
    {
        // Handle arrow keys for viewport panning
        var panAmount = 5;
        var handled = false;

        switch (keyEvent.Key)
        {
            case Terminal.Gui.Key.CursorUp:
                _viewport.Pan(0, -panAmount);
                handled = true;
                break;
            case Terminal.Gui.Key.CursorDown:
                _viewport.Pan(0, panAmount);
                handled = true;
                break;
            case Terminal.Gui.Key.CursorLeft:
                _viewport.Pan(-panAmount, 0);
                handled = true;
                break;
            case Terminal.Gui.Key.CursorRight:
                _viewport.Pan(panAmount, 0);
                handled = true;
                break;
            case Terminal.Gui.Key.Home:
                // Reset viewport to origin
                _viewport.Pan(-_viewport.ViewportSize.Width * 100, -_viewport.ViewportSize.Height * 100);
                handled = true;
                break;
        }

        if (handled)
        {
            SetNeedsDisplay();
            return true;
        }

        return base.ProcessKey(keyEvent);
    }

    /// <summary>
    /// Get the currently selected node
    /// </summary>
    public NodeMetadata? SelectedNode => _selectedNode;

    /// <summary>
    /// Get the viewport for this graph view
    /// </summary>
    public Viewport Viewport => _viewport;
}
