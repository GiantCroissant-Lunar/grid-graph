# Changelog

All notable changes to Grid-Graph will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Comprehensive documentation (user guide, developer guide)
- Example graph files
- Performance optimizations

## [0.9.0] - 2025-10-15

### Added
- **Phase 9: Algorithm Visualization**
  - Dijkstra shortest path visualization with highlighted paths
  - Breadth-first search (BFS) traversal with spanning tree highlighting
  - Cycle detection using topological sort and strong components
  - Strongly connected components visualization with color coding
  - Algorithm menu dialog (F3 hotkey)
  - Node highlighting support with rounded borders (╭╮╰╯)
  - Interactive node selection for algorithms requiring source/target
  - Clear highlights functionality

### Changed
- Updated GraphView to render highlighted nodes distinctly
- Enhanced PropertyEditorDemo with algorithm menu integration
- Updated help dialog with algorithm shortcuts
- Updated Program.cs to Phase 9

### Technical
- Added `IsHighlighted` property to NodeMetadata
- Created AlgorithmVisualizer class (265 lines)
- Created AlgorithmMenu class (166 lines)
- Added NodeRenderer.RenderHighlighted() method
- Integration with ModernSatsuma algorithms (Dijkstra, Bfs, TopologicalOrder, StrongComponents)

## [0.8.0] - 2025-10-14

### Added
- **Phase 8: Property Editor**
  - Split-screen layout (70% graph, 30% properties)
  - PropertyPanel component with dynamic fields
  - Real-time property editing (name, color, custom properties)
  - Add custom properties dialog
  - F2 hotkey to toggle property panel visibility
  - Property changes immediately reflected in graph view
  - Visual feedback for selected nodes (double borders)

### Changed
- Enhanced GraphView with NodeSelected event
- Updated Program.cs to Phase 8
- Improved help dialog with property editing instructions

### Technical
- Created PropertyPanel class (280 lines)
- Created GraphView class (217 lines)
- Created PropertyEditorDemo class (200 lines)
- Added Terminal.Gui v1.19.0 package
- Resolved namespace conflicts (Key, Size, Point)

## [0.7.0] - 2025-10-14

### Added
- **Phase 7: Serialization**
  - GraphML export/import for graph structure
  - JSON metadata persistence for UI properties
  - Dual-file format (.graphml + .meta.json)
  - Full-fidelity save/load roundtrip
  - Compatible with external tools (yEd, Gephi)
  - GraphSaver and GraphLoader coordination classes
  - Comprehensive serialization tests (11 new tests)

### Technical
- Created DTO classes (NodeMetadataDto, ConnectionMetadataDto, GraphMetadataDto)
- Created GraphMLRepository using ModernSatsuma's IO.GraphMLFormat
- Created MetadataRepository with System.Text.Json
- Fixed JsonElement serialization for custom properties
- All 154 tests passing

## [0.6.0] - 2025-10-14

### Added
- **Phase 6: Keyboard Shortcuts & Commands**
  - KeyboardShortcut system with Action+Modifiers
  - KeyboardShortcutHandler for shortcut registration
  - Command palette (Ctrl+P) for fuzzy search
  - Help dialog (F1) with comprehensive shortcuts
  - Status bar with visual shortcut hints
  - Full keyboard-driven workflow support

### Changed
- Enhanced InteractiveDemo with keyboard integration
- Added KeyboardDemo for testing shortcuts
- Updated help documentation

### Technical
- Created KeyboardShortcut class
- Created KeyboardShortcutHandler class
- Created CommandPalette class
- Added 17 unit tests for keyboard functionality

## [0.5.0] - 2025-10-14

### Added
- **Phase 5: Mouse Interaction**
  - Click to select nodes
  - Drag to move nodes (with live preview)
  - Visual selection feedback (highlighted borders)
  - Mouse position reporting
  - Interactive demo application

### Changed
- Enhanced GraphView with mouse event handling
- Updated node rendering for selection states
- Improved viewport coordinate transformations

### Technical
- Created MouseInteractionHandler class
- Added mouse event tests
- Created InteractiveDemo application

## [0.4.0] - 2025-10-14

### Added
- **Phase 4: Connection Rendering**
  - Manhattan-style connection routing
  - Automatic path calculation between nodes
  - Arrow heads for directed connections
  - Connection-to-buffer rendering
  - Support for both directed arcs and undirected edges
  - ConnectionRenderer and ConnectionRouter classes

### Changed
- Enhanced viewport rendering to include connections
- Updated GraphModel with connection metadata
- Improved Program.cs demo with connections

### Technical
- Created ConnectionRenderer class (156 lines)
- Created ConnectionRouter class (127 lines)
- Added comprehensive connection routing tests

## [0.3.0] - 2025-10-14

### Added
- **Phase 3: Basic Terminal.Gui Integration**
  - Terminal.Gui window with graph view
  - Unicode box-drawing node rendering
  - Viewport system with world/screen coordinates
  - Arrow key panning
  - Multiple node rendering styles (normal, selected, compact)
  - Static console rendering demo

### Changed
- Migrated from console to Terminal.Gui framework
- Enhanced node visual appearance
- Improved demo application structure

### Technical
- Added Terminal.Gui package reference
- Created NodeRenderer class
- Created Viewport class
- Added viewport and rendering tests

## [0.2.0] - 2025-10-14

### Added
- **Phase 2: Command Pattern & Undo/Redo**
  - ICommand interface for all operations
  - CommandExecutor with 50-level undo/redo stack
  - AddNodeCommand
  - DeleteNodeCommand (preserves connections)
  - ConnectNodesCommand
  - MoveNodeCommand
  - Comprehensive command tests (29 tests)

### Changed
- Refactored operations to use command pattern
- Enhanced GraphModel with command support
- Improved test coverage to 70%+

### Technical
- Created Plate.GridGraph.Commands project
- Implemented command infrastructure
- Added command execution tests

## [0.1.0] - 2025-10-14

### Added
- **Phase 1: Core Domain Model**
  - GraphModel wrapper around ModernSatsuma CustomGraph
  - NodeMetadata for UI-specific properties
  - ConnectionMetadata for arc visualization
  - NodeMetadataRepository for metadata management
  - Comprehensive unit tests (58 tests)
  - Domain models: Point, Size, NodeColor, ConnectionStyle

### Technical
- Created Plate.GridGraph.Core project
- Integrated ModernSatsuma graph library
- Implemented core graph operations (add, delete, connect)
- Added repository pattern for metadata

## [0.0.1] - 2025-10-14

### Added
- **Phase 0: Foundation**
  - Project structure and solution setup
  - .NET 8.0 project configuration
  - NuGet package dependencies (Terminal.Gui, ModernSatsuma, xUnit)
  - Build system configuration
  - Documentation (RFC-001, RFC-002, RFC-003)
  - Pre-commit hooks configuration
  - .gitignore for .NET projects

### Technical
- Created 5 projects: Core, Commands, IO, UI, Tests
- Set up xUnit testing framework
- Configured central package management
- Initialized git repository

[Unreleased]: https://github.com/yourorg/grid-graph/compare/v0.9.0...HEAD
[0.9.0]: https://github.com/yourorg/grid-graph/compare/v0.8.0...v0.9.0
[0.8.0]: https://github.com/yourorg/grid-graph/compare/v0.7.0...v0.8.0
[0.7.0]: https://github.com/yourorg/grid-graph/compare/v0.6.0...v0.7.0
[0.6.0]: https://github.com/yourorg/grid-graph/compare/v0.5.0...v0.6.0
[0.5.0]: https://github.com/yourorg/grid-graph/compare/v0.4.0...v0.5.0
[0.4.0]: https://github.com/yourorg/grid-graph/compare/v0.3.0...v0.4.0
[0.3.0]: https://github.com/yourorg/grid-graph/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/yourorg/grid-graph/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/yourorg/grid-graph/compare/v0.0.1...v0.1.0
[0.0.1]: https://github.com/yourorg/grid-graph/releases/tag/v0.0.1
