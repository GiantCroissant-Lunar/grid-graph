# Grid-Graph User Guide

**Version 1.0** | Terminal-based Node Graph Editor

---

## Table of Contents

1. [Getting Started](#getting-started)
2. [User Interface](#user-interface)
3. [Creating Graphs](#creating-graphs)
4. [Editing Nodes](#editing-nodes)
5. [Editing Connections](#editing-connections)
6. [Using Algorithms](#using-algorithms)
7. [Keyboard Shortcuts](#keyboard-shortcuts)
8. [Saving and Loading](#saving-and-loading)
9. [Tips and Tricks](#tips-and-tricks)

---

## Getting Started

### Installation

```bash
# Clone the repository
git clone https://github.com/yourorg/grid-graph.git
cd grid-graph/dotnet

# Build the project
dotnet build

# Run the application
dotnet run --project Plate.GridGraph.UI
```

### First Launch

When you first launch Grid-Graph, you'll see:
1. A welcome message
2. Instructions to press any key to start
3. The main graph view with a sample graph

The sample graph demonstrates:
- Multiple nodes with different colors
- Connections between nodes
- A selected node (double borders)

---

## User Interface

Grid-Graph uses a split-screen layout:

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
[F3] Algorithms | [F2] Toggle Properties | [F1] Help | [ESC] Clear | [Ctrl+Q] Quit
```

### Components

**Graph View** (Left, 70%)
- Displays nodes and connections
- Supports mouse click and drag
- Arrow keys pan the viewport
- Home key resets to origin

**Property Panel** (Right, 30%)
- Shows selected node properties
- Allows inline editing
- Toggle with F2 key
- Automatically updates graph

**Status Bar** (Bottom)
- Shows available keyboard shortcuts
- Context-sensitive help
- Quick access to common operations

---

## Creating Graphs

### Understanding Node Rendering

Grid-Graph uses Unicode box-drawing characters for visual clarity:

**Normal Node** (single-line borders):
```
┌─────────────┐
│    Name     │
└─────────────┘
```

**Selected Node** (double-line borders):
```
╔═════════════╗
║    Name     ║
╚═════════════╝
```

**Highlighted Node** (rounded borders, from algorithms):
```
╭─────────────╮
│    Name     │
╰─────────────╯
```

### Node Colors

Nodes support multiple color schemes:
- **Default**: Standard appearance
- **Primary**: Blue theme (for entry points)
- **Success**: Green theme (for outputs)
- **Warning**: Yellow theme (for validators)
- **Info**: Cyan theme (for processors)
- **Danger**: Red theme (for error handlers)

Note: Colors are semantic in the terminal and may appear differently based on your terminal theme.

---

## Editing Nodes

### Selecting Nodes

**Mouse**: Click on a node to select it
- Node border changes to double-line (╔══╗)
- Properties panel shows node details
- Click empty space to deselect

**Keyboard**:
- ESC clears current selection
- Future: Tab/Shift+Tab to cycle through nodes

### Editing Properties

When a node is selected, the property panel shows:

1. **Name Field**
   - Text box with current name
   - Type directly to edit
   - Changes appear immediately in graph

2. **Type Display**
   - Read-only
   - Shows the node's type name
   - Set when node is created

3. **Color Picker**
   - Dropdown with color options
   - Select to change node appearance
   - Updates in real-time

4. **Position & Size**
   - Read-only display
   - Shows (X, Y) coordinates
   - Shows Width × Height

5. **Custom Properties**
   - Key-value pairs
   - Edit existing values inline
   - Click "Add Property" to create new

### Adding Custom Properties

1. Click "Add Property" button
2. Enter property name
3. Enter property value
4. Click OK

Custom properties are useful for:
- Data types and constraints
- Configuration settings
- Metadata and tags
- Algorithm parameters

---

## Editing Connections

### Connection Types

**Directed Arcs** (arrows):
```
┌─────┐          ┌─────┐
│  A  │─────────▶│  B  │
└─────┘          └─────┘
```

**Undirected Edges** (no arrows):
```
┌─────┐          ┌─────┐
│  A  │──────────│  B  │
└─────┘          └─────┘
```

### Connection Routing

Grid-Graph uses Manhattan routing:
- Horizontal → Vertical → Horizontal
- Automatically avoids overlaps where possible
- Clean, predictable paths

Example:
```
┌─────┐
│  A  │─────┐
└─────┘     │
            │
            ▼
        ┌─────┐
        │  B  │
        └─────┘
```

---

## Using Algorithms

Press **F3** to open the Algorithm Menu, then select from:

### 1. Shortest Path (Dijkstra)

**What it does**: Finds the shortest path between two nodes

**Steps**:
1. Press F3, select "Shortest Path (Dijkstra)"
2. Select source node from list
3. Select target node from list
4. View highlighted path and distance

**Visual feedback**:
- Path nodes: Highlighted with rounded borders
- Path connections: Highlighted
- Message box shows distance and arc count

**Use cases**:
- Finding optimal routes
- Dependency analysis
- Critical path analysis

### 2. Breadth-First Search (BFS)

**What it does**: Traverses graph level by level from a start node

**Steps**:
1. Press F3, select "Breadth-First Search (BFS)"
2. Select start node
3. View BFS spanning tree

**Visual feedback**:
- All reached nodes: Highlighted
- BFS tree arcs: Highlighted
- Message box shows node and arc count

**Use cases**:
- Reachability analysis
- Exploring graph structure
- Finding connected components

### 3. Detect Cycles

**What it does**: Finds cycles in the graph using topological sort

**Steps**:
1. Press F3, select "Detect Cycles"
2. View results automatically

**Visual feedback**:
- Cyclic nodes: Highlighted
- Message box shows cycle count
- "No cycles" if graph is acyclic

**Use cases**:
- Detecting circular dependencies
- Validating DAGs
- Finding feedback loops

### 4. Strongly Connected Components

**What it does**: Groups nodes into strongly connected components

**Steps**:
1. Press F3, select "Strongly Connected Components"
2. View color-coded components

**Visual feedback**:
- Each component: Different color
- Multi-node components: Highlighted
- Message box shows component count

**Use cases**:
- Analyzing graph structure
- Finding tightly coupled subsystems
- Identifying isolated groups

### 5. Clear Highlights

Removes all algorithm highlighting, returning the graph to normal view.

---

## Keyboard Shortcuts

### Navigation
| Key | Action |
|-----|--------|
| Arrow Keys | Pan viewport in any direction |
| Home | Reset viewport to origin |
| Mouse Drag | Move selected node |

### Selection
| Key | Action |
|-----|--------|
| Mouse Click | Select node |
| ESC | Clear selection |
| Click Empty | Deselect current node |

### Commands
| Key | Action |
|-----|--------|
| F3 | Open Algorithm Menu |
| F2 | Toggle Property Panel |
| F1 | Show Help Dialog |
| Ctrl+Q | Quit Application |

### Future (Not Yet Implemented)
| Key | Action |
|-----|--------|
| Ctrl+Z | Undo last operation |
| Ctrl+Y | Redo last undone operation |
| Ctrl+S | Save graph |
| Ctrl+O | Open graph |
| Ctrl+N | New graph |
| A | Add node |
| D / Del | Delete selected node |
| C | Connect mode |

---

## Saving and Loading

### File Format

Grid-Graph uses a dual-file format for maximum compatibility:

**`.graphml`** - Graph Structure
- Standard GraphML format
- Compatible with yEd, Gephi, Cytoscape
- Contains nodes and connections
- Includes basic node positions

**`.meta.json`** - UI Metadata
- JSON format for UI properties
- Node colors, sizes, custom properties
- Display names and visual settings
- Grid-Graph specific data

### Saving a Graph

```bash
# Future: In-app save dialog (Ctrl+S)
# For now, use API:

var saver = new GraphSaver(graphMLRepo, metadataRepo);
saver.Save(model, "my-graph");
// Creates: my-graph.graphml and my-graph.meta.json
```

### Loading a Graph

```bash
# Future: In-app open dialog (Ctrl+O)
# For now, use API:

var loader = new GraphLoader(graphMLRepo, metadataRepo);
var model = loader.Load("my-graph");
// Loads from both files
```

### Exporting for Other Tools

The `.graphml` file can be opened directly in:
- **yEd**: Automatic layout and visualization
- **Gephi**: Network analysis and visualization
- **Cytoscape**: Biological network analysis
- **Neo4j**: Graph database import

---

## Tips and Tricks

### Efficient Workflow

1. **Use Keyboard for Speed**
   - F1-F3 for common operations
   - Arrow keys for quick panning
   - ESC to quickly clear selection

2. **Property Panel Toggle**
   - Hide with F2 for more graph space
   - Show when editing node details
   - Graph expands to full width when hidden

3. **Algorithm Visualization**
   - Run algorithms to understand structure
   - Clear highlights (F3 → Clear) before running new algorithm
   - Use shortest path to find critical connections

### Terminal Optimization

1. **Font Settings**
   - Use monospace fonts with good Unicode support
   - Recommended: Cascadia Code, Fira Code, JetBrains Mono
   - Ensure font size is readable (12-14pt typical)

2. **Color Scheme**
   - Dark terminals work best
   - High contrast improves readability
   - Node colors adapt to terminal theme

3. **Window Size**
   - Minimum: 80x24 characters
   - Recommended: 120x30 or larger
   - More space = better visualization

### Graph Design

1. **Node Naming**
   - Use descriptive, short names
   - Names truncate if too long (width - 2 chars)
   - Ellipsis (...) indicates truncation

2. **Layout**
   - Spread nodes for clarity
   - Use grid positions (5, 10, 15...)
   - Leave space for connections

3. **Custom Properties**
   - Document node behavior
   - Store configuration
   - Add metadata for algorithms

---

## Troubleshooting

### Display Issues

**Problem**: Box-drawing characters appear as question marks
- **Solution**: Enable Unicode support in terminal
- **Windows**: Use Windows Terminal or modern console
- **macOS/Linux**: Most terminals support Unicode by default

**Problem**: Colors don't match screenshots
- **Solution**: Terminal themes vary; Grid-Graph adapts to your theme

**Problem**: Graph appears too small/large
- **Solution**: Adjust terminal font size
- **Future**: Zoom feature planned

### Performance

**Problem**: Slow rendering with many nodes
- **Solution**: Reduce viewport size or node count
- **Note**: Optimized for ~50 nodes; hundreds may be slow

**Problem**: Mouse lag when dragging
- **Solution**: Terminal.Gui limitation; use smaller graph

### Errors

**Problem**: "No nodes" when running algorithms
- **Solution**: Create or load a graph first

**Problem**: "No path found" in Dijkstra
- **Solution**: Nodes may not be connected; check connections

---

## Next Steps

- **Learn Advanced**: See [Developer Guide](DEVELOPER-GUIDE.md) for API usage
- **Examples**: Check `examples/` directory for sample graphs
- **Report Issues**: [GitHub Issues](https://github.com/yourorg/grid-graph/issues)
- **Request Features**: [GitHub Discussions](https://github.com/yourorg/grid-graph/discussions)

---

**Grid-Graph v1.0 User Guide** | Built with Terminal.Gui and ModernSatsuma
