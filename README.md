# Grid-Graph

**A cross-platform terminal-based node graph editor for .NET**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-TBD-blue)]()

---

## Overview

Grid-Graph is a terminal user interface (TUI) application for creating, editing, and analyzing node graphs. Built with Terminal.Gui v2 and Plate.ModernSatsuma, it provides a keyboard-first editing experience that works over SSH and in any terminal emulator.

### Key Features

- **Cross-platform**: Works on Windows, macOS, and Linux
- **Terminal-based**: No GUI required, works over SSH
- **Interactive editing**: Mouse and keyboard support with undo/redo
- **Graph algorithms**: Dijkstra shortest path, BFS, cycle detection, strongly connected components
- **Property editor**: Split-screen layout with dynamic property editing
- **Portable format**: Save/load in GraphML + JSON metadata
- **Keyboard-first**: All operations accessible via shortcuts (F1-F3, arrow keys, etc.)
- **Visual feedback**: Multiple node styles (normal, selected, highlighted)

---

## Project Status

**Current Phase**: Phase 10 - Polish & Documentation 🚧

| Phase | Status | Description |
|-------|--------|-------------|
| Phase 0 | ✓ Complete | Project setup and infrastructure |
| Phase 1 | ✓ Complete | Core domain model (GraphModel, NodeMetadata) |
| Phase 2 | ✓ Complete | Command pattern & undo/redo |
| Phase 3 | ✓ Complete | Terminal.Gui integration (basic rendering) |
| Phase 4 | ✓ Complete | Connection rendering with routing |
| Phase 5 | ✓ Complete | Mouse interaction (click, drag, context menu) |
| Phase 6 | ✓ Complete | Keyboard shortcuts & command palette |
| Phase 7 | ✓ Complete | Serialization (GraphML + JSON metadata) |
| Phase 8 | ✓ Complete | Property editor (split-screen layout) |
| Phase 9 | ✓ Complete | Algorithm visualization (Dijkstra, BFS, cycles, SCC) |
| Phase 10 | 🚧 Current | Polish & documentation |

See [RFC-003: Implementation Roadmap](docs/RFC-003-implementation-roadmap.md) for details.

---

## Quick Start

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or later
- Terminal with Unicode support (for box-drawing characters)

### Build

```bash
cd dotnet
dotnet build
```

### Run

```bash
cd dotnet
dotnet run --project Plate.GridGraph.UI
```

### Test

```bash
cd dotnet
dotnet test
```

---

## Project Structure

```
grid-graph/
├── dotnet/                             # .NET solution
│   ├── Plate.GridGraph.sln            # Solution file
│   ├── Plate.GridGraph.Core/          # Domain layer
│   ├── Plate.GridGraph.Commands/      # Application layer
│   ├── Plate.GridGraph.IO/            # Infrastructure layer
│   ├── Plate.GridGraph.UI/            # Presentation layer
│   └── Plate.GridGraph.Tests/         # Unit tests
├── docs/                               # Documentation
│   ├── README.md                       # Documentation index
│   ├── RFC-001-project-overview.md    # Project goals & rationale
│   ├── RFC-002-architecture.md        # Technical design
│   └── RFC-003-implementation-roadmap.md  # Development plan
└── README.md                           # This file
```

---

## Architecture

Grid-Graph follows clean architecture principles:

```
┌─────────────────────────────────────────────────────┐
│         Presentation (Terminal.Gui UI)              │
├─────────────────────────────────────────────────────┤
│         Application (Commands, Undo/Redo)           │
├─────────────────────────────────────────────────────┤
│         Domain (GraphModel, NodeMetadata)           │
├─────────────────────────────────────────────────────┤
│         Infrastructure (Serialization, I/O)         │
└─────────────────────────────────────────────────────┘
             ↓
    Plate.ModernSatsuma (Graph algorithms)
```

See [RFC-002: Architecture](docs/RFC-002-architecture.md) for detailed design.

---

## Technology Stack

**Core Dependencies:**
- **.NET 8.0**: Target framework
- **Terminal.Gui v2**: TUI framework
- **Plate.ModernSatsuma**: Graph algorithms library
- **xUnit**: Unit testing

**Related Projects:**
- [NewGraph](https://github.com/Gentlymad-Studios/NewGraph) - UI/UX inspiration (Unity)
- [Plate.ModernSatsuma](../modern-satsuma/) - Graph backend

---

## Development

### All Phases Complete ✓

**Phase 1-9 Features:**
- ✓ GraphModel with ModernSatsuma integration (154 tests passing)
- ✓ Command pattern with undo/redo (50-level stack)
- ✓ Terminal.Gui rendering with Unicode box-drawing
- ✓ Connection routing (Manhattan style with arrows)
- ✓ Mouse interaction (click, drag, selection)
- ✓ Keyboard shortcuts and command palette
- ✓ GraphML + JSON serialization
- ✓ Split-screen property editor
- ✓ Algorithm visualization (4 algorithms)

### Current: Phase 10 - Polish & Documentation

Finalizing for v1.0 release:
- Documentation (user guide, API docs)
- Example graphs
- Performance optimization
- Release preparation

See [Phase 10 details](docs/RFC-003-implementation-roadmap.md#phase-10-polish--documentation-week-14-15) for checklist.

---

## Documentation

- **[Documentation Index](docs/README.md)** - Start here
- **[RFC-001: Project Overview](docs/RFC-001-project-overview.md)** - Goals and rationale
- **[RFC-002: Architecture](docs/RFC-002-architecture.md)** - Technical design
- **[RFC-003: Roadmap](docs/RFC-003-implementation-roadmap.md)** - Development plan

---

## Contributing

Grid-Graph is part of the Plate Framework project. Contributions are welcome!

1. Read the [RFCs](docs/README.md) to understand the architecture
2. Check the current phase in [RFC-003](docs/RFC-003-implementation-roadmap.md)
3. Pick a task from the phase checklist
4. Write tests first (TDD approach)
5. Submit a pull request

---

## Use Cases

**Target Scenarios:**
- Server-side graph configuration editing (SSH access)
- CLI-first development workflows
- Graph algorithm visualization and debugging
- Lightweight graph inspection without full IDE
- Educational tool for graph theory

**Example: Service Dependency Graph**
```
┌────────────┐         ┌────────────┐
│ API Server │────────▶│  Database  │
└────────────┘         └────────────┘
      │
      ▼
┌────────────┐
│   Cache    │
└────────────┘
```

Manage service dependencies, detect cycles, find critical paths, export for documentation.

---

## License

[To be determined]

Based on:
- **Plate.ModernSatsuma**: zlib/libpng License
- **Terminal.Gui**: MIT License

---

## Roadmap

### v1.0.0 (Current - Phase 10) 🚧
- ✓ All core features implemented (Phases 0-9)
- 🚧 Documentation and polish (Phase 10)
- 154 tests passing
- Ready for initial release

### v1.1.0 (Future)
- Tabbed interface (multiple graphs)
- Themes (color schemes)
- Grid snapping options
- More algorithms (A*, network flow)

### v1.2.0 (Future)
- Plugin system (custom node types)
- Scripting support (C# scripts)
- Graph diff/merge

### v2.0.0 (Future)
- Nested graphs (sub-graphs)
- Real-time collaboration
- Web interface (Blazor)

See [RFC-001](docs/RFC-001-project-overview.md) for detailed post-1.0 roadmap.

---

## Contact

Grid-Graph is part of the [Plate Framework](https://github.com/yourorg/plate-framework).

- **Issues**: [GitHub Issues](https://github.com/yourorg/grid-graph/issues)
- **Discussions**: [GitHub Discussions](https://github.com/yourorg/grid-graph/discussions)

---

**Built with ❤️ using Terminal.Gui and Plate.ModernSatsuma**
