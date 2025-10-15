# Grid-Graph Documentation

**Project**: Plate.GridGraph
**Version**: 0.1.0 (Pre-release)
**Last Updated**: 2025-10-14

---

## Overview

Grid-Graph is a cross-platform terminal-based node graph editor for .NET, combining Terminal.Gui v2's TUI capabilities with Plate.ModernSatsuma's graph algorithms.

This documentation directory contains the project's RFC (Request for Comments) documents that define the architecture, design, and implementation plan.

---

## RFC Documents

### Core RFCs

| RFC | Title | Status | Description |
|-----|-------|--------|-------------|
| [RFC-001](./RFC-001-project-overview.md) | Project Overview | Draft | Project goals, motivation, use cases, and design philosophy |
| [RFC-002](./RFC-002-architecture.md) | Architecture & Design | Draft | System architecture, component design, and implementation patterns |
| [RFC-003](./RFC-003-implementation-roadmap.md) | Implementation Roadmap | Draft | Development phases, timeline, and deliverables |

---

## Quick Navigation

### For New Contributors

1. **Start Here**: [RFC-001: Project Overview](./RFC-001-project-overview.md)
   - Understand what Grid-Graph is and why it exists
   - Learn about target use cases
   - Review design philosophy

2. **Architecture**: [RFC-002: Architecture](./RFC-002-architecture.md)
   - System architecture and layering
   - Core component design
   - Integration with Terminal.Gui and ModernSatsuma

3. **Implementation**: [RFC-003: Roadmap](./RFC-003-implementation-roadmap.md)
   - Development phases (0-10)
   - Timeline and milestones
   - Task checklists

### For Users (Future)

Once the project is implemented, user documentation will be added:
- Getting Started Guide
- User Manual
- Keyboard Shortcuts Reference
- Algorithm Visualization Guide

### For Developers (Future)

Developer documentation will include:
- API Reference
- Extending Grid-Graph (Plugins)
- Contributing Guide
- Architecture Deep Dive

---

## Project Context

### Technology Stack

**Core Dependencies:**
- **.NET 8.0**: Target framework
- **Terminal.Gui v2**: TUI framework for rendering and interaction
- **Plate.ModernSatsuma**: Graph algorithms and data structures

**Related Projects:**
- **NewGraph** (Unity): UI/UX inspiration
  - Location: `../../../yokan-projects/winged-bean/ref-projects/NewGraph`
- **Plate.ModernSatsuma**: Graph backend
  - Location: `../../modern-satsuma`

### Project Status

**Current Phase**: RFC Design (Pre-implementation)
- RFCs drafted and under review
- Project structure initialized
- Ready to begin Phase 0 (Foundation)

**Next Steps**:
1. Review and approve RFCs
2. Initialize project code structure
3. Begin Phase 0 implementation (see RFC-003)

---

## RFC Process

### RFC Lifecycle

1. **Draft**: Initial proposal, open for discussion
2. **Review**: Team review and feedback
3. **Approved**: RFC accepted, implementation can begin
4. **Implemented**: Features described in RFC completed
5. **Superseded**: Replaced by newer RFC (if applicable)

### Current RFC Status

| RFC | Status | Approver | Date |
|-----|--------|----------|------|
| RFC-001 | Draft | Pending | - |
| RFC-002 | Draft | Pending | - |
| RFC-003 | Draft | Pending | - |

---

## Document Structure

### RFC-001: Project Overview

**Sections:**
1. Motivation & Problem Statement
2. Project Goals & Non-Goals
3. Design Philosophy
4. Technical Context
5. Success Criteria
6. Constraints & Assumptions
7. Risk Analysis
8. Alternatives Considered
9. Open Questions

**Key Takeaways:**
- Cross-platform TUI node graph editor
- Integrates ModernSatsuma for graph algorithms
- Targets CLI/SSH workflows
- Accepts terminal limitations (grid-based, ASCII art)

### RFC-002: Architecture & Design

**Sections:**
1. System Architecture (Layered)
2. Core Components (GraphModel, NodeMetadata, etc.)
3. Command Pattern (Undo/Redo)
4. Serialization (GraphML + JSON metadata)
5. Application Structure (Project layout)
6. Design Patterns Summary

**Key Takeaways:**
- Clean architecture (Presentation → Application → Domain → Infrastructure)
- Separation of concerns (ModernSatsuma for topology, metadata for UI)
- Command pattern for undo/redo
- Terminal.Gui custom views for rendering

### RFC-003: Implementation Roadmap

**Sections:**
1. Development Strategy
2. Phase Breakdown (0-10)
3. Timeline Summary (15 weeks)
4. Resource Requirements
5. Risk Mitigation
6. Post-1.0 Roadmap

**Key Takeaways:**
- Iterative vertical slices (working increments)
- 10 phases from foundation to polish
- ~15 weeks to v1.0 release
- Focus on core workflows first, defer advanced features

---

## Diagrams

### System Architecture (High-Level)

```
┌─────────────────────────────────────────────────────┐
│                Terminal.Gui UI Layer                │
│  GraphView | PropertyPanel | StatusBar              │
├─────────────────────────────────────────────────────┤
│            Application Layer (Commands)             │
│  CommandExecutor | GraphController                  │
├─────────────────────────────────────────────────────┤
│              Domain Layer                           │
│  GraphModel | NodeMetadata | ConnectionMetadata    │
├─────────────────────────────────────────────────────┤
│           Plate.ModernSatsuma                       │
│  CustomGraph | Algorithms | I/O                    │
└─────────────────────────────────────────────────────┘
```

### Phase Timeline

```
Phase 0: Foundation         [██] Week 1-2
Phase 1: Domain Model       [██] Week 3
Phase 2: Commands           [██] Week 4
Phase 3: Basic UI           [████] Week 5-6
Phase 4: Connections        [██] Week 7
Phase 5: Mouse              [██] Week 8
Phase 6: Keyboard           [██] Week 9
Phase 7: Serialization      [██] Week 10
Phase 8: Properties         [██] Week 11
Phase 9: Algorithms         [████] Week 12-13
Phase 10: Polish            [████] Week 14-15

Total: 15 weeks to v1.0
```

---

## Key Decisions

### Architectural Decisions

| Decision | Rationale | Trade-off |
|----------|-----------|-----------|
| Use Terminal.Gui v2 | Cross-platform TUI, active development | Limited to text-based rendering |
| Use ModernSatsuma as backend | Comprehensive algorithms, .NET Standard 2.0 | Need to wrap with metadata layer |
| Command pattern for undo/redo | Standard solution, testable | Extra boilerplate code |
| Dual-file persistence (GraphML + JSON) | GraphML for portability, JSON for UI state | Two files to manage |
| Grid-based positioning | Natural fit for character cells | Lower precision than pixel-based |

### Technology Choices

| Choice | Alternative Considered | Why Chosen |
|--------|------------------------|------------|
| Terminal.Gui | Raw console API | Higher-level abstractions, cross-platform |
| ModernSatsuma | Implement custom graph | Reuse proven algorithms, save time |
| System.Text.Json | Newtonsoft.Json | Built-in, modern, high performance |
| xUnit | NUnit, MSTest | Industry standard, good tooling |

---

## Open Questions

These questions remain open for discussion:

1. **Node Type System** (RFC-001, Section 9)
   - How to define custom node types without Unity attributes?
   - Options: JSON schema, C# classes, plugin DLLs

2. **Algorithm Visualization** (RFC-001, Section 9)
   - Real-time vs. step-through mode?
   - Recommendation: Step-through for TUI

3. **Multi-Graph Support** (RFC-001, Section 9)
   - Single graph per instance or tabs?
   - Recommendation: Start single, add tabs in v1.1

4. **Connection Routing Algorithm** (RFC-002)
   - Simple L-routing or advanced orthogonal routing?
   - Recommendation: Start simple, upgrade if needed

---

## Contributing

### How to Contribute to RFCs

1. **Read existing RFCs** to understand context
2. **Open discussion** in issues or pull requests
3. **Propose changes** with clear rationale
4. **Iterate** based on feedback

### RFC Feedback Template

```markdown
## RFC-XXX Feedback

**Section**: [Section number/name]
**Type**: [Question | Suggestion | Concern | Clarification]

**Feedback**:
[Your detailed feedback here]

**Proposed Change** (if applicable):
[What should be changed and why]
```

---

## Versioning

This documentation follows the project version:

- **v0.1.0** (Current): RFC design phase
- **v0.2.0** (Planned): Phase 0-3 complete (basic rendering)
- **v0.5.0** (Planned): Phase 4-7 complete (full editing)
- **v1.0.0** (Target): All phases complete (production ready)

---

## Related Documentation

### Workspace Documentation

- **Lunar Horse Workspace Rules**: `../../../../.agent/local/overrides.md`
- **Plate Framework Documentation**: `../../docs/`

### Project-Specific

- **Modern-Satsuma**: `../../modern-satsuma/README.md`
- **Terminal.Gui Docs**: https://gui-cs.github.io/Terminal.Gui/
- **GraphML Specification**: http://graphml.graphdrawing.org/

---

## Glossary

**Arc**: Edge in graph theory; connection between two nodes (may be directed or undirected)

**Command Pattern**: Design pattern where operations are encapsulated as objects, enabling undo/redo

**GraphML**: XML-based graph serialization format, standard for interoperability

**Metadata**: UI-specific properties (position, color, size) not part of graph topology

**ModernSatsuma**: .NET graph library providing algorithms and data structures

**Node**: Vertex in graph theory; visual element representing an entity

**Port**: Connection point on a node (UI concept, not in ModernSatsuma)

**TUI**: Text/Terminal User Interface; console-based graphical interface

**Viewport**: Visible portion of graph canvas in terminal window

---

## Contact

For questions or discussions about Grid-Graph:

- **Issues**: [GitHub Issues](https://github.com/yourorg/grid-graph/issues) (once repository created)
- **Discussions**: [GitHub Discussions](https://github.com/yourorg/grid-graph/discussions)
- **Email**: [project contact email]

---

## License

Grid-Graph is part of the Plate Framework.

**License**: [To be determined]
**Based on**:
- ModernSatsuma (zlib/libpng license)
- Terminal.Gui (MIT license)

---

**Last Updated**: 2025-10-14
**Next Review**: After RFC approval (TBD)

---

## Quick Links

- [RFC-001: Project Overview](./RFC-001-project-overview.md)
- [RFC-002: Architecture & Design](./RFC-002-architecture.md)
- [RFC-003: Implementation Roadmap](./RFC-003-implementation-roadmap.md)
- [Modern-Satsuma Project](../../modern-satsuma/)
- [Terminal.Gui Documentation](https://gui-cs.github.io/Terminal.Gui/)
- [Workspace Root](../../../../)

---

**End of Documentation Index**
