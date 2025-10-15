# Grid-Graph Developer Guide

**Version 1.0** | Extending and Contributing

---

## Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [Project Structure](#project-structure)
3. [Core Concepts](#core-concepts)
4. [API Reference](#api-reference)
5. [Extending Grid-Graph](#extending-grid-graph)
6. [Testing](#testing)
7. [Contributing](#contributing)

---

## Architecture Overview

Grid-Graph follows **Clean Architecture** principles with clear separation of concerns:

```
┌──────────────────────────────────────────────────┐
│  Presentation Layer (Plate.GridGraph.UI)        │
│  - Terminal.Gui views                            │
│  - Rendering (NodeRenderer, ConnectionRenderer)  │
│  - User interaction handlers                     │
└──────────────────────────────────────────────────┘
                       ↓
┌──────────────────────────────────────────────────┐
│  Application Layer (Plate.GridGraph.Commands)   │
│  - Command pattern (ICommand)                    │
│  - Command executor (Undo/Redo)                  │
│  - Application services                          │
└──────────────────────────────────────────────────┘
                       ↓
┌──────────────────────────────────────────────────┐
│  Domain Layer (Plate.GridGraph.Core)            │
│  - GraphModel (aggregate root)                   │
│  - NodeMetadata, ConnectionMetadata              │
│  - Domain services and repositories              │
└──────────────────────────────────────────────────┘
                       ↓
┌──────────────────────────────────────────────────┐
│  Infrastructure Layer (Plate.GridGraph.IO)      │
│  - Serialization (GraphML + JSON)                │
│  - File I/O                                      │
│  - External integrations                         │
└──────────────────────────────────────────────────┘
                       ↓
┌──────────────────────────────────────────────────┐
│  External Dependencies                           │
│  - Plate.ModernSatsuma (graph algorithms)        │
│  - Terminal.Gui (TUI framework)                  │
└──────────────────────────────────────────────────┘
```

### Design Patterns

- **Repository Pattern**: NodeMetadataRepository for metadata storage
- **Command Pattern**: All mutations go through ICommand implementations
- **Observer Pattern**: Events for graph changes (NodePropertyChanged, NodeSelected)
- **Adapter Pattern**: GraphModel wraps ModernSatsuma's CustomGraph
- **Strategy Pattern**: Different rendering strategies (normal, selected, highlighted)

---

## Project Structure

### Plate.GridGraph.Core

**Purpose**: Domain layer with business logic

**Key Files**:
```
Core/
├── GraphModel.cs                    # Aggregate root for graph operations
├── Models/
│   ├── NodeMetadata.cs             # Node visual/UI properties
│   ├── ConnectionMetadata.cs       # Arc visual properties
│   ├── Point.cs                    # 2D coordinate (X, Y)
│   ├── Size.cs                     # 2D dimensions (Width, Height)
│   ├── NodeColor.cs                # Enum for node color schemes
│   └── ConnectionStyle.cs          # Enum for connection styles
└── Repositories/
    └── NodeMetadataRepository.cs   # In-memory metadata storage
```

**Responsibilities**:
- Graph structure management
- Metadata association
- Domain validation
- Business rules

### Plate.GridGraph.Commands

**Purpose**: Application layer with use cases

**Key Files**:
```
Commands/
├── ICommand.cs                     # Command interface
├── CommandExecutor.cs              # Undo/redo stack (50 levels)
├── AddNodeCommand.cs               # Create new node
├── DeleteNodeCommand.cs            # Remove node + connections
├── ConnectNodesCommand.cs          # Create arc between nodes
└── MoveNodeCommand.cs              # Reposition node
```

**Responsibilities**:
- Encapsulate operations
- Support undo/redo
- Validate preconditions
- Maintain command history

### Plate.GridGraph.IO

**Purpose**: Infrastructure layer for persistence

**Key Files**:
```
IO/
├── DTOs/
│   ├── NodeMetadataDto.cs          # Serializable node data
│   ├── ConnectionMetadataDto.cs    # Serializable connection data
│   └── GraphMetadataDto.cs         # Root serialization object
├── Repositories/
│   ├── GraphMLRepository.cs        # ModernSatsuma GraphML I/O
│   └── MetadataRepository.cs       # JSON metadata I/O
├── GraphSaver.cs                   # Coordinated save operation
└── GraphLoader.cs                  # Coordinated load operation
```

**Responsibilities**:
- Dual-file serialization (.graphml + .meta.json)
- DTO conversion
- File I/O operations
- External tool compatibility

### Plate.GridGraph.UI

**Purpose**: Presentation layer with Terminal.Gui

**Key Files**:
```
UI/
├── Program.cs                      # Application entry point
├── GraphView.cs                    # Main graph rendering view
├── PropertyPanel.cs                # Node property editor
├── PropertyEditorDemo.cs           # Main application window
├── NodeRenderer.cs                 # Node visualization
├── ConnectionRenderer.cs           # Arc visualization
├── ConnectionRouter.cs             # Path calculation
├── Viewport.cs                     # World/screen coordinate mapping
├── AlgorithmVisualizer.cs          # Algorithm execution + highlighting
├── AlgorithmMenu.cs                # Algorithm selection dialog
├── KeyboardShortcutHandler.cs      # Keyboard event routing
├── MouseInteractionHandler.cs      # Mouse event routing
├── CommandPalette.cs               # Fuzzy command search
├── KeyboardDemo.cs                 # Keyboard demo app
└── InteractiveDemo.cs              # Mouse demo app
```

**Responsibilities**:
- Terminal rendering
- User input handling
- View state management
- UI event coordination

### Plate.GridGraph.Tests

**Purpose**: Automated testing

**Structure**:
```
Tests/
├── Core/
│   └── GraphModelTests.cs          # Domain logic tests
├── Commands/
│   ├── CommandExecutorTests.cs     # Undo/redo tests
│   └── CommandTests.cs             # Individual command tests
├── IO/
│   └── SerializationTests.cs       # Roundtrip save/load tests
└── UI/
    ├── NodeRendererTests.cs        # Rendering tests
    ├── ConnectionRendererTests.cs
    ├── ConnectionRouterTests.cs
    ├── ViewportTests.cs
    ├── KeyboardShortcutHandlerTests.cs
    ├── MouseInteractionHandlerTests.cs
    └── CommandPaletteTests.cs
```

**Statistics**: 154 tests, 70%+ coverage

---

## Core Concepts

### GraphModel

The `GraphModel` class is the aggregate root for all graph operations:

```csharp
public class GraphModel
{
    private readonly CustomGraph _graph;                      // ModernSatsuma graph
    private readonly NodeMetadataRepository _nodeMetadata;    // UI properties
    private readonly Dictionary<Arc, ConnectionMetadata> _connectionMetadata;

    // Node operations
    public NodeMetadata AddNode(string name, Type nodeType, Point position);
    public bool DeleteNode(Node node);

    // Connection operations
    public Arc ConnectNodes(Node source, Node target, Directedness direction);
    public bool DeleteConnection(Arc arc);

    // Metadata access
    public NodeMetadata? GetMetadata(Node node);
    public ConnectionMetadata? GetConnectionMetadata(Arc arc);

    // Selection
    public void SelectNode(Node node, bool clearOthers = true);
    public void ClearSelection();

    // Properties
    public IGraph Graph { get; }                    // Underlying ModernSatsuma graph
    public IReadOnlyCollection<NodeMetadata> Nodes { get; }
    public int NodeCount { get; }
    public int ArcCount { get; }
}
```

### NodeMetadata

Visual and UI properties for a node:

```csharp
public class NodeMetadata
{
    // Core identity
    public Node GraphNode { get; init; }            // ModernSatsuma node reference
    public Guid Id { get; init; }                   // Stable unique ID for serialization

    // Visual properties
    public Point Position { get; set; }             // (X, Y) in world coordinates
    public Size Size { get; set; }                  // (Width, Height) in characters
    public NodeColor Color { get; set; }            // Color scheme

    // Display
    public string DisplayName { get; set; }         // User-visible name
    public string TypeName { get; set; }            // Type for serialization
    public Type? NodeType { get; set; }             // Runtime type

    // State
    public bool IsSelected { get; set; }            // User selection
    public bool IsHighlighted { get; set; }         // Algorithm visualization
    public bool IsLocked { get; set; }              // Prevent editing

    // Data
    public Dictionary<string, object> Properties { get; set; }  // Custom key-value pairs
    public string? Group { get; set; }              // Optional grouping

    // Helpers
    public Point Center { get; }                    // Calculate center point
    public bool ContainsPoint(Point point);         // Hit testing
    public T? GetProperty<T>(string key, T? defaultValue = default);
    public void SetProperty<T>(string key, T value);
}
```

### Command Pattern

All graph modifications go through commands for undo/redo:

```csharp
public interface ICommand
{
    void Execute();
    void Undo();
}

// Example: AddNodeCommand
public class AddNodeCommand : ICommand
{
    private readonly GraphModel _model;
    private readonly string _name;
    private readonly Type _nodeType;
    private readonly Point _position;
    private NodeMetadata? _createdNode;

    public void Execute()
    {
        _createdNode = _model.AddNode(_name, _nodeType, _position);
    }

    public void Undo()
    {
        if (_createdNode != null)
        {
            _model.DeleteNode(_createdNode.GraphNode);
        }
    }
}

// Usage
var executor = new CommandExecutor();
var command = new AddNodeCommand(model, "MyNode", typeof(string), new Point(10, 10));
executor.Execute(command);  // Do
executor.Undo();            // Undo
executor.Redo();            // Redo
```

### Viewport System

Coordinates mapping between world space (graph) and screen space (terminal):

```csharp
public class Viewport
{
    public Size ViewportSize { get; set; }          // Screen size in characters
    public Point Offset { get; private set; }       // World offset

    // Coordinate transformations
    public Point WorldToScreen(Point worldPos);     // World → Screen
    public Point ScreenToWorld(Point screenPos);    // Screen → World

    // Visibility testing
    public bool IsVisible(Point position, Size size);

    // Navigation
    public void Pan(int deltaX, int deltaY);
}
```

Example usage:
```csharp
var viewport = new Viewport(new Size(80, 24));

// Node at world position (100, 50)
var nodePos = new Point(100, 50);

// Pan viewport to show node
viewport.Pan(-100 + 40, -50 + 12);  // Center in 80x24 viewport

// Convert for rendering
var screenPos = viewport.WorldToScreen(nodePos);  // ~(40, 12)
```

---

## API Reference

### Creating a Graph Programmatically

```csharp
using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.ModernSatsuma;

// Create model
var model = new GraphModel();

// Add nodes
var inputNode = model.AddNode("Input", typeof(string), new Point(5, 3));
inputNode.Color = NodeColor.Primary;
inputNode.Size = new Size(15, 5);
inputNode.SetProperty("DataType", "String");

var processNode = model.AddNode("Process", typeof(int), new Point(25, 3));
processNode.Color = NodeColor.Info;
processNode.Size = new Size(15, 5);

var outputNode = model.AddNode("Output", typeof(string), new Point(45, 3));
outputNode.Color = NodeColor.Success;
outputNode.Size = new Size(15, 5);

// Connect nodes
model.ConnectNodes(inputNode.GraphNode, processNode.GraphNode, Directedness.Directed);
model.ConnectNodes(processNode.GraphNode, outputNode.GraphNode, Directedness.Directed);

// Query
Console.WriteLine($"Graph has {model.NodeCount} nodes and {model.ArcCount} connections");
```

### Using Commands

```csharp
using Plate.GridGraph.Commands;

var executor = new CommandExecutor();

// Add node with undo support
var addCmd = new AddNodeCommand(model, "NewNode", typeof(object), new Point(10, 10));
executor.Execute(addCmd);

// Move node
var node = model.Nodes.First();
var moveCmd = new MoveNodeCommand(node, new Point(20, 20));
executor.Execute(moveCmd);

// Undo both operations
executor.Undo();  // Undo move
executor.Undo();  // Undo add

// Redo
executor.Redo();  // Redo add
executor.Redo();  // Redo move

// Check state
Console.WriteLine($"Can undo: {executor.CanUndo}");
Console.WriteLine($"Can redo: {executor.CanRedo}");
```

### Saving and Loading

```csharp
using Plate.GridGraph.IO;
using Plate.GridGraph.IO.Repositories;

// Setup repositories
var graphMLRepo = new GraphMLRepository();
var metadataRepo = new MetadataRepository();

// Save
var saver = new GraphSaver(graphMLRepo, metadataRepo);
saver.Save(model, "my-graph");
// Creates: my-graph.graphml and my-graph.meta.json

// Load
var loader = new GraphLoader(graphMLRepo, metadataRepo);
var loadedModel = loader.Load("my-graph");
```

### Running Algorithms

```csharp
using Plate.GridGraph.UI;

// Create visualizer
var visualizer = new AlgorithmVisualizer(model, graphView);

// Find shortest path
var source = model.Nodes.First();
var target = model.Nodes.Last();
visualizer.VisualizeShortestPath(source, target);
// Highlights path and shows distance

// Run BFS
var startNode = model.Nodes.First();
visualizer.VisualizeBFS(startNode);
// Highlights reachable nodes

// Detect cycles
visualizer.VisualizeCycles();
// Highlights nodes in cycles

// Find strongly connected components
visualizer.VisualizeStronglyConnectedComponents();
// Colors nodes by component

// Clear highlights
visualizer.ClearHighlights();
```

---

## Extending Grid-Graph

### Adding a New Command

1. **Create command class**:

```csharp
using Plate.GridGraph.Commands;
using Plate.GridGraph.Core;

public class RenameNodeCommand : ICommand
{
    private readonly NodeMetadata _node;
    private readonly string _newName;
    private string _oldName;

    public RenameNodeCommand(NodeMetadata node, string newName)
    {
        _node = node;
        _newName = newName;
        _oldName = node.DisplayName;
    }

    public void Execute()
    {
        _oldName = _node.DisplayName;
        _node.DisplayName = _newName;
    }

    public void Undo()
    {
        _node.DisplayName = _oldName;
    }
}
```

2. **Add tests**:

```csharp
[Fact]
public void RenameNodeCommand_ChangesName()
{
    var model = new GraphModel();
    var node = model.AddNode("OldName", typeof(string), Point.Empty);
    var command = new RenameNodeCommand(node, "NewName");

    command.Execute();
    Assert.Equal("NewName", node.DisplayName);

    command.Undo();
    Assert.Equal("OldName", node.DisplayName);
}
```

### Adding a New Algorithm

1. **Add method to AlgorithmVisualizer**:

```csharp
public void VisualizeDFS(NodeMetadata startNode)
{
    ClearHighlights();

    var dfs = new Dfs();
    dfs.Run(_model.Graph, startNode.GraphNode);

    // Highlight visited nodes
    foreach (var node in _model.Graph.Nodes())
    {
        if (dfs.Reached(node))
        {
            var nodeMeta = _model.GetMetadata(node);
            if (nodeMeta != null)
            {
                nodeMeta.IsHighlighted = true;
            }
        }
    }

    _graphView.SetNeedsDisplay();

    MessageBox.Query("DFS Complete",
        "Depth-first search traversal complete.",
        "OK");
}
```

2. **Add to AlgorithmMenu**:

```csharp
algorithmList.SetSource(new List<string>
{
    "Shortest Path (Dijkstra)",
    "Breadth-First Search (BFS)",
    "Depth-First Search (DFS)",  // NEW
    "Detect Cycles",
    "Strongly Connected Components",
    "Clear Highlights"
});

// In switch statement
case 2: // DFS
    RunDFS(model, visualizer);
    break;
```

### Adding a New Node Color

1. **Update NodeColor enum**:

```csharp
public enum NodeColor
{
    Default,
    Primary,
    Success,
    Warning,
    Info,
    Danger,
    Custom1,  // NEW
    Custom2   // NEW
}
```

2. **Update color picker** in PropertyPanel.cs - it automatically picks up enum values

### Custom Node Types

To support custom node types with specific behaviors:

1. **Create a node type interface**:

```csharp
public interface IGraphNode
{
    string GetDescription();
    bool Validate();
}
```

2. **Implement in your types**:

```csharp
public class DataSourceNode : IGraphNode
{
    public string ConnectionString { get; set; }

    public string GetDescription() => $"Data source: {ConnectionString}";
    public bool Validate() => !string.IsNullOrEmpty(ConnectionString);
}
```

3. **Store type info in NodeMetadata**:

```csharp
var node = model.AddNode("MyDataSource", typeof(DataSourceNode), new Point(10, 10));
node.NodeType = typeof(DataSourceNode);
node.SetProperty("ConnectionString", "Server=localhost;...");
```

---

## Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter "FullyQualifiedName~GraphModelTests"

# Run with coverage (requires coverlet)
dotnet test /p:CollectCoverage=true
```

### Test Structure

**Arrange-Act-Assert** pattern:

```csharp
[Fact]
public void AddNode_CreatesNodeWithMetadata()
{
    // Arrange
    var model = new GraphModel();

    // Act
    var metadata = model.AddNode("TestNode", typeof(string), new Point(10, 10));

    // Assert
    Assert.NotNull(metadata);
    Assert.Equal("TestNode", metadata.DisplayName);
    Assert.Equal(new Point(10, 10), metadata.Position);
}
```

### Test Categories

- **Unit Tests**: Test individual methods in isolation
- **Integration Tests**: Test multiple components together
- **Roundtrip Tests**: Test save/load data integrity

### Coverage Goals

- **Core**: 80%+ coverage (business logic)
- **Commands**: 90%+ coverage (critical for undo/redo)
- **UI**: 60%+ coverage (harder to test, visual components)
- **IO**: 80%+ coverage (data integrity critical)

---

## Contributing

### Development Workflow

1. **Fork** the repository
2. **Clone** your fork
3. **Create** a feature branch: `git checkout -b feature/my-feature`
4. **Write tests** first (TDD approach)
5. **Implement** feature
6. **Run tests**: `dotnet test`
7. **Commit** with descriptive message
8. **Push** to your fork
9. **Submit** pull request

### Code Style

- Follow [C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use meaningful variable names
- Add XML documentation for public APIs
- Keep methods under 50 lines where possible
- One class per file

### Pull Request Checklist

- [ ] All tests passing
- [ ] New tests added for new features
- [ ] XML documentation added for public APIs
- [ ] CHANGELOG.md updated
- [ ] No compiler warnings
- [ ] Code formatted (dotnet format)

### Reporting Issues

Use [GitHub Issues](https://github.com/yourorg/grid-graph/issues) with:

1. **Clear title** describing the issue
2. **Steps to reproduce** the problem
3. **Expected behavior** vs actual behavior
4. **Environment** (OS, .NET version, terminal)
5. **Screenshots** if applicable

---

## Performance Considerations

### Scalability

Current performance characteristics:

- **Optimal**: < 50 nodes, < 100 connections
- **Good**: 50-200 nodes, 100-500 connections
- **Degraded**: > 200 nodes, > 500 connections

### Optimization Tips

1. **Viewport Culling**: Only render visible nodes
2. **Lazy Calculation**: Route connections on-demand
3. **Event Debouncing**: Limit redraw frequency
4. **Minimal Redraws**: Only update changed areas

### Profiling

```bash
# Run with profiling
dotnet run --configuration Release

# Use BenchmarkDotNet for micro-benchmarks
# Add to Plate.GridGraph.Tests:
[MemoryDiagnoser]
public class RenderingBenchmarks
{
    [Benchmark]
    public void RenderNode()
    {
        NodeRenderer.Render(node);
    }
}
```

---

## Resources

- **Terminal.Gui Docs**: https://gui-cs.github.io/Terminal.Gui/
- **ModernSatsuma Docs**: See `../modern-satsuma/` project
- **GraphML Spec**: http://graphml.graphdrawing.org/
- **Clean Architecture**: https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html

---

**Grid-Graph v1.0 Developer Guide** | Happy Coding!
