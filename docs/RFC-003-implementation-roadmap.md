# RFC-003: Grid-Graph Implementation Roadmap

**Status**: Draft
**Created**: 2025-10-14
**Author**: Plate Framework Team
**Related**: RFC-001 (Overview), RFC-002 (Architecture)

---

## Abstract

This RFC defines the implementation plan, milestones, and timeline for Grid-Graph development. It breaks down the project into manageable phases with clear deliverables.

---

## 1. Development Strategy

### 1.1 Approach

**Iterative Vertical Slices**
- Each phase delivers a working, testable increment
- Focus on end-to-end functionality over breadth
- Prioritize core workflows before polish

**Risk-First Development**
- Tackle highest-risk components early (Terminal.Gui integration, rendering)
- Validate assumptions with prototypes
- Defer low-risk features (e.g., themes, advanced shortcuts)

**Continuous Integration**
- Automated builds and tests from day one
- Manual testing after each phase
- User feedback loop (if early adopters available)

### 1.2 Success Metrics

**Phase Completion Criteria:**
- All unit tests passing
- Manual smoke test checklist completed
- Documentation updated
- Demo video/screenshot created

---

## 2. Phase Breakdown

### Phase 0: Foundation (Week 1-2)

**Goal**: Project setup and infrastructure

**Deliverables:**
- [ ] Project structure created (see RFC-002 section 5.1)
- [ ] NuGet packages configured:
  - Terminal.Gui v2 (latest stable)
  - Plate.ModernSatsuma (local or NuGet)
  - xUnit, Moq (testing)
  - System.Text.Json (serialization)
- [ ] Build system integrated (Taskfile or Plate.BuildArcane)
- [ ] Pre-commit hooks configured (Plate.HookValidator)
- [ ] Git repository initialized in `grid-graph/`
- [ ] Basic CI/CD pipeline (GitHub Actions or similar)

**Technical Tasks:**
```bash
# Project creation
cd /Users/apprenticegc/Work/lunar-horse/personal-work/plate-projects/grid-graph/dotnet
dotnet new sln -n Plate.GridGraph

# Core projects
dotnet new classlib -n Plate.GridGraph.Core -f net8.0
dotnet new classlib -n Plate.GridGraph.Commands -f net8.0
dotnet new classlib -n Plate.GridGraph.IO -f net8.0
dotnet new console -n Plate.GridGraph.UI -f net8.0
dotnet new xunit -n Plate.GridGraph.Tests -f net8.0

# Add projects to solution
dotnet sln add **/*.csproj

# Add package references
cd Plate.GridGraph.UI
dotnet add package Terminal.Gui --version 2.0.0-*
dotnet add reference ../Plate.GridGraph.Core
dotnet add reference ../Plate.GridGraph.Commands
dotnet add reference ../Plate.GridGraph.IO

# Add ModernSatsuma reference
cd ../Plate.GridGraph.Core
dotnet add reference ../../modern-satsuma/dotnet/framework/src/Plate.ModernSatsuma
```

**Documentation:**
- [ ] README.md with build instructions
- [ ] CONTRIBUTING.md with development workflow
- [ ] Initial CHANGELOG.md

**Success Criteria:**
- Solution builds without errors
- `dotnet run --project Plate.GridGraph.UI` launches (empty window OK)
- Tests run with `dotnet test`

---

### Phase 1: Core Domain Model (Week 3)

**Goal**: Implement domain layer with ModernSatsuma integration

**Deliverables:**
- [ ] `GraphModel` class wrapping `CustomGraph`
- [ ] `NodeMetadata` and `ConnectionMetadata` classes
- [ ] `NodeMetadataRepository` with in-memory storage
- [ ] Basic graph operations (add/delete nodes, connect nodes)
- [ ] Unit tests for all domain logic (80%+ coverage)

**Key Files:**
- `Core/Models/GraphModel.cs`
- `Core/Models/NodeMetadata.cs`
- `Core/Models/ConnectionMetadata.cs`
- `Core/Repositories/NodeMetadataRepository.cs`
- `Tests/Core/GraphModelTests.cs`

**Implementation Details:**

```csharp
// GraphModel.cs - Core functionality
public class GraphModel
{
    private readonly CustomGraph _graph;
    private readonly NodeMetadataRepository _metadata;

    public NodeMetadata AddNode(string name, Type nodeType, Point position)
    {
        var node = _graph.AddNode();
        var metadata = new NodeMetadata
        {
            GraphNode = node,
            Id = Guid.NewGuid(),
            DisplayName = name,
            TypeName = nodeType.Name,
            NodeType = nodeType,
            Position = position,
            Size = new Size(15, 5) // Default size
        };
        _metadata.Add(metadata);
        return metadata;
    }

    public bool DeleteNode(Node node)
    {
        if (!_graph.HasNode(node)) return false;

        // Delete connected arcs first
        foreach (var arc in _graph.Arcs(node).ToList())
        {
            _graph.DeleteArc(arc);
        }

        _graph.DeleteNode(node);
        _metadata.Remove(node);
        return true;
    }

    public Arc ConnectNodes(Node source, Node target, Directedness direction)
    {
        return _graph.AddArc(source, target, direction);
    }

    // Query methods
    public NodeMetadata? GetMetadata(Node node) => _metadata.Get(node);
    public IEnumerable<NodeMetadata> GetAllNodes() => _metadata.GetAll();
}
```

**Tests:**
```csharp
public class GraphModelTests
{
    [Fact]
    public void AddNode_CreatesNodeWithMetadata()
    {
        var model = new GraphModel();
        var metadata = model.AddNode("TestNode", typeof(string), new Point(10, 10));

        Assert.NotNull(metadata);
        Assert.Equal("TestNode", metadata.DisplayName);
        Assert.Equal(new Point(10, 10), metadata.Position);
    }

    [Fact]
    public void DeleteNode_RemovesNodeAndConnections()
    {
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), new Point(0, 0));
        var node2 = model.AddNode("Node2", typeof(string), new Point(10, 10));
        model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Directed);

        var deleted = model.DeleteNode(node1.GraphNode);

        Assert.True(deleted);
        Assert.Null(model.GetMetadata(node1.GraphNode));
        Assert.Empty(model.Graph.Arcs(node1.GraphNode));
    }
}
```

**Success Criteria:**
- All unit tests passing
- Can create graph with 10 nodes and 10 connections programmatically
- Metadata correctly associated with nodes

---

### Phase 2: Command Pattern & Undo/Redo (Week 4)

**Goal**: Implement command infrastructure for all operations

**Deliverables:**
- [ ] `ICommand` interface and `CommandExecutor`
- [ ] Commands: `AddNodeCommand`, `DeleteNodeCommand`, `ConnectNodesCommand`, `MoveNodeCommand`
- [ ] Undo/redo stack (50 levels)
- [ ] Unit tests for command execution and undo

**Key Files:**
- `Commands/ICommand.cs`
- `Commands/CommandExecutor.cs`
- `Commands/AddNodeCommand.cs`
- `Commands/DeleteNodeCommand.cs`
- `Commands/ConnectNodesCommand.cs`
- `Commands/MoveNodeCommand.cs`
- `Tests/Commands/CommandExecutorTests.cs`

**Implementation Priority:**
1. Command infrastructure (interface, executor)
2. AddNodeCommand (simplest)
3. DeleteNodeCommand (complex: save connections)
4. ConnectNodesCommand
5. MoveNodeCommand
6. Batch operations (optional: macro commands)

**Tests:**
```csharp
public class CommandExecutorTests
{
    [Fact]
    public void Execute_AddsCommandToUndoStack()
    {
        var executor = new CommandExecutor();
        var command = new AddNodeCommand(/*...*/);

        executor.Execute(command);

        Assert.True(executor.CanUndo);
        Assert.False(executor.CanRedo);
    }

    [Fact]
    public void Undo_RevertsLastCommand()
    {
        var model = new GraphModel();
        var executor = new CommandExecutor();
        var command = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);

        executor.Execute(command);
        var nodeCount = model.GetAllNodes().Count();

        executor.Undo();

        Assert.Equal(nodeCount - 1, model.GetAllNodes().Count());
    }

    [Fact]
    public void Redo_ReappliesUndoneCommand()
    {
        var executor = new CommandExecutor();
        var command = new AddNodeCommand(/*...*/);

        executor.Execute(command);
        executor.Undo();
        executor.Redo();

        Assert.True(executor.CanUndo);
        Assert.False(executor.CanRedo);
    }
}
```

**Success Criteria:**
- Can undo/redo all operations
- Undo stack respects 50-level limit
- Redo stack clears on new command execution

---

### Phase 3: Basic Terminal.Gui Integration (Week 5-6)

**Goal**: Display graph in Terminal.Gui window

**Deliverables:**
- [ ] `GraphView` custom view with basic rendering
- [ ] `NodeRenderer` renders static nodes
- [ ] Display 5-10 hardcoded nodes in terminal
- [ ] Keyboard navigation (arrow keys to pan viewport)

**Key Files:**
- `UI/Views/GraphView.cs`
- `UI/Rendering/NodeRenderer.cs`
- `UI/Program.cs`

**Implementation Steps:**

1. **Basic Window Setup**
```csharp
// Program.cs
Application.Init();

var top = Application.Top;
var window = new Window("Grid-Graph")
{
    X = 0, Y = 0,
    Width = Dim.Fill(),
    Height = Dim.Fill()
};

var graphView = new GraphView(model)
{
    X = 0, Y = 0,
    Width = Dim.Fill(),
    Height = Dim.Fill()
};

window.Add(graphView);
top.Add(window);
Application.Run();
```

2. **GraphView Rendering**
```csharp
public class GraphView : View
{
    private readonly GraphModel _model;
    private Point _viewportOffset;

    public override void OnDrawContent(Rect bounds)
    {
        Clear();

        foreach (var node in _model.GetAllNodes())
        {
            var screenPos = WorldToScreen(node.Position);
            if (IsVisible(screenPos, bounds))
            {
                RenderNode(node, screenPos);
            }
        }
    }

    private void RenderNode(NodeMetadata node, Point pos)
    {
        // Draw box
        Driver.AddRune(pos.X, pos.Y, '┌');
        for (int i = 1; i < node.Size.Width - 1; i++)
            Driver.AddRune(pos.X + i, pos.Y, '─');
        Driver.AddRune(pos.X + node.Size.Width - 1, pos.Y, '┐');

        // Draw title
        var title = TruncateString(node.DisplayName, node.Size.Width - 2);
        Driver.AddStr(pos.X + 1, pos.Y + 1, title);

        // Bottom border
        Driver.AddRune(pos.X, pos.Y + node.Size.Height - 1, '└');
        for (int i = 1; i < node.Size.Width - 1; i++)
            Driver.AddRune(pos.X + i, pos.Y + node.Size.Height - 1, '─');
        Driver.AddRune(pos.X + node.Size.Width - 1, pos.Y + node.Size.Height - 1, '┘');
    }
}
```

3. **Keyboard Navigation**
```csharp
public override bool OnKeyDown(KeyEvent keyEvent)
{
    switch (keyEvent.Key)
    {
        case Key.CursorUp:
            _viewportOffset.Y -= 1;
            SetNeedsDisplay();
            return true;
        case Key.CursorDown:
            _viewportOffset.Y += 1;
            SetNeedsDisplay();
            return true;
        case Key.CursorLeft:
            _viewportOffset.X -= 1;
            SetNeedsDisplay();
            return true;
        case Key.CursorRight:
            _viewportOffset.X += 1;
            SetNeedsDisplay();
            return true;
        default:
            return base.OnKeyDown(keyEvent);
    }
}
```

**Success Criteria:**
- Window displays with graph view
- Hardcoded nodes visible in terminal
- Arrow keys pan viewport smoothly
- Unicode box-drawing renders correctly

---

### Phase 4: Connection Rendering (Week 7)

**Goal**: Render arcs between nodes

**Deliverables:**
- [ ] `ConnectionRenderer` with Manhattan routing
- [ ] Render directed arcs with arrow heads
- [ ] Render undirected edges
- [ ] Handle overlapping connections gracefully

**Key Files:**
- `UI/Rendering/ConnectionRenderer.cs`

**Implementation:**
```csharp
public class ConnectionRenderer
{
    public void Render(Arc arc, IArcLookup graph,
                      NodeMetadata source, NodeMetadata target)
    {
        var start = GetConnectionPoint(source, target);
        var end = GetConnectionPoint(target, source);

        // Manhattan routing: horizontal -> vertical -> horizontal
        int midX = start.X + (end.X - start.X) / 2;

        DrawHorizontalLine(start.X, midX, start.Y);
        DrawVerticalLine(midX, start.Y, end.Y);
        DrawHorizontalLine(midX, end.X, end.Y);

        // Arrow head for directed arcs
        if (!graph.IsEdge(arc))
        {
            DrawArrowHead(end, GetDirection(midX, end));
        }
    }

    private void DrawHorizontalLine(int x1, int x2, int y)
    {
        int start = Math.Min(x1, x2);
        int end = Math.Max(x1, x2);
        for (int x = start; x <= end; x++)
            Driver.AddRune(x, y, '─');
    }

    private void DrawVerticalLine(int x, int y1, int y2)
    {
        int start = Math.Min(y1, y2);
        int end = Math.Max(y1, y2);
        for (int y = start; y <= end; y++)
            Driver.AddRune(x, y, '│');
    }
}
```

**Success Criteria:**
- Connections render between all nodes
- Directed arcs have visible arrow heads (▶ ▼ ◀ ▲)
- No crashes with overlapping connections
- Connections follow nodes when viewport pans

---

### Phase 5: Mouse Interaction (Week 8)

**Goal**: Enable mouse-based editing

**Deliverables:**
- [ ] Click to select node
- [ ] Drag to move node
- [ ] Context menu on right-click
- [ ] Visual feedback for selection/hover

**Key Features:**

1. **Click Selection**
```csharp
public override bool OnMouseEvent(MouseEvent me)
{
    if (me.Flags.HasFlag(MouseFlags.Button1Clicked))
    {
        var worldPos = ScreenToWorld(new Point(me.X, me.Y));
        var clickedNode = FindNodeAt(worldPos);

        if (clickedNode != null)
        {
            _selectedNode?.IsSelected = false;
            clickedNode.IsSelected = true;
            _selectedNode = clickedNode;
            SetNeedsDisplay();
            return true;
        }
    }

    return base.OnMouseEvent(me);
}
```

2. **Drag to Move**
```csharp
private Point? _dragStart;
private NodeMetadata? _draggedNode;

public override bool OnMouseEvent(MouseEvent me)
{
    if (me.Flags.HasFlag(MouseFlags.Button1Pressed))
    {
        _dragStart = new Point(me.X, me.Y);
        _draggedNode = FindNodeAt(ScreenToWorld(_dragStart.Value));
        return true;
    }

    if (me.Flags.HasFlag(MouseFlags.ReportMousePosition) && _draggedNode != null)
    {
        var delta = new Point(me.X - _dragStart!.Value.X, me.Y - _dragStart.Value.Y);
        var command = new MoveNodeCommand(_draggedNode,
            new Point(_draggedNode.Position.X + delta.X, _draggedNode.Position.Y + delta.Y));
        _commandExecutor.Execute(command);

        _dragStart = new Point(me.X, me.Y);
        SetNeedsDisplay();
        return true;
    }

    if (me.Flags.HasFlag(MouseFlags.Button1Released))
    {
        _dragStart = null;
        _draggedNode = null;
        return true;
    }

    return base.OnMouseEvent(me);
}
```

3. **Context Menu**
```csharp
if (me.Flags.HasFlag(MouseFlags.Button3Clicked))
{
    var menu = new ContextMenu(me.X, me.Y, new MenuBarItem(new MenuItem[]
    {
        new MenuItem("Add Node", "", () => ShowAddNodeDialog()),
        new MenuItem("Delete Node", "", () => DeleteSelectedNode()),
        new MenuItem("Properties", "", () => ShowPropertiesPanel())
    }));

    menu.Show();
    return true;
}
```

**Success Criteria:**
- Click selects node (double border)
- Drag moves node smoothly
- Right-click shows context menu
- Hover changes cursor (if supported)

---

### Phase 6: Keyboard Shortcuts & Commands (Week 9)

**Goal**: Full keyboard-driven workflow

**Deliverables:**
- [ ] Keyboard shortcuts for all operations
- [ ] Command palette (Ctrl+P style)
- [ ] Status bar showing current mode/shortcuts
- [ ] Help dialog (F1)

**Shortcuts:**
```
# Navigation
Arrow Keys      Pan viewport
Home            Reset viewport to origin
Ctrl+F          Find node by name

# Editing
A               Add node (dialog)
D / Delete      Delete selected node(s)
C               Connect mode (click source, then target)
E               Edit node properties

# Clipboard
Ctrl+C          Copy selected nodes
Ctrl+X          Cut selected nodes
Ctrl+V          Paste nodes

# Undo/Redo
Ctrl+Z          Undo
Ctrl+Y / Ctrl+Shift+Z   Redo

# File Operations
Ctrl+S          Save graph
Ctrl+O          Open graph
Ctrl+N          New graph

# View
Ctrl++          Zoom in (if implemented)
Ctrl+-          Zoom out
Ctrl+0          Reset zoom

# Help
F1              Show help
Ctrl+?          Command palette
```

**Command Palette:**
```csharp
public class CommandPalette : Dialog
{
    private ListView _commands;
    private TextField _searchField;

    public CommandPalette()
    {
        Title = "Command Palette";

        _searchField = new TextField
        {
            X = 1, Y = 1,
            Width = Dim.Fill(1)
        };

        _commands = new ListView(GetCommands())
        {
            X = 1, Y = 3,
            Width = Dim.Fill(1),
            Height = Dim.Fill(1)
        };

        _searchField.TextChanged += (e) =>
        {
            var filtered = GetCommands()
                .Where(c => c.Contains(e.ToString(), StringComparison.OrdinalIgnoreCase))
                .ToList();
            _commands.SetSource(filtered);
        };

        Add(_searchField, _commands);
    }

    private List<string> GetCommands() => new()
    {
        "Add Node",
        "Delete Node",
        "Connect Nodes",
        "Find Shortest Path",
        "Detect Cycles",
        "Export to GraphML",
        // ... etc
    };
}
```

**Success Criteria:**
- All operations accessible via keyboard
- Command palette searchable
- Help dialog comprehensive
- Status bar updates with context

---

### Phase 7: Serialization (Week 10)

**Goal**: Save and load graphs

**Deliverables:**
- [ ] GraphML export via ModernSatsuma
- [ ] JSON metadata persistence
- [ ] Load graph with full fidelity
- [ ] Autosave on interval
- [ ] Unsaved changes warning

**Key Files:**
- `IO/GraphMLRepository.cs`
- `IO/MetadataRepository.cs`
- `IO/DTOs/NodeMetadataDto.cs`

**Save Operation:**
```csharp
public class GraphSaver
{
    public void Save(GraphModel model, string basePath)
    {
        var graphmlPath = Path.ChangeExtension(basePath, ".graphml");
        var metaPath = Path.ChangeExtension(basePath, ".meta.json");

        // Save graph structure
        _graphMLRepo.Save(model.Graph, graphmlPath);

        // Save metadata
        _metadataRepo.Save(model.GetAllNodes(), metaPath);
    }
}
```

**Load Operation:**
```csharp
public class GraphLoader
{
    public GraphModel Load(string basePath)
    {
        var graphmlPath = Path.ChangeExtension(basePath, ".graphml");
        var metaPath = Path.ChangeExtension(basePath, ".meta.json");

        // Load graph structure
        var (graph, idMap) = _graphMLRepo.Load(graphmlPath);

        // Load metadata
        var metadataList = _metadataRepo.Load(metaPath);

        // Reconstruct model
        var model = new GraphModel(graph);
        foreach (var meta in metadataList)
        {
            var node = idMap[meta.Id.ToString()];
            model.SetMetadata(node, meta);
        }

        return model;
    }
}
```

**Success Criteria:**
- Save/load roundtrip preserves all data
- GraphML readable by other tools (yEd, Gephi)
- Autosave every 5 minutes (configurable)
- Ctrl+S prompts for filename if new graph

---

### Phase 8: Property Editor (Week 11)

**Goal**: Edit node properties in side panel

**Deliverables:**
- [ ] `PropertyPanel` view with dynamic fields
- [ ] Edit node name, type, custom properties
- [ ] Split-screen layout (graph + properties)
- [ ] Property changes reflected immediately

**UI Layout:**
```
┌─────────────────────────────────────┬───────────────────┐
│  Graph View (70%)                   │ Properties (30%)  │
│                                     │                   │
│  ┌─────────┐                        │ Node: StartNode   │
│  │ Start   │                        │ Type: EntryPoint  │
│  └────┬────┘                        │                   │
│       │                             │ Name: [________]  │
│       ▼                             │ Color: [Default▼] │
│  ┌─────────┐                        │                   │
│  │ Process │                        │ Custom Properties:│
│  └─────────┘                        │ - Timeout: [30]   │
│                                     │ - Enabled: [✓]    │
└─────────────────────────────────────┴───────────────────┘
```

**Implementation:**
```csharp
public class PropertyPanel : FrameView
{
    private GraphModel _model;
    private NodeMetadata? _currentNode;

    public PropertyPanel(GraphModel model)
    {
        _model = model;
        Title = "Properties";
    }

    public void ShowNode(NodeMetadata node)
    {
        _currentNode = node;

        RemoveAll(); // Clear existing controls

        // Name field
        var nameLabel = new Label("Name:") { X = 1, Y = 1 };
        var nameField = new TextField(node.DisplayName)
        {
            X = 1, Y = 2,
            Width = Dim.Fill(1)
        };
        nameField.TextChanged += (e) => node.DisplayName = e.ToString();

        // Type label
        var typeLabel = new Label($"Type: {node.TypeName}") { X = 1, Y = 4 };

        // Color picker
        var colorLabel = new Label("Color:") { X = 1, Y = 6 };
        var colorCombo = new ComboBox()
        {
            X = 1, Y = 7,
            Width = 15,
            Height = 5,
            Source = Enum.GetNames<NodeColor>()
        };

        Add(nameLabel, nameField, typeLabel, colorLabel, colorCombo);

        // Dynamic properties
        int yOffset = 9;
        foreach (var (key, value) in node.Properties)
        {
            var propLabel = new Label($"{key}:") { X = 1, Y = yOffset };
            var propField = new TextField(value?.ToString() ?? "")
            {
                X = 1, Y = yOffset + 1,
                Width = Dim.Fill(1)
            };
            Add(propLabel, propField);
            yOffset += 3;
        }
    }
}
```

**Success Criteria:**
- Properties update in real-time
- Panel shows/hides with F2 key
- Custom properties editable
- Changes reflected in graph view

---

### Phase 9: Algorithm Visualization (Week 12-13)

**Goal**: Visualize ModernSatsuma algorithms

**Deliverables:**
- [ ] Algorithm menu with common operations
- [ ] Dijkstra shortest path with highlighting
- [ ] BFS/DFS traversal animation
- [ ] Cycle detection with result overlay
- [ ] Export algorithm results to text

**Algorithms to Implement:**

1. **Shortest Path (Dijkstra)**
   - User selects source and target nodes
   - Path highlighted in different color
   - Distance shown in status bar

2. **Breadth-First Search**
   - User selects start node
   - Step-through mode (press key to advance)
   - Current frontier highlighted

3. **Cycle Detection**
   - Runs automatically
   - Cycles highlighted if found
   - Warning icon on cyclic nodes

4. **Strongly Connected Components**
   - Groups nodes by component
   - Assign colors to components
   - Show component count in status

**Implementation:**
```csharp
public class AlgorithmVisualizer
{
    public void VisualizeShortestPath(GraphModel model, Node source, Node target)
    {
        var dijkstra = new Dijkstra(model.Graph, arc => 1.0, DijkstraMode.Sum);
        dijkstra.AddSource(source);
        dijkstra.RunUntilFixed();

        if (!dijkstra.Reached(target))
        {
            MessageBox.Query("No Path", "No path found between nodes.", "OK");
            return;
        }

        var path = dijkstra.GetPath(target).ToList();
        var distance = dijkstra.GetDistance(target);

        // Highlight path
        foreach (var arc in path)
        {
            // Mark arc as highlighted in metadata
            // Will render in different color
        }

        MessageBox.Query("Path Found", $"Distance: {distance}\nArcs: {path.Count}", "OK");
    }
}
```

**Success Criteria:**
- At least 3 algorithms implemented
- Visual feedback during execution
- Results exportable to text file
- No performance issues on 50-node graphs

---

### Phase 10: Polish & Documentation (Week 14-15)

**Goal**: Production-ready release

**Deliverables:**
- [ ] User documentation (manual)
- [ ] Developer documentation (API)
- [ ] Tutorial video / animated GIF
- [ ] Example graphs (samples/)
- [ ] Performance optimization
- [ ] Bug fixes from user testing
- [ ] Installer / release packages

**Documentation Structure:**
```
docs/
├── user-guide/
│   ├── 01-getting-started.md
│   ├── 02-creating-graphs.md
│   ├── 03-editing-nodes.md
│   ├── 04-algorithms.md
│   └── 05-keyboard-shortcuts.md
├── developer-guide/
│   ├── architecture.md
│   ├── extending.md
│   └── api-reference.md
├── examples/
│   ├── simple-graph.graphml
│   ├── dependency-tree.graphml
│   └── state-machine.graphml
└── media/
    ├── screenshot-01.png
    ├── demo.gif
    └── tutorial.mp4
```

**Performance Optimizations:**
- Viewport culling (only render visible elements)
- Lazy connection routing (compute on-demand)
- Caching node visuals (if unchanged)
- Debouncing keyboard input (pan viewport)

**Release Checklist:**
- [ ] All tests passing (green build)
- [ ] No memory leaks (profiled)
- [ ] Cross-platform testing (Win/Mac/Linux)
- [ ] Documentation complete
- [ ] Versioning tagged (GitVersion)
- [ ] NuGet package published (if library)
- [ ] Homebrew formula (macOS)
- [ ] Chocolatey package (Windows)

---

## 3. Timeline Summary

| Phase | Duration | Cumulative | Deliverable |
|-------|----------|------------|-------------|
| 0: Foundation | 2 weeks | Week 2 | Project setup, builds |
| 1: Domain Model | 1 week | Week 3 | Core graph logic |
| 2: Commands | 1 week | Week 4 | Undo/redo working |
| 3: Basic UI | 2 weeks | Week 6 | Nodes render in TUI |
| 4: Connections | 1 week | Week 7 | Arcs visible |
| 5: Mouse | 1 week | Week 8 | Interactive editing |
| 6: Keyboard | 1 week | Week 9 | Full keyboard control |
| 7: Serialization | 1 week | Week 10 | Save/load working |
| 8: Properties | 1 week | Week 11 | Property editor |
| 9: Algorithms | 2 weeks | Week 13 | Algorithm viz |
| 10: Polish | 2 weeks | Week 15 | v1.0 release |

**Total: ~15 weeks (3.5 months)**

---

## 4. Resource Requirements

### 4.1 Personnel

**Primary Developer**: 1 full-time equivalent
- Responsibilities: Implementation, testing, documentation
- Skills: C#, .NET, Terminal.Gui, graph algorithms

**Optional Support**:
- UX Reviewer (part-time): User testing feedback
- Technical Writer (1 week): Documentation editing

### 4.2 Infrastructure

- **Development Machine**: Any OS with .NET 8.0+
- **CI/CD**: GitHub Actions (free tier sufficient)
- **Version Control**: Git repository in `grid-graph/`
- **Issue Tracking**: GitHub Issues or similar

### 4.3 Budget

**Software Licenses**: $0 (all open-source)
**Cloud Services**: $0 (local development + free CI)
**Hardware**: Existing development machines

**Total Cost**: Minimal (developer time only)

---

## 5. Risk Mitigation

### 5.1 Technical Risks

| Risk | Mitigation | Contingency |
|------|-----------|-------------|
| Terminal.Gui v2 API instability | Pin to stable version, create adapter layer | Fork Terminal.Gui if needed |
| Performance issues | Profile early, optimize incrementally | Reduce feature scope (simpler rendering) |
| Connection routing complexity | Start with simple L-routing | Use external routing library (OGDF) |
| Cross-platform rendering bugs | Test on all OS early | Document platform-specific workarounds |

### 5.2 Schedule Risks

| Risk | Mitigation | Contingency |
|------|-----------|-------------|
| Phase overruns | Weekly progress reviews, cut scope aggressively | Defer Phases 9-10 to v1.1 |
| Blocked dependencies | Parallel work on independent phases | Stub external dependencies |
| Developer availability | Modular design allows context switching | Extend timeline by 20% |

---

## 6. Post-1.0 Roadmap (Future)

### Version 1.1 (Enhancements)
- Tabbed interface (multiple graphs)
- Themes (color schemes)
- Grid snapping options
- More algorithms (A*, network flow)

### Version 1.2 (Advanced Features)
- Plugin system (load custom node types from DLLs)
- Scripting support (C# scripts for automation)
- Graph diff/merge (for version control)

### Version 2.0 (Major Overhaul)
- Nested graphs (sub-graphs)
- Real-time collaboration (multi-user)
- Web interface (Blazor WebAssembly)
- Import from NewGraph (Unity) format

---

## 7. Success Metrics

### 7.1 MVP Metrics (Post-Phase 7)

- **Functionality**: Can create, edit, save/load graphs with 20+ nodes
- **Performance**: <100ms rendering time for 50-node graph
- **Stability**: Zero crashes in 1-hour editing session
- **Usability**: New user creates simple graph in <10 minutes

### 7.2 v1.0 Metrics (Post-Phase 10)

- **Feature Completeness**: All RFC-001 MVP goals met
- **Code Quality**: 70%+ test coverage, zero critical bugs
- **Documentation**: User guide + API docs complete
- **Adoption**: 10+ users testing (if early access)

---

## 8. Next Steps

**Immediate Actions:**
1. Approve RFC-001, RFC-002, RFC-003
2. Initialize project structure (Phase 0)
3. Set up GitHub repository and CI
4. Begin Phase 1 implementation

**Weekly Cadence:**
- Monday: Review previous week, plan current week
- Wednesday: Mid-week checkpoint
- Friday: Phase completion review, demo (if applicable)

---

## Appendix A: Phase Checklists

### Phase 1 Checklist
- [ ] `GraphModel.cs` implemented
- [ ] `NodeMetadata.cs` implemented
- [ ] `NodeMetadataRepository.cs` implemented
- [ ] Unit tests: AddNode, DeleteNode, ConnectNodes
- [ ] Unit tests: 80%+ coverage on Core project
- [ ] Manual test: Create 10-node graph programmatically

### Phase 2 Checklist
- [ ] `ICommand.cs` interface defined
- [ ] `CommandExecutor.cs` with undo/redo stack
- [ ] `AddNodeCommand.cs` with tests
- [ ] `DeleteNodeCommand.cs` with tests (save connections)
- [ ] `ConnectNodesCommand.cs` with tests
- [ ] `MoveNodeCommand.cs` with tests
- [ ] Integration test: 10 operations with undo/redo

### Phase 3 Checklist
- [ ] `GraphView.cs` renders hardcoded nodes
- [ ] `NodeRenderer.cs` draws box with Unicode
- [ ] Terminal.Gui window launches
- [ ] Arrow keys pan viewport
- [ ] No rendering artifacts

### Phase 4 Checklist
- [ ] `ConnectionRenderer.cs` implemented
- [ ] Manhattan routing works
- [ ] Arrow heads on directed arcs
- [ ] Connections follow viewport pan

### Phase 5 Checklist
- [ ] Click selects node
- [ ] Drag moves node
- [ ] Right-click context menu
- [ ] Selected node visual feedback (double border)

### Phase 6 Checklist
- [ ] Keyboard shortcuts documented
- [ ] Command palette (Ctrl+P)
- [ ] Help dialog (F1)
- [ ] Status bar shows shortcuts

### Phase 7 Checklist
- [ ] Save to GraphML + JSON
- [ ] Load from GraphML + JSON
- [ ] Roundtrip test (save/load preserves data)
- [ ] Autosave every 5 minutes
- [ ] Unsaved changes warning on exit

### Phase 8 Checklist
- [ ] PropertyPanel renders
- [ ] Split-screen layout (70/30)
- [ ] Edit node name
- [ ] Edit custom properties

### Phase 9 Checklist
- [ ] Dijkstra shortest path
- [ ] BFS traversal
- [ ] Cycle detection
- [ ] Results exportable

### Phase 10 Checklist
- [ ] User guide written
- [ ] Developer docs written
- [ ] Tutorial video created
- [ ] Example graphs provided
- [ ] Performance profiled
- [ ] Release packages created

---

**End of RFC-003**
