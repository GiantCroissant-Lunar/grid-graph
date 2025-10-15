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
- **Graph algorithms**: Built-in pathfinding, cycle detection, connectivity analysis
- **Portable format**: Save/load in GraphML format
- **Keyboard-first**: All operations accessible via shortcuts

---

## Project Status

**Current Phase**: Phase 0 - Foundation ✓

| Phase | Status | Description |
|-------|--------|-------------|
| Phase 0 | ✓ Complete | Project setup and infrastructure |
| Phase 1 | 🚧 Next | Core domain model (GraphModel, NodeMetadata) |
| Phase 2 | Planned | Command pattern & undo/redo |
| Phase 3-6 | Planned | Terminal.Gui integration (rendering, interaction) |
| Phase 7 | Planned | Serialization (save/load) |
| Phase 8-9 | Planned | Property editor & algorithm visualization |
| Phase 10 | Planned | Polish & documentation |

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

### Phase 0 Checklist ✓

- [x] Project structure created
- [x] NuGet packages configured
- [x] Build system working
- [x] Hello world application runs
- [x] Documentation (RFCs) complete

### Next: Phase 1 - Core Domain Model

Implement the core graph model:
- `GraphModel` (wrapper around ModernSatsuma)
- `NodeMetadata` (UI-specific properties)
- `NodeMetadataRepository` (in-memory storage)
- Unit tests (80%+ coverage)

See [Phase 1 details](docs/RFC-003-implementation-roadmap.md#phase-1-core-domain-model-week-3) for implementation guide.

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

### v0.1.0 (Current - Phase 0)
- ✓ Project setup and foundation

### v0.2.0 (Phases 1-3)
- Core domain model
- Command pattern & undo/redo
- Basic node rendering

### v0.5.0 (Phases 4-7)
- Connection rendering
- Mouse & keyboard interaction
- Save/load functionality

### v1.0.0 (Phases 8-10)
- Property editor
- Algorithm visualization
- Polish & documentation

See [RFC-001](docs/RFC-001-project-overview.md) for post-1.0 roadmap.

---

## Contact

Grid-Graph is part of the [Plate Framework](https://github.com/yourorg/plate-framework).

- **Issues**: [GitHub Issues](https://github.com/yourorg/grid-graph/issues)
- **Discussions**: [GitHub Discussions](https://github.com/yourorg/grid-graph/discussions)

---

**Built with ❤️ using Terminal.Gui and Plate.ModernSatsuma**
