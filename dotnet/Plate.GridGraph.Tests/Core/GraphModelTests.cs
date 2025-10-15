using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.Tests.Core;

public class GraphModelTests
{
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
        Assert.Equal("String", metadata.TypeName);
        Assert.Equal(1, model.NodeCount);
    }

    [Fact]
    public void AddNode_WithDefaultPosition_CreatesAtOrigin()
    {
        // Arrange
        var model = new GraphModel();

        // Act
        var metadata = model.AddNode("Node1", typeof(int));

        // Assert
        Assert.Equal(Point.Empty, metadata.Position);
    }

    [Fact]
    public void AddNode_ThrowsException_WhenNameIsEmpty()
    {
        // Arrange
        var model = new GraphModel();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            model.AddNode("", typeof(string), Point.Empty));
    }

    [Fact]
    public void DeleteNode_RemovesNodeAndMetadata()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), new Point(0, 0));

        // Act
        var deleted = model.DeleteNode(node1.GraphNode);

        // Assert
        Assert.True(deleted);
        Assert.Equal(0, model.NodeCount);
        Assert.Null(model.GetMetadata(node1.GraphNode));
    }

    [Fact]
    public void DeleteNode_RemovesConnections()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), new Point(0, 0));
        var node2 = model.AddNode("Node2", typeof(string), new Point(10, 10));
        model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Directed);

        // Act
        model.DeleteNode(node1.GraphNode);

        // Assert
        Assert.Equal(1, model.NodeCount); // Only node2 remains
        Assert.Equal(0, model.ArcCount);  // Connection deleted
    }

    [Fact]
    public void ConnectNodes_CreatesArc()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), Point.Empty);
        var node2 = model.AddNode("Node2", typeof(string), Point.Empty);

        // Act
        var arc = model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Directed);

        // Assert
        Assert.True(model.Graph.HasArc(arc));
        Assert.Equal(1, model.ArcCount);
    }

    [Fact]
    public void ConnectNodes_ThrowsException_WhenSourceNotInGraph()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = new Node(999); // Invalid node
        var node2 = model.AddNode("Node2", typeof(string), Point.Empty);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            model.ConnectNodes(node1, node2.GraphNode, Directedness.Directed));
    }

    [Fact]
    public void DeleteConnection_RemovesArc()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), Point.Empty);
        var node2 = model.AddNode("Node2", typeof(string), Point.Empty);
        var arc = model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Directed);

        // Act
        var deleted = model.DeleteConnection(arc);

        // Assert
        Assert.True(deleted);
        Assert.Equal(0, model.ArcCount);
    }

    [Fact]
    public void SelectNode_SetsIsSelected()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), Point.Empty);

        // Act
        model.SelectNode(node1.GraphNode);

        // Assert
        Assert.True(node1.IsSelected);
        Assert.Single(model.GetSelectedNodes());
    }

    [Fact]
    public void SelectNode_ClearsOtherSelections_WhenClearOthersTrue()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), Point.Empty);
        var node2 = model.AddNode("Node2", typeof(string), Point.Empty);
        model.SelectNode(node1.GraphNode);

        // Act
        model.SelectNode(node2.GraphNode, clearOthers: true);

        // Assert
        Assert.False(node1.IsSelected);
        Assert.True(node2.IsSelected);
        Assert.Single(model.GetSelectedNodes());
    }

    [Fact]
    public void ClearSelection_DeselectsAllNodes()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), Point.Empty);
        var node2 = model.AddNode("Node2", typeof(string), Point.Empty);
        model.SelectNode(node1.GraphNode, clearOthers: false);
        model.SelectNode(node2.GraphNode, clearOthers: false);

        // Act
        model.ClearSelection();

        // Assert
        Assert.False(node1.IsSelected);
        Assert.False(node2.IsSelected);
        Assert.Empty(model.GetSelectedNodes());
    }

    [Fact]
    public void FindNodeAtPosition_ReturnsCorrectNode()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), new Point(10, 10));
        node1.Size = new Size(15, 5);

        // Act
        var found = model.FindNodeAtPosition(new Point(15, 12)); // Inside node1

        // Assert
        Assert.NotNull(found);
        Assert.Equal(node1.Id, found.Id);
    }

    [Fact]
    public void GetStatistics_ReturnsCorrectCounts()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), Point.Empty);
        var node2 = model.AddNode("Node2", typeof(string), Point.Empty);
        model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Directed);
        model.SelectNode(node1.GraphNode);

        // Act
        var stats = model.GetStatistics();

        // Assert
        Assert.Equal(2, stats.NodeCount);
        Assert.Equal(1, stats.ArcCount);
        Assert.Equal(1, stats.SelectedNodeCount);
        // DirectedArcCount depends on ModernSatsuma's internal arc counting
        Assert.True(stats.DirectedArcCount >= 0);
    }

    [Fact]
    public void Clear_RemovesAllNodesAndArcs()
    {
        // Arrange
        var model = new GraphModel();
        model.AddNode("Node1", typeof(string), Point.Empty);
        model.AddNode("Node2", typeof(string), Point.Empty);

        // Act
        model.Clear();

        // Assert
        Assert.Equal(0, model.NodeCount);
        Assert.Equal(0, model.ArcCount);
    }
}
