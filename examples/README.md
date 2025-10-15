# Grid-Graph Examples

This directory contains example graphs demonstrating various features and use cases.

## Example Graphs

### simple-workflow.md
A basic data processing workflow with 3 nodes:
- Input → Process → Output
- Demonstrates directed connections
- Shows basic node properties

### service-dependencies.md
Microservice dependency graph:
- Multiple services with dependencies
- Demonstrates cycle detection
- Shows strongly connected components

### state-machine.md
Simple state machine:
- States as nodes
- Transitions as connections
- Demonstrates graph algorithms

## Using Examples

Future: Examples will be loadable via Ctrl+O dialog.

For now, examples are conceptual (no save/load UI yet).
Refer to the descriptions to recreate them manually or via API.

## Creating Your Own

See [Developer Guide](../docs/DEVELOPER-GUIDE.md) for API usage:

```csharp
var model = new GraphModel();
var node1 = model.AddNode("Node1", typeof(string), new Point(5, 3));
var node2 = model.AddNode("Node2", typeof(string), new Point(25, 3));
model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Directed);
```

Then save using GraphSaver (when save UI is implemented).
