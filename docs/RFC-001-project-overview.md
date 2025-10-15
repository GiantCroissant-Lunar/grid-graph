# RFC-001: Grid-Graph Project Overview

**Status**: Draft
**Created**: 2025-10-14
**Author**: Plate Framework Team
**Related**: RFC-002 (Architecture), RFC-003 (Roadmap)

---

## Abstract

Grid-Graph is a cross-platform terminal-based node graph editor for .NET, combining Terminal.Gui v2's TUI capabilities with Plate.ModernSatsuma's graph algorithms. This RFC defines the project's goals, scope, and rationale.

---

## 1. Motivation

### 1.1 Problem Statement

Existing node graph editors face several limitations:

1. **Platform Dependency**: Unity's NewGraph requires Unity Editor, limiting use to game development
2. **Remote Access**: GUI editors don't work over SSH or in headless environments
3. **Algorithm Support**: Visual editors lack built-in graph analysis capabilities
4. **Licensing/Dependencies**: Many tools require heavyweight frameworks or commercial licenses

### 1.2 Target Use Cases

Grid-Graph addresses these scenarios:

**Primary Use Cases:**
- Server-side graph configuration editing (SSH access)
- CLI-first development workflows
- Graph algorithm visualization and debugging
- Lightweight graph inspection without full IDE
- Educational tool for graph theory concepts

**Secondary Use Cases:**
- Automation/scripting of graph operations
- CI/CD integration for graph validation
- Portable graph editor for constrained environments
- Runtime graph inspection in production systems

### 1.3 Why Terminal UI?

**Advantages:**
- Works over SSH/terminal multiplexers (tmux, screen)
- Minimal resource requirements (no GPU, low memory)
- Universal accessibility (any OS with .NET runtime)
- Fast startup, no window management
- Keyboard-first interaction model
- Scriptable via stdin/stdout

**Trade-offs Accepted:**
- Lower visual fidelity vs. GUI editors
- Grid-based positioning (character cells)
- Limited color palette
- ASCII/Unicode drawing only

---

## 2. Project Goals

### 2.1 Core Objectives

1. **Functional Node Graph Editor**
   - Create, edit, delete nodes
   - Connect nodes with directed/undirected arcs
   - Move nodes in 2D space (grid-based)
   - Select, copy, paste operations
   - Undo/redo support

2. **Graph Algorithm Integration**
   - Leverage ModernSatsuma's algorithms (Dijkstra, A*, BFS, DFS, etc.)
   - Visualize algorithm execution in real-time
   - Analyze graph properties (connectivity, cycles, paths)
   - Export analysis results

3. **Cross-Platform Compatibility**
   - Windows, macOS, Linux
   - .NET 8.0+ runtime
   - Works in standard terminal emulators
   - SSH-compatible rendering

4. **Persistence & Interoperability**
   - Save/load in GraphML format (ModernSatsuma standard)
   - JSON metadata for UI-specific properties
   - Command-line batch operations
   - Integration with existing graph tools

### 2.2 Non-Goals (Out of Scope)

- **Not a replacement for Unity NewGraph**: Different target audience
- **Not a pixel-perfect GUI**: Terminal limitations accepted
- **Not real-time animation**: Static rendering with manual refresh
- **Not a general-purpose IDE**: Focused on graph editing only

---

## 3. Design Philosophy

### 3.1 Core Principles

**1. Keyboard-First Interaction**
- All operations accessible via keyboard shortcuts
- Mouse support as convenience, not requirement
- Vim-like modal editing considered for power users

**2. Separation of Concerns**
- Graph data (ModernSatsuma) separate from UI metadata
- Core logic independent of Terminal.Gui (testable)
- Pluggable renderers (terminal, export to GraphML, etc.)

**3. Progressive Disclosure**
- Simple graphs easy to create (low learning curve)
- Advanced features available but not mandatory
- Help system integrated (F1 key)

**4. Graceful Degradation**
- Works in minimal terminals (80x24)
- Scales to larger terminals (200x60+)
- Adapts to color support (monochrome → 256 colors)

### 3.2 User Experience Goals

- **Learnability**: New users productive in <10 minutes
- **Efficiency**: Expert users complete common tasks quickly
- **Discoverability**: Features self-evident or documented inline
- **Consistency**: Conventions match other TUI apps (e.g., vim, emacs, nano)

---

## 4. Technical Context

### 4.1 Technology Stack

**Core Dependencies:**
- **.NET 8.0**: Target framework
- **Terminal.Gui v2**: TUI framework (2.0.0+)
- **Plate.ModernSatsuma**: Graph algorithms library
- **System.Text.Json**: Serialization (UI metadata)

**Development Tools:**
- **xUnit**: Unit testing
- **GitVersion**: Semantic versioning
- **pre-commit**: Code quality hooks

### 4.2 Related Projects

**Source Inspiration:**
- **NewGraph** (Unity): UI/UX patterns, attribute-based node system
  - Location: `winged-bean/ref-projects/NewGraph`
  - Used as reference for interaction patterns

**Graph Backend:**
- **Plate.ModernSatsuma**: Algorithmic foundation
  - Location: `personal-work/plate-projects/modern-satsuma`
  - Provides: Node/Arc structures, algorithms, I/O

**Framework Integration:**
- **Plate Framework**: Standard project structure
- **Rule-Ground**: Build/validation rules
- **Hook-Validator**: Pre-commit quality checks

### 4.3 Architecture Overview (High-Level)

```
┌─────────────────────────────────────────────────────┐
│                   Grid-Graph CLI                    │
│                 (Terminal.Gui App)                  │
├─────────────────────────────────────────────────────┤
│  UI Layer          │  Command Layer  │  Serialization│
│  - GraphView       │  - AddNode      │  - GraphML    │
│  - NodeView        │  - DeleteNode   │  - JSON Meta  │
│  - PropertyPanel   │  - ConnectNodes │               │
│  - StatusBar       │  - Undo/Redo    │               │
├─────────────────────────────────────────────────────┤
│              Core Domain Model                      │
│  - GraphModel (wrapper around ModernSatsuma)       │
│  - NodeMetadata (positions, labels, types)         │
│  - ConnectionMetadata (visual properties)          │
├─────────────────────────────────────────────────────┤
│           Plate.ModernSatsuma                       │
│  - CustomGraph (IGraph implementation)             │
│  - Algorithms (Dijkstra, BFS, etc.)                │
│  - I/O (GraphML, Lemon format)                     │
└─────────────────────────────────────────────────────┘
```

---

## 5. Success Criteria

### 5.1 Minimum Viable Product (MVP)

A successful MVP must demonstrate:

1. **Basic Graph Editing**
   - Add 10+ nodes to a graph
   - Connect nodes with directed arcs
   - Move nodes to desired positions
   - Save/load graph to file

2. **Visual Clarity**
   - Nodes clearly distinguishable
   - Connections rendered without overlap (for simple graphs)
   - Selected node visually highlighted

3. **Usability**
   - New user can create simple graph in <5 minutes
   - Help documentation accessible (F1)
   - Common operations have keyboard shortcuts

4. **Stability**
   - No crashes during normal operations
   - Data loss prevention (autosave, unsaved changes warning)

### 5.2 Version 1.0 Goals

Full 1.0 release should include:

- Complete CRUD operations for nodes/arcs
- Undo/redo (10+ levels)
- Copy/paste (within graph and across instances)
- Property editor for node attributes
- Algorithm visualization (at least Dijkstra, BFS)
- Export to GraphML with full fidelity
- Comprehensive keyboard shortcuts
- Context-sensitive help system

---

## 6. Constraints & Assumptions

### 6.1 Technical Constraints

- **Terminal Resolution**: Minimum 80x24, optimal 120x40+
- **Character Set**: Assumes Unicode support for box-drawing
- **Color Support**: Graceful degradation from 256-color to monochrome
- **.NET Runtime**: Requires .NET 8.0 or later installed

### 6.2 Design Constraints

- **Grid-Based Layout**: Nodes snap to character cell grid
- **Orthogonal Connections**: No Bézier curves, only straight/stepped lines
- **Limited Real Estate**: Small graphs (<20 nodes) work best
- **No Nested Views**: Single-level graph only (no sub-graphs)

### 6.3 Assumptions

- **Target Audience**: Developers comfortable with terminal/CLI tools
- **Use Patterns**: Short editing sessions (< 30 minutes typical)
- **Graph Complexity**: Most graphs have < 50 nodes, < 100 connections
- **Deployment**: Standalone CLI tool, not embedded in other applications

---

## 7. Risk Analysis

### 7.1 Technical Risks

| Risk | Probability | Impact | Mitigation |
|------|-------------|--------|------------|
| Terminal.Gui v2 API instability | Medium | High | Pin to stable version, isolate in adapter layer |
| Performance with large graphs | Medium | Medium | Implement viewport culling, lazy rendering |
| Connection routing complexity | High | Medium | Use simple Manhattan routing initially |
| Unicode rendering issues | Low | Medium | Fallback to ASCII box-drawing |

### 7.2 Product Risks

| Risk | Probability | Impact | Mitigation |
|------|-------------|--------|------------|
| UX too clunky vs. GUI editors | High | Medium | User testing, iterate on interaction patterns |
| Limited adoption (niche use case) | Medium | Low | Focus on specific pain points (SSH editing) |
| Feature creep | Medium | Medium | Strict MVP scope, defer advanced features |

---

## 8. Alternatives Considered

### 8.1 GUI Editor (WinForms/WPF/Avalonia)

**Pros**: Better visuals, smoother interactions
**Cons**: Doesn't work over SSH, heavier dependencies
**Decision**: Rejected - doesn't solve remote access problem

### 8.2 Web-Based Editor (Blazor/React)

**Pros**: Cross-platform, rich UI capabilities
**Cons**: Requires web server, not CLI-friendly
**Decision**: Rejected - increases complexity, loses CLI benefits

### 8.3 Extend NewGraph with Export

**Pros**: Leverage existing Unity editor
**Cons**: Still requires Unity, doesn't enable SSH workflows
**Decision**: Rejected - doesn't meet core objectives

### 8.4 Pure CLI (No TUI)

**Pros**: Simplest implementation
**Cons**: No visual feedback, poor UX for graph editing
**Decision**: Rejected - visual representation essential for graphs

---

## 9. Open Questions

1. **Node Type System**: How to define custom node types without Unity attributes?
   - Option A: JSON schema files
   - Option B: Code-based registration (C# classes)
   - Option C: Plugin system (.dll loading)

2. **Algorithm Visualization**: Real-time vs. step-through?
   - Step-through likely better for TUI (redraw on keypress)

3. **Multi-Graph Support**: Single graph per instance or tabs?
   - Start with single graph, add tabs later if needed

4. **Collaboration**: Multi-user editing over network?
   - Out of scope for MVP, revisit in v2.0

---

## 10. Next Steps

1. **RFC-002**: Detailed architecture and component design
2. **RFC-003**: Implementation roadmap and milestones
3. **Prototype**: Proof-of-concept with basic node rendering
4. **User Research**: Interview potential users for feedback

---

## 11. References

- [Terminal.Gui Documentation](https://gui-cs.github.io/Terminal.Gui/)
- [Plate.ModernSatsuma Documentation](../modern-satsuma/README.md)
- [NewGraph Source](../../../yokan-projects/winged-bean/ref-projects/NewGraph/)
- [GraphML Specification](http://graphml.graphdrawing.org/)

---

## Appendix A: Terminology

- **Node**: Vertex in graph theory; visual element representing an entity
- **Arc**: Edge in graph theory; connection between two nodes
- **Port**: Connection point on a node (not in ModernSatsuma, UI concept only)
- **TUI**: Text/Terminal User Interface
- **GraphML**: XML-based graph serialization format

---

## Appendix B: Example Use Case

**Scenario**: Server configuration graph

User manages a distributed system configuration as a node graph:
- Nodes: Services (API, database, cache, etc.)
- Arcs: Dependencies between services
- Properties: Host, port, version, etc.

**Workflow**:
1. SSH into management server
2. Launch `grid-graph edit config.graphml`
3. Add new service node
4. Connect to existing database node
5. Set properties via inspector panel
6. Save and exit
7. CI/CD pipeline validates graph structure
8. Deployment system reads graph to configure services

**Benefits**:
- Edit configuration without leaving terminal
- Visual representation of service dependencies
- Use ModernSatsuma to detect circular dependencies
- Export GraphML for documentation/visualization tools

---

**End of RFC-001**
