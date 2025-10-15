using Terminal.Gui;
using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.UI;

/// <summary>
/// Visualizes graph algorithms by highlighting nodes and connections.
/// Integrates with ModernSatsuma's algorithm implementations.
/// </summary>
public class AlgorithmVisualizer
{
    private readonly GraphModel _model;
    private readonly GraphView _graphView;

    public AlgorithmVisualizer(GraphModel model, GraphView graphView)
    {
        _model = model;
        _graphView = graphView;
    }

    /// <summary>
    /// Clear all highlights from the graph
    /// </summary>
    public void ClearHighlights()
    {
        foreach (var node in _model.Nodes)
        {
            node.IsHighlighted = false;
        }

        foreach (var connection in _model.GetAllConnections())
        {
            connection.IsHighlighted = false;
        }

        _graphView.SetNeedsDisplay();
    }

    /// <summary>
    /// Visualize shortest path between two nodes using Dijkstra's algorithm
    /// </summary>
    public void VisualizeShortestPath(NodeMetadata source, NodeMetadata target)
    {
        ClearHighlights();

        // Use Dijkstra algorithm from ModernSatsuma
        var dijkstra = new Dijkstra(_model.Graph, arc => 1.0, DijkstraMode.Sum);
        dijkstra.AddSource(source.GraphNode);
        dijkstra.RunUntilFixed(target.GraphNode);

        if (!dijkstra.Reached(target.GraphNode))
        {
            MessageBox.Query("No Path",
                $"No path found from '{source.DisplayName}' to '{target.DisplayName}'.",
                "OK");
            return;
        }

        // Get the path
        var path = dijkstra.GetPath(target.GraphNode);
        if (path == null)
        {
            MessageBox.Query("No Path",
                $"No path found from '{source.DisplayName}' to '{target.DisplayName}'.",
                "OK");
            return;
        }

        var distance = dijkstra.GetDistance(target.GraphNode);

        // Highlight the path
        var visitedNodes = new HashSet<Node>();
        foreach (var arc in path.Arcs())
        {
            // Highlight the arc
            var connectionMeta = _model.GetConnectionMetadata(arc);
            if (connectionMeta != null)
            {
                connectionMeta.IsHighlighted = true;
            }

            // Highlight connected nodes
            var u = _model.Graph.U(arc);
            var v = _model.Graph.V(arc);
            visitedNodes.Add(u);
            visitedNodes.Add(v);
        }

        // Highlight all nodes in path
        foreach (var node in visitedNodes)
        {
            var nodeMeta = _model.GetMetadata(node);
            if (nodeMeta != null)
            {
                nodeMeta.IsHighlighted = true;
            }
        }

        _graphView.SetNeedsDisplay();

        MessageBox.Query("Shortest Path Found",
            $"Path from '{source.DisplayName}' to '{target.DisplayName}'\n" +
            $"Distance: {distance}\n" +
            $"Arcs: {path.ArcCount()}",
            "OK");
    }

    /// <summary>
    /// Visualize breadth-first search traversal from a starting node
    /// </summary>
    public void VisualizeBFS(NodeMetadata startNode)
    {
        ClearHighlights();

        // Use BFS from ModernSatsuma
        var bfs = new Bfs(_model.Graph);
        bfs.AddSource(startNode.GraphNode);
        bfs.Run();

        int nodeCount = 0;
        int arcCount = 0;

        // Highlight all reached nodes
        foreach (var node in _model.Graph.Nodes())
        {
            if (bfs.Reached(node))
            {
                var nodeMeta = _model.GetMetadata(node);
                if (nodeMeta != null)
                {
                    nodeMeta.IsHighlighted = true;
                    nodeCount++;
                }

                // Highlight parent arc (builds BFS tree)
                var parentArc = bfs.GetParentArc(node);
                if (parentArc != Arc.Invalid)
                {
                    var connectionMeta = _model.GetConnectionMetadata(parentArc);
                    if (connectionMeta != null)
                    {
                        connectionMeta.IsHighlighted = true;
                        arcCount++;
                    }
                }
            }
        }

        _graphView.SetNeedsDisplay();

        MessageBox.Query("BFS Traversal Complete",
            $"Starting from '{startNode.DisplayName}'\n" +
            $"Reached {nodeCount} nodes\n" +
            $"BFS tree has {arcCount} arcs",
            "OK");
    }

    /// <summary>
    /// Detect and visualize cycles in the graph
    /// </summary>
    public void VisualizeCycles()
    {
        ClearHighlights();

        // Check if graph has cycles using topological sort
        var topologicalOrder = new TopologicalOrder(_model.Graph);

        if (topologicalOrder.Acyclic)
        {
            MessageBox.Query("No Cycles",
                "The graph is acyclic (no cycles detected).",
                "OK");
            return;
        }

        // Highlight nodes that participate in cycles
        // Use strongly connected components to find cyclic groups
        var scc = new StrongComponents(_model.Graph, StrongComponents.Flags.CreateComponents);

        int cyclicNodes = 0;
        int cyclicComponents = 0;

        // Find components with multiple nodes (cycles)
        foreach (var component in scc.Components)
        {
            if (component.Count > 1)
            {
                cyclicComponents++;
                foreach (var node in component)
                {
                    var nodeMeta = _model.GetMetadata(node);
                    if (nodeMeta != null)
                    {
                        nodeMeta.IsHighlighted = true;
                        cyclicNodes++;
                    }
                }
            }
        }

        _graphView.SetNeedsDisplay();

        if (cyclicNodes > 0)
        {
            MessageBox.Query("Cycles Detected",
                $"Found {cyclicComponents} cyclic strongly connected components.\n" +
                $"{cyclicNodes} nodes participate in cycles.\n" +
                "Highlighted nodes are part of cycles.",
                "OK");
        }
        else
        {
            MessageBox.Query("Cycles Detected",
                "Graph contains back edges but no multi-node cycles.",
                "OK");
        }
    }

    /// <summary>
    /// Visualize strongly connected components with different colors
    /// </summary>
    public void VisualizeStronglyConnectedComponents()
    {
        ClearHighlights();

        var scc = new StrongComponents(_model.Graph, StrongComponents.Flags.CreateComponents);

        var componentCount = scc.Count;
        var colors = Enum.GetValues<NodeColor>().Where(c => c != NodeColor.Default).ToArray();

        // Color nodes by component
        int componentIndex = 0;
        foreach (var component in scc.Components)
        {
            var color = colors[componentIndex % colors.Length];

            foreach (var node in component)
            {
                var nodeMeta = _model.GetMetadata(node);
                if (nodeMeta != null)
                {
                    nodeMeta.Color = color;

                    // Highlight if component has multiple nodes
                    if (component.Count > 1)
                    {
                        nodeMeta.IsHighlighted = true;
                    }
                }
            }

            componentIndex++;
        }

        _graphView.SetNeedsDisplay();

        MessageBox.Query("Strongly Connected Components",
            $"Found {componentCount} strongly connected components.\n" +
            "Nodes are colored by component.\n" +
            "Highlighted nodes are in components with multiple nodes.",
            "OK");
    }
}
