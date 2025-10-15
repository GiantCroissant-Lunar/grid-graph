using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.GridGraph.IO;
using Plate.ModernSatsuma;
using IOPath = System.IO.Path;

namespace Plate.GridGraph.Tests.IO;

public class SerializationTests : IDisposable
{
    private readonly string _tempDirectory;

    public SerializationTests()
    {
        // Create temporary directory for test files
        _tempDirectory = IOPath.Combine(IOPath.GetTempPath(), $"gridgraph-tests-{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempDirectory);
    }

    public void Dispose()
    {
        // Clean up temporary files
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void SaveAndLoad_EmptyGraph_ReconstructsCorrectly()
    {
        // Arrange
        var model = new GraphModel();
        var saver = new GraphSaver();
        var loader = new GraphLoader();
        var filePath = IOPath.Combine(_tempDirectory, "empty_graph.gg");

        // Act
        saver.Save(model, filePath);
        var loadedModel = loader.Load(filePath);

        // Assert
        Assert.NotNull(loadedModel);
        Assert.Equal(0, loadedModel.NodeCount);
        Assert.Equal(0, loadedModel.ArcCount);
    }

    [Fact]
    public void SaveAndLoad_SingleNode_PreservesAllProperties()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("TestNode", typeof(string), new Point(10, 20));
        node.Size = new Size(25, 8);
        node.Color = NodeColor.Primary;
        node.Group = "TestGroup";
        node.SetProperty("CustomProp", "CustomValue");

        var saver = new GraphSaver();
        var loader = new GraphLoader();
        var filePath = IOPath.Combine(_tempDirectory, "single_node.gg");

        // Act
        saver.Save(model, filePath);
        var loadedModel = loader.Load(filePath);

        // Assert
        Assert.Equal(1, loadedModel.NodeCount);
        var loadedNode = loadedModel.Nodes.First();

        Assert.Equal("TestNode", loadedNode.DisplayName);
        Assert.Equal(new Point(10, 20), loadedNode.Position);
        Assert.Equal(new Size(25, 8), loadedNode.Size);
        Assert.Equal(NodeColor.Primary, loadedNode.Color);
        Assert.Equal("TestGroup", loadedNode.Group);
        Assert.Equal("CustomValue", loadedNode.GetProperty<string>("CustomProp"));
    }

    [Fact]
    public void SaveAndLoad_MultipleNodes_PreservesNodeIdentities()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), new Point(0, 0));
        var node2 = model.AddNode("Node2", typeof(int), new Point(50, 50));
        var node3 = model.AddNode("Node3", typeof(object), new Point(100, 0));

        var saver = new GraphSaver();
        var loader = new GraphLoader();
        var filePath = IOPath.Combine(_tempDirectory, "multiple_nodes.gg");

        // Act
        saver.Save(model, filePath);
        var loadedModel = loader.Load(filePath);

        // Assert
        Assert.Equal(3, loadedModel.NodeCount);

        var loadedNodes = loadedModel.Nodes.OrderBy(n => n.DisplayName).ToList();
        Assert.Equal("Node1", loadedNodes[0].DisplayName);
        Assert.Equal("Node2", loadedNodes[1].DisplayName);
        Assert.Equal("Node3", loadedNodes[2].DisplayName);

        Assert.Equal(new Point(0, 0), loadedNodes[0].Position);
        Assert.Equal(new Point(50, 50), loadedNodes[1].Position);
        Assert.Equal(new Point(100, 0), loadedNodes[2].Position);
    }

    [Fact]
    public void SaveAndLoad_DirectedConnection_PreservesDirectedness()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(0, 0));
        var target = model.AddNode("Target", typeof(string), new Point(50, 50));
        model.ConnectNodes(source.GraphNode, target.GraphNode, Directedness.Directed);

        var saver = new GraphSaver();
        var loader = new GraphLoader();
        var filePath = IOPath.Combine(_tempDirectory, "directed_connection.gg");

        // Act
        saver.Save(model, filePath);
        var loadedModel = loader.Load(filePath);

        // Assert
        Assert.Equal(2, loadedModel.NodeCount);
        Assert.Equal(1, loadedModel.ArcCount);

        var loadedNodes = loadedModel.Nodes.ToList();
        var loadedSource = loadedNodes.First(n => n.DisplayName == "Source");
        var loadedTarget = loadedNodes.First(n => n.DisplayName == "Target");

        var arcs = loadedModel.GetOutgoingArcs(loadedSource.GraphNode).ToList();
        Assert.Single(arcs);

        var arc = arcs[0];
        Assert.False(loadedModel.Graph.IsEdge(arc)); // Directed arc
        Assert.Equal(loadedTarget.GraphNode, loadedModel.Graph.V(arc));
    }

    [Fact]
    public void SaveAndLoad_UndirectedConnection_PreservesDirectedness()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), new Point(0, 0));
        var node2 = model.AddNode("Node2", typeof(string), new Point(50, 50));
        model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Undirected);

        var saver = new GraphSaver();
        var loader = new GraphLoader();
        var filePath = IOPath.Combine(_tempDirectory, "undirected_connection.gg");

        // Act
        saver.Save(model, filePath);
        var loadedModel = loader.Load(filePath);

        // Assert
        Assert.Equal(2, loadedModel.NodeCount);
        Assert.Equal(1, loadedModel.ArcCount);

        var arc = loadedModel.Graph.Arcs().First();
        Assert.True(loadedModel.Graph.IsEdge(arc)); // Undirected edge
    }

    [Fact]
    public void SaveAndLoad_ConnectionMetadata_PreservesAllProperties()
    {
        // Arrange
        var model = new GraphModel();
        var source = model.AddNode("Source", typeof(string), new Point(0, 0));
        var target = model.AddNode("Target", typeof(string), new Point(50, 50));
        var arc = model.ConnectNodes(source.GraphNode, target.GraphNode, Directedness.Directed);

        var connMetadata = model.GetConnectionMetadata(arc);
        connMetadata!.Style = ConnectionStyle.Dashed;
        connMetadata.Color = ConnectionColor.Highlight;
        connMetadata.Label = "TestConnection";

        var saver = new GraphSaver();
        var loader = new GraphLoader();
        var filePath = IOPath.Combine(_tempDirectory, "connection_metadata.gg");

        // Act
        saver.Save(model, filePath);
        var loadedModel = loader.Load(filePath);

        // Assert
        var loadedArc = loadedModel.Graph.Arcs().First();
        var loadedConnMetadata = loadedModel.GetConnectionMetadata(loadedArc);

        Assert.NotNull(loadedConnMetadata);
        Assert.Equal(ConnectionStyle.Dashed, loadedConnMetadata.Style);
        Assert.Equal(ConnectionColor.Highlight, loadedConnMetadata.Color);
        Assert.Equal("TestConnection", loadedConnMetadata.Label);
    }

    [Fact]
    public void SaveAndLoad_ComplexGraph_PreservesTopology()
    {
        // Arrange: Create a more complex graph
        var model = new GraphModel();
        var n1 = model.AddNode("N1", typeof(string), new Point(0, 0));
        var n2 = model.AddNode("N2", typeof(string), new Point(50, 0));
        var n3 = model.AddNode("N3", typeof(string), new Point(100, 0));
        var n4 = model.AddNode("N4", typeof(string), new Point(50, 50));

        // Create connections: N1 -> N2 -> N3, N2 -> N4, N4 -> N1 (cycle)
        model.ConnectNodes(n1.GraphNode, n2.GraphNode, Directedness.Directed);
        model.ConnectNodes(n2.GraphNode, n3.GraphNode, Directedness.Directed);
        model.ConnectNodes(n2.GraphNode, n4.GraphNode, Directedness.Directed);
        model.ConnectNodes(n4.GraphNode, n1.GraphNode, Directedness.Directed);

        var saver = new GraphSaver();
        var loader = new GraphLoader();
        var filePath = IOPath.Combine(_tempDirectory, "complex_graph.gg");

        // Act
        saver.Save(model, filePath);
        var loadedModel = loader.Load(filePath);

        // Assert topology
        Assert.Equal(4, loadedModel.NodeCount);
        Assert.Equal(4, loadedModel.ArcCount);

        // Verify connections by checking outgoing arcs
        var loadedNodes = loadedModel.Nodes.ToDictionary(n => n.DisplayName, n => n.GraphNode);

        var n1OutArcs = loadedModel.GetOutgoingArcs(loadedNodes["N1"]).ToList();
        var n2OutArcs = loadedModel.GetOutgoingArcs(loadedNodes["N2"]).ToList();
        var n3OutArcs = loadedModel.GetOutgoingArcs(loadedNodes["N3"]).ToList();
        var n4OutArcs = loadedModel.GetOutgoingArcs(loadedNodes["N4"]).ToList();

        Assert.Single(n1OutArcs); // N1 -> N2
        Assert.Equal(2, n2OutArcs.Count); // N2 -> N3, N2 -> N4
        Assert.Empty(n3OutArcs); // N3 has no outgoing arcs
        Assert.Single(n4OutArcs); // N4 -> N1
    }

    [Fact]
    public void SaveAndLoad_FilesCreated_BothFilesExist()
    {
        // Arrange
        var model = new GraphModel();
        model.AddNode("Test", typeof(string), new Point(0, 0));

        var saver = new GraphSaver();
        var filePath = IOPath.Combine(_tempDirectory, "test_files.gg");

        // Act
        saver.Save(model, filePath);

        // Assert
        var graphMLPath = IOPath.ChangeExtension(filePath, ".graphml");
        var metadataPath = IOPath.Combine(_tempDirectory, "test_files.meta.json");

        Assert.True(File.Exists(graphMLPath), "GraphML file should exist");
        Assert.True(File.Exists(metadataPath), "Metadata JSON file should exist");
    }

    [Fact]
    public void Load_MissingGraphMLFile_ThrowsFileNotFoundException()
    {
        // Arrange
        var loader = new GraphLoader();
        var filePath = IOPath.Combine(_tempDirectory, "nonexistent.gg");

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => loader.Load(filePath));
    }

    [Fact]
    public void Exists_BothFilesPresent_ReturnsTrue()
    {
        // Arrange
        var model = new GraphModel();
        model.AddNode("Test", typeof(string), new Point(0, 0));

        var saver = new GraphSaver();
        var filePath = IOPath.Combine(_tempDirectory, "exists_test.gg");

        saver.Save(model, filePath);

        // Act
        var exists = saver.Exists(filePath);

        // Assert
        Assert.True(exists);
    }

    [Fact]
    public void Exists_FilesNotPresent_ReturnsFalse()
    {
        // Arrange
        var saver = new GraphSaver();
        var filePath = IOPath.Combine(_tempDirectory, "does_not_exist.gg");

        // Act
        var exists = saver.Exists(filePath);

        // Assert
        Assert.False(exists);
    }
}
