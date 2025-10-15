# RFC-002: Grid-Graph Architecture & Design

**Status**: Draft
**Created**: 2025-10-14
**Author**: Plate Framework Team
**Related**: RFC-001 (Overview), RFC-003 (Roadmap)

---

## Abstract

This RFC defines the technical architecture, component design, and implementation patterns for Grid-Graph. It covers the integration between Terminal.Gui v2, Plate.ModernSatsuma, and custom domain logic.

---

## 1. System Architecture

### 1.1 Layered Architecture

```
┌───────────────────────────────────────────────────────────────┐
│                     Presentation Layer                        │
│  ┌─────────────┐  ┌─────────────┐  ┌──────────────┐         │
│  │  GraphView  │  │ PropertyPane│  │  StatusBar   │         │
│  │  (Canvas)   │  │ (Inspector) │  │  (Commands)  │         │
│  └─────────────┘  └─────────────┘  └──────────────┘         │
│         │                 │                  │                │
└─────────┼─────────────────┼──────────────────┼────────────────┘
          │                 │                  │
┌─────────┼─────────────────┼──────────────────┼────────────────┐
│         ▼                 ▼                  ▼                 │
│                   Application Layer                           │
│  ┌────────────────────────────────────────────────────┐      │
│  │              CommandExecutor                       │      │
│  │  (Undo/Redo Stack, Command Pattern)              │      │
│  └────────────────────────────────────────────────────┘      │
│         │                                                     │
│         ▼                                                     │
│  ┌────────────────────────────────────────────────────┐      │
│  │              GraphController                       │      │
│  │  (Coordinates domain operations)                  │      │
│  └────────────────────────────────────────────────────┘      │
└───────────────────────────────────────────────────────────────┘
          │
┌─────────┼─────────────────────────────────────────────────────┐
│         ▼                                                      │
│                      Domain Layer                             │
│  ┌──────────────────┐  ┌──────────────────┐                  │
│  │   GraphModel     │  │  NodeMetadata    │                  │
│  │   (Wrapper)      │  │  Repository      │                  │
│  └──────────────────┘  └──────────────────┘                  │
│         │                        │                            │
│         ▼                        ▼                            │
│  ┌──────────────────────────────────────────────────┐        │
│  │     Plate.ModernSatsuma (Graph Library)         │        │
│  │  - CustomGraph                                   │        │
│  │  - Algorithms (Dijkstra, BFS, etc.)             │        │
│  └──────────────────────────────────────────────────┘        │
└───────────────────────────────────────────────────────────────┘
          │
┌─────────┼─────────────────────────────────────────────────────┐
│         ▼                                                      │
│                  Infrastructure Layer                         │
│  ┌──────────────────┐  ┌──────────────────┐                  │
│  │  GraphMLRepo     │  │  JsonMetadataRepo│                  │
│  │  (Persistence)   │  │  (UI State)      │                  │
│  └──────────────────┘  └──────────────────┘                  │
└───────────────────────────────────────────────────────────────┘
```

### 1.2 Component Responsibilities

**Presentation Layer (Terminal.Gui)**
- Rendering nodes/connections as text/Unicode
- Handling keyboard/mouse input
- Viewport management (scrolling, panning)
- Visual feedback (selection, hover states)

**Application Layer**
- Command execution and history (undo/redo)
- Validation of user actions
- Coordinating between UI and domain
- Application state management

**Domain Layer**
- Graph structure (nodes, arcs)
- Business rules (validation, constraints)
- Graph algorithms (pathfinding, analysis)
- Domain events

**Infrastructure Layer**
- File I/O (GraphML, JSON)
- Serialization/deserialization
- External tool integration

---

## 2. Core Components

### 2.1 GraphModel (Domain Core)

**Responsibility**: Wrapper around ModernSatsuma's CustomGraph, managing both graph structure and UI metadata.

```csharp
namespace Plate.GridGraph.Core;

public class GraphModel
{
    private readonly CustomGraph _graph;
    private readonly NodeMetadataRepository _metadata;
    private readonly Dictionary<Arc, ConnectionMetadata> _connections;

    public IGraph Graph => _graph;
    public IReadOnlyCollection<NodeMetadata> Nodes => _metadata.GetAll();

    // Core operations
    public NodeMetadata AddNode(string name, Type nodeType, Point position);
    public bool DeleteNode(Node node);
    public Arc ConnectNodes(Node source, Node target, Directedness direction);
    public bool DeleteConnection(Arc arc);

    // Queries
    public NodeMetadata? GetMetadata(Node node);
    public IEnumerable<Arc> GetIncomingArcs(Node node);
    public IEnumerable<Arc> GetOutgoingArcs(Node node);

    // Graph algorithms (delegates to ModernSatsuma)
    public PathResult FindShortestPath(Node source, Node target);
    public IEnumerable<Node> BreadthFirstTraversal(Node start);
    public bool HasCycle();
    public IEnumerable<IEnumerable<Node>> GetStronglyConnectedComponents();
}
```

**Design Notes**:
- Encapsulates ModernSatsuma's `CustomGraph` - UI layer never directly accesses it
- Maintains 1:1 mapping between `Node` (ModernSatsuma) and `NodeMetadata` (UI)
- Validates operations before delegating to underlying graph
- Raises domain events for state changes

### 2.2 NodeMetadata (Domain Model)

**Responsibility**: Store UI-specific properties not in ModernSatsuma's graph structure.

```csharp
namespace Plate.GridGraph.Core;

public class NodeMetadata
{
    // Identity
    public Node GraphNode { get; init; }      // Reference to ModernSatsuma node
    public Guid Id { get; init; }             // Stable ID for serialization

    // Visual properties
    public Point Position { get; set; }       // Character cell coordinates (X, Y)
    public Size Size { get; set; }            // Width, Height in character cells
    public string DisplayName { get; set; }   // User-visible label
    public NodeColor Color { get; set; }      // Terminal color scheme

    // Type information
    public string TypeName { get; set; }      // Fully-qualified type name
    public Type NodeType { get; set; }        // Runtime type (not serialized)

    // Data payload
    public Dictionary<string, object> Properties { get; set; } // Custom data

    // State
    public bool IsSelected { get; set; }
    public bool IsLocked { get; set; }        // Prevent editing

    // Layout hints
    public string? Group { get; set; }        // Grouping for visual organization
}

public struct Point
{
    public int X { get; set; }  // Character cell column
    public int Y { get; set; }  // Character cell row
}

public struct Size
{
    public int Width { get; set; }   // Minimum 10 cells
    public int Height { get; set; }  // Minimum 3 cells
}

public enum NodeColor
{
    Default,    // Terminal default
    Primary,    // Blue
    Success,    // Green
    Warning,    // Yellow
    Danger,     // Red
    Info        // Cyan
}
```

**Design Notes**:
- Separates concerns: ModernSatsuma handles graph topology, metadata handles presentation
- `Position` in character cells, not pixels (e.g., X=10, Y=5 = 10th column, 5th row)
- `Properties` dictionary allows extensibility without schema changes
- `Guid` ensures stable references across save/load cycles

### 2.3 ConnectionMetadata (Domain Model)

**Responsibility**: Store visual properties for arcs.

```csharp
namespace Plate.GridGraph.Core;

public class ConnectionMetadata
{
    public Arc GraphArc { get; init; }
    public Guid Id { get; init; }

    // Visual properties
    public ConnectionStyle Style { get; set; }
    public ConnectionColor Color { get; set; }
    public string? Label { get; set; }

    // Routing (future: custom paths)
    public List<Point>? Waypoints { get; set; }  // For manual routing
}

public enum ConnectionStyle
{
    Solid,      // ────
    Dashed,     // ┄┄┄┄
    Dotted,     // ····
    Bold        // ━━━━
}

public enum ConnectionColor
{
    Default,
    Highlight,
    Muted
}
```

### 2.4 GraphView (Presentation)

**Responsibility**: Terminal.Gui view rendering the graph canvas.

```csharp
namespace Plate.GridGraph.UI;

public class GraphView : View
{
    private readonly GraphModel _model;
    private readonly NodeRenderer _nodeRenderer;
    private readonly ConnectionRenderer _connectionRenderer;

    // Viewport state
    private Point _viewportOffset;  // Scroll position
    private Node? _selectedNode;
    private Node? _hoveredNode;

    // Interaction modes
    public InteractionMode Mode { get; set; }

    // Rendering
    public override void OnDrawContent(Rect bounds)
    {
        // 1. Clear canvas
        Driver.SetAttribute(ColorScheme.Normal);

        // 2. Render connections (under nodes)
        foreach (var arc in _model.Graph.Arcs())
        {
            _connectionRenderer.Render(arc, bounds, _viewportOffset);
        }

        // 3. Render nodes
        foreach (var metadata in _model.Nodes)
        {
            var screenPos = WorldToScreen(metadata.Position);
            if (IsVisible(screenPos, bounds))
            {
                _nodeRenderer.Render(metadata, screenPos,
                    metadata.IsSelected, metadata.GraphNode == _hoveredNode);
            }
        }

        // 4. Render selection marquee (if dragging)
        if (_isSelecting)
        {
            RenderSelectionBox(_selectionStart, _selectionEnd);
        }
    }

    // Input handling
    public override bool OnKeyDown(KeyEvent keyEvent)
    {
        return keyEvent.Key switch
        {
            Key.Delete => DeleteSelectedNodes(),
            Key.C | Key.CtrlMask => CopySelectedNodes(),
            Key.V | Key.CtrlMask => PasteNodes(),
            Key.Z | Key.CtrlMask => Undo(),
            Key.Y | Key.CtrlMask => Redo(),
            _ => base.OnKeyDown(keyEvent)
        };
    }

    public override bool OnMouseEvent(MouseEvent mouseEvent)
    {
        var worldPos = ScreenToWorld(new Point(mouseEvent.X, mouseEvent.Y));

        return mouseEvent.Flags switch
        {
            MouseFlags.Button1Clicked => HandleClick(worldPos),
            MouseFlags.Button1Pressed => HandleDragStart(worldPos),
            MouseFlags.Button1Released => HandleDragEnd(worldPos),
            MouseFlags.ReportMousePosition => HandleHover(worldPos),
            MouseFlags.Button3Clicked => ShowContextMenu(worldPos),
            _ => false
        };
    }

    // Coordinate transformation
    private Point WorldToScreen(Point world)
        => new(world.X - _viewportOffset.X, world.Y - _viewportOffset.Y);

    private Point ScreenToWorld(Point screen)
        => new(screen.X + _viewportOffset.X, screen.Y + _viewportOffset.Y);
}

public enum InteractionMode
{
    Select,     // Click to select, drag to move
    Pan,        // Drag to pan viewport (Space key held)
    Connect,    // Click node A, then B to connect
    Delete      // Click to delete
}
```

**Design Notes**:
- Inherits from Terminal.Gui's `View` base class
- Implements viewport culling (only render visible nodes)
- Separates rendering logic into `NodeRenderer` and `ConnectionRenderer`
- Coordinate systems: World (character cells) vs. Screen (viewport-relative)

### 2.5 NodeRenderer (Presentation)

**Responsibility**: Render individual nodes as Terminal.Gui visuals.

```csharp
namespace Plate.GridGraph.UI;

public class NodeRenderer
{
    public void Render(NodeMetadata node, Point screenPos,
                      bool isSelected, bool isHovered)
    {
        var width = node.Size.Width;
        var height = node.Size.Height;

        // Determine visual style
        var borderStyle = isSelected ? BorderStyle.Double : BorderStyle.Single;
        var color = isHovered ? ColorScheme.HotNormal : ColorScheme.Normal;

        // Draw border
        DrawBox(screenPos, width, height, borderStyle, color);

        // Draw title (truncated if needed)
        var title = TruncateString(node.DisplayName, width - 2);
        Driver.AddStr(screenPos.X + 1, screenPos.Y, title);

        // Draw type label (smaller font if supported)
        var typeLabel = $"({node.TypeName})";
        Driver.AddStr(screenPos.X + 1, screenPos.Y + 1, typeLabel);

        // Draw port indicators (if applicable)
        DrawPorts(node, screenPos, width, height);
    }

    private void DrawBox(Point pos, int width, int height,
                        BorderStyle style, Attribute color)
    {
        // Unicode box-drawing characters
        var chars = GetBoxChars(style);

        Driver.SetAttribute(color);

        // Top border
        Driver.AddRune(pos.X, pos.Y, chars.TopLeft);
        for (int i = 1; i < width - 1; i++)
            Driver.AddRune(pos.X + i, pos.Y, chars.Horizontal);
        Driver.AddRune(pos.X + width - 1, pos.Y, chars.TopRight);

        // Sides
        for (int i = 1; i < height - 1; i++)
        {
            Driver.AddRune(pos.X, pos.Y + i, chars.Vertical);
            Driver.AddRune(pos.X + width - 1, pos.Y + i, chars.Vertical);
        }

        // Bottom border
        Driver.AddRune(pos.X, pos.Y + height - 1, chars.BottomLeft);
        for (int i = 1; i < width - 1; i++)
            Driver.AddRune(pos.X + i, pos.Y + height - 1, chars.Horizontal);
        Driver.AddRune(pos.X + width - 1, pos.Y + height - 1, chars.BottomRight);
    }

    private BoxChars GetBoxChars(BorderStyle style) => style switch
    {
        BorderStyle.Single => new BoxChars
        {
            TopLeft = '┌', TopRight = '┐',
            BottomLeft = '└', BottomRight = '┘',
            Horizontal = '─', Vertical = '│'
        },
        BorderStyle.Double => new BoxChars
        {
            TopLeft = '╔', TopRight = '╗',
            BottomLeft = '╚', BottomRight = '╝',
            Horizontal = '═', Vertical = '║'
        },
        _ => throw new ArgumentException($"Unknown style: {style}")
    };
}

public enum BorderStyle
{
    Single,
    Double,
    Rounded  // ╭╮╰╯ (future)
}

public struct BoxChars
{
    public Rune TopLeft, TopRight, BottomLeft, BottomRight;
    public Rune Horizontal, Vertical;
}
```

### 2.6 ConnectionRenderer (Presentation)

**Responsibility**: Render arcs (connections) between nodes.

```csharp
namespace Plate.GridGraph.UI;

public class ConnectionRenderer
{
    private readonly GraphModel _model;

    public void Render(Arc arc, Rect bounds, Point viewportOffset)
    {
        var sourceNode = _model.Graph.U(arc);
        var targetNode = _model.Graph.V(arc);

        var sourceMeta = _model.GetMetadata(sourceNode);
        var targetMeta = _model.GetMetadata(targetNode);

        if (sourceMeta == null || targetMeta == null) return;

        // Calculate connection points (exit/entry points on nodes)
        var startPoint = GetConnectionPoint(sourceMeta, targetMeta, isSource: true);
        var endPoint = GetConnectionPoint(targetMeta, sourceMeta, isSource: false);

        // Transform to screen coordinates
        var screenStart = WorldToScreen(startPoint, viewportOffset);
        var screenEnd = WorldToScreen(endPoint, viewportOffset);

        // Draw path (Manhattan routing)
        DrawManhattanPath(screenStart, screenEnd,
            _model.Graph.IsEdge(arc) ? Directedness.Undirected : Directedness.Directed);
    }

    private void DrawManhattanPath(Point start, Point end, Directedness direction)
    {
        // Simple L-shaped routing: horizontal then vertical
        // Future: implement proper orthogonal edge routing algorithm

        int midX = start.X + (end.X - start.X) / 2;

        // Horizontal segment (start to midpoint)
        DrawHorizontalLine(start.X, midX, start.Y);

        // Vertical segment (midpoint to end Y)
        DrawVerticalLine(midX, start.Y, end.Y);

        // Horizontal segment (midpoint to end)
        DrawHorizontalLine(midX, end.X, end.Y);

        // Arrow head (if directed)
        if (direction == Directedness.Directed)
        {
            DrawArrowHead(end, GetDirection(midX, end.X, end.Y, end.Y));
        }
    }

    private void DrawHorizontalLine(int x1, int x2, int y)
    {
        int start = Math.Min(x1, x2);
        int end = Math.Max(x1, x2);

        for (int x = start; x <= end; x++)
        {
            Driver.AddRune(x, y, '─');
        }
    }

    private void DrawVerticalLine(int x, int y1, int y2)
    {
        int start = Math.Min(y1, y2);
        int end = Math.Max(y1, y2);

        for (int y = start; y <= end; y++)
        {
            Driver.AddRune(x, y, '│');
        }

        // Draw corners (L-junction characters)
        // Future: detect intersections and use appropriate junction chars
        // ├ ┤ ┬ ┴ ┼ for T-junctions and crossings
    }

    private void DrawArrowHead(Point pos, Direction dir)
    {
        Rune arrowChar = dir switch
        {
            Direction.Right => '▶',
            Direction.Left => '◀',
            Direction.Up => '▲',
            Direction.Down => '▼',
            _ => '●'
        };

        Driver.AddRune(pos.X, pos.Y, arrowChar);
    }

    private Point GetConnectionPoint(NodeMetadata source, NodeMetadata target,
                                     bool isSource)
    {
        // Determine which side of the node to connect from
        // Based on relative positions of source and target

        var sourceCenter = new Point(
            source.Position.X + source.Size.Width / 2,
            source.Position.Y + source.Size.Height / 2
        );

        var targetCenter = new Point(
            target.Position.X + target.Size.Width / 2,
            target.Position.Y + target.Size.Height / 2
        );

        int dx = targetCenter.X - sourceCenter.X;
        int dy = targetCenter.Y - sourceCenter.Y;

        // Choose side based on direction
        if (Math.Abs(dx) > Math.Abs(dy))
        {
            // Connect from left/right
            return dx > 0
                ? new Point(source.Position.X + source.Size.Width, sourceCenter.Y)
                : new Point(source.Position.X - 1, sourceCenter.Y);
        }
        else
        {
            // Connect from top/bottom
            return dy > 0
                ? new Point(sourceCenter.X, source.Position.Y + source.Size.Height)
                : new Point(sourceCenter.X, source.Position.Y - 1);
        }
    }
}

public enum Direction
{
    Right, Left, Up, Down
}
```

**Design Notes**:
- Manhattan routing (orthogonal lines) is simplest for TUI
- Future enhancement: proper orthogonal edge routing (min bends, avoid overlaps)
- Unicode box-drawing chars handle intersections: ├ ┤ ┬ ┴ ┼
- Arrow heads indicate direction for directed arcs

---

## 3. Command Pattern (Undo/Redo)

### 3.1 ICommand Interface

```csharp
namespace Plate.GridGraph.Commands;

public interface ICommand
{
    string Description { get; }
    void Execute();
    void Undo();
    bool CanExecute();
}

public class CommandExecutor
{
    private readonly Stack<ICommand> _undoStack = new();
    private readonly Stack<ICommand> _redoStack = new();
    private const int MaxUndoLevels = 50;

    public void Execute(ICommand command)
    {
        if (!command.CanExecute())
            throw new InvalidOperationException($"Cannot execute: {command.Description}");

        command.Execute();

        _undoStack.Push(command);
        _redoStack.Clear();  // Executing new command clears redo history

        // Limit stack size
        if (_undoStack.Count > MaxUndoLevels)
        {
            var items = _undoStack.Take(MaxUndoLevels).ToList();
            _undoStack.Clear();
            items.Reverse();
            foreach (var item in items)
                _undoStack.Push(item);
        }
    }

    public void Undo()
    {
        if (!CanUndo) return;

        var command = _undoStack.Pop();
        command.Undo();
        _redoStack.Push(command);
    }

    public void Redo()
    {
        if (!CanRedo) return;

        var command = _redoStack.Pop();
        command.Execute();
        _undoStack.Push(command);
    }

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;
}
```

### 3.2 Example Commands

```csharp
public class AddNodeCommand : ICommand
{
    private readonly GraphModel _model;
    private readonly string _name;
    private readonly Type _nodeType;
    private readonly Point _position;
    private NodeMetadata? _createdNode;

    public string Description => $"Add node '{_name}'";

    public void Execute()
    {
        _createdNode = _model.AddNode(_name, _nodeType, _position);
    }

    public void Undo()
    {
        if (_createdNode != null)
            _model.DeleteNode(_createdNode.GraphNode);
    }

    public bool CanExecute() => true;
}

public class DeleteNodeCommand : ICommand
{
    private readonly GraphModel _model;
    private readonly Node _node;
    private NodeMetadata? _savedMetadata;
    private List<(Arc arc, Node u, Node v)>? _savedConnections;

    public string Description => $"Delete node";

    public void Execute()
    {
        // Save state for undo
        _savedMetadata = _model.GetMetadata(_node);
        _savedConnections = _model.Graph.Arcs(_node)
            .Select(a => (a, _model.Graph.U(a), _model.Graph.V(a)))
            .ToList();

        _model.DeleteNode(_node);
    }

    public void Undo()
    {
        if (_savedMetadata == null) return;

        // Recreate node
        var recreated = _model.AddNode(
            _savedMetadata.DisplayName,
            _savedMetadata.NodeType,
            _savedMetadata.Position
        );

        // Restore connections
        foreach (var (arc, u, v) in _savedConnections!)
        {
            _model.ConnectNodes(u, v,
                _model.Graph.IsEdge(arc) ? Directedness.Undirected : Directedness.Directed);
        }
    }

    public bool CanExecute() => _model.GetMetadata(_node) != null;
}

public class ConnectNodesCommand : ICommand
{
    private readonly GraphModel _model;
    private readonly Node _source;
    private readonly Node _target;
    private readonly Directedness _direction;
    private Arc _createdArc;

    public string Description => $"Connect nodes";

    public void Execute()
    {
        _createdArc = _model.ConnectNodes(_source, _target, _direction);
    }

    public void Undo()
    {
        _model.DeleteConnection(_createdArc);
    }

    public bool CanExecute()
        => _model.GetMetadata(_source) != null
        && _model.GetMetadata(_target) != null;
}

public class MoveNodeCommand : ICommand
{
    private readonly NodeMetadata _node;
    private readonly Point _newPosition;
    private Point _oldPosition;

    public string Description => $"Move node '{_node.DisplayName}'";

    public void Execute()
    {
        _oldPosition = _node.Position;
        _node.Position = _newPosition;
    }

    public void Undo()
    {
        _node.Position = _oldPosition;
    }

    public bool CanExecute() => !_node.IsLocked;
}
```

---

## 4. Serialization

### 4.1 Dual-Format Persistence

Grid-Graph uses two files for complete state:

1. **`graph.graphml`** - Graph topology (ModernSatsuma format)
   - Nodes, arcs, directedness
   - Portable to other tools

2. **`graph.meta.json`** - UI metadata (Grid-Graph specific)
   - Node positions, colors, sizes
   - UI state (viewport, selection)

### 4.2 GraphML Serialization

```csharp
namespace Plate.GridGraph.IO;

public class GraphMLRepository
{
    public void Save(GraphModel model, string path)
    {
        // Use ModernSatsuma's built-in GraphML writer
        using var writer = new GraphMLIO.Writer(path);

        writer.WriteGraph(model.Graph,
            nodeId: n => model.GetMetadata(n)?.Id.ToString() ?? n.Id.ToString(),
            arcId: a => a.Id.ToString()
        );
    }

    public CustomGraph Load(string path, out Dictionary<string, Node> idMap)
    {
        using var reader = new GraphMLIO.Reader(path);

        var graph = new CustomGraph();
        idMap = new Dictionary<string, Node>();

        // ModernSatsuma handles parsing
        reader.ReadGraph(graph,
            onNode: (nodeId) => {
                var node = graph.AddNode();
                idMap[nodeId] = node;
                return node;
            },
            onArc: (arcId, sourceId, targetId, directed) => {
                var source = idMap[sourceId];
                var target = idMap[targetId];
                return graph.AddArc(source, target,
                    directed ? Directedness.Directed : Directedness.Undirected);
            }
        );

        return graph;
    }
}
```

### 4.3 Metadata JSON Serialization

```csharp
public class MetadataRepository
{
    public void Save(IEnumerable<NodeMetadata> nodes,
                     IEnumerable<ConnectionMetadata> connections,
                     string path)
    {
        var data = new MetadataFile
        {
            Version = "1.0",
            Nodes = nodes.Select(n => new NodeMetadataDto
            {
                Id = n.Id,
                Position = n.Position,
                Size = n.Size,
                DisplayName = n.DisplayName,
                TypeName = n.TypeName,
                Color = n.Color,
                Properties = n.Properties
            }).ToList(),
            Connections = connections.Select(c => new ConnectionMetadataDto
            {
                Id = c.Id,
                Style = c.Style,
                Color = c.Color,
                Label = c.Label
            }).ToList()
        };

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        File.WriteAllText(path, json);
    }

    public MetadataFile Load(string path)
    {
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<MetadataFile>(json)!;
    }
}

public class MetadataFile
{
    public string Version { get; set; } = "1.0";
    public List<NodeMetadataDto> Nodes { get; set; } = new();
    public List<ConnectionMetadataDto> Connections { get; set; } = new();
}
```

---

## 5. Application Structure

### 5.1 Project Layout

```
Plate.GridGraph/
├── Plate.GridGraph.Core/              # Domain layer
│   ├── Models/
│   │   ├── GraphModel.cs
│   │   ├── NodeMetadata.cs
│   │   └── ConnectionMetadata.cs
│   ├── Repositories/
│   │   ├── IGraphRepository.cs
│   │   └── NodeMetadataRepository.cs
│   └── Algorithms/
│       └── GraphAnalyzer.cs           # Wrapper around ModernSatsuma algos
│
├── Plate.GridGraph.Commands/          # Application layer
│   ├── ICommand.cs
│   ├── CommandExecutor.cs
│   ├── AddNodeCommand.cs
│   ├── DeleteNodeCommand.cs
│   ├── ConnectNodesCommand.cs
│   └── MoveNodeCommand.cs
│
├── Plate.GridGraph.IO/                # Infrastructure layer
│   ├── GraphMLRepository.cs
│   ├── MetadataRepository.cs
│   └── DTOs/
│       ├── NodeMetadataDto.cs
│       └── ConnectionMetadataDto.cs
│
├── Plate.GridGraph.UI/                # Presentation layer
│   ├── Views/
│   │   ├── GraphView.cs
│   │   ├── PropertyPanel.cs
│   │   ├── StatusBar.cs
│   │   └── HelpDialog.cs
│   ├── Rendering/
│   │   ├── NodeRenderer.cs
│   │   ├── ConnectionRenderer.cs
│   │   └── SelectionRenderer.cs
│   ├── Controllers/
│   │   └── GraphController.cs
│   └── Program.cs                     # Entry point
│
└── Plate.GridGraph.Tests/
    ├── Core/
    │   └── GraphModelTests.cs
    ├── Commands/
    │   └── CommandExecutorTests.cs
    └── IO/
        └── SerializationTests.cs
```

### 5.2 Dependency Injection

```csharp
// Program.cs
public class Program
{
    public static void Main(string[] args)
    {
        // Setup DI container
        var services = new ServiceCollection();

        // Register dependencies
        services.AddSingleton<GraphModel>();
        services.AddSingleton<NodeMetadataRepository>();
        services.AddSingleton<CommandExecutor>();
        services.AddSingleton<GraphMLRepository>();
        services.AddSingleton<MetadataRepository>();
        services.AddTransient<NodeRenderer>();
        services.AddTransient<ConnectionRenderer>();

        var provider = services.BuildServiceProvider();

        // Create Terminal.Gui application
        Application.Init();

        try
        {
            var top = Application.Top;

            // Create main window
            var window = new Window("Grid-Graph Editor")
            {
                X = 0, Y = 0,
                Width = Dim.Fill(),
                Height = Dim.Fill()
            };

            // Create views
            var graphView = new GraphView(
                provider.GetRequiredService<GraphModel>(),
                provider.GetRequiredService<NodeRenderer>(),
                provider.GetRequiredService<ConnectionRenderer>()
            )
            {
                X = 0, Y = 0,
                Width = Dim.Percent(70),
                Height = Dim.Fill(1)
            };

            var propertyPanel = new PropertyPanel(
                provider.GetRequiredService<GraphModel>()
            )
            {
                X = Pos.Right(graphView),
                Y = 0,
                Width = Dim.Fill(),
                Height = Dim.Fill(1)
            };

            var statusBar = new StatusBar(
                provider.GetRequiredService<CommandExecutor>()
            );

            window.Add(graphView, propertyPanel);
            top.Add(window, statusBar);

            Application.Run();
        }
        finally
        {
            Application.Shutdown();
        }
    }
}
```

---

## 6. Design Patterns Summary

| Pattern | Usage | Location |
|---------|-------|----------|
| **Command** | Undo/redo functionality | `Plate.GridGraph.Commands` |
| **Repository** | Data persistence abstraction | `Plate.GridGraph.IO` |
| **Model-View-Controller** | UI architecture | `GraphView` (View), `GraphController` (Controller), `GraphModel` (Model) |
| **Strategy** | Rendering algorithms | `NodeRenderer`, `ConnectionRenderer` |
| **Observer** | Model change notifications | `GraphModel` raises events, views subscribe |
| **Facade** | Simplify ModernSatsuma API | `GraphModel` wraps `CustomGraph` |
| **Adapter** | Terminal.Gui integration | `GraphView` adapts domain model to TUI |

---

## 7. Cross-Cutting Concerns

### 7.1 Error Handling

- **Validation**: Commands validate preconditions in `CanExecute()`
- **User Feedback**: Errors displayed in status bar or modal dialogs
- **Logging**: Structured logging via `ILogger<T>` (Serilog)

### 7.2 Performance

- **Viewport Culling**: Only render visible nodes/arcs
- **Lazy Evaluation**: Defer expensive calculations (e.g., graph algorithms)
- **Caching**: Cache rendered node visuals (if unchanged)

### 7.3 Testing

- **Unit Tests**: Core domain logic (xUnit)
- **Integration Tests**: Command execution with real graph
- **UI Tests**: Limited (Terminal.Gui has testing challenges)

---

## Next Steps

Proceed to **RFC-003** for implementation roadmap and milestones.

---

**End of RFC-002**
