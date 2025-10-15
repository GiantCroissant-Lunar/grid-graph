using Plate.GridGraph.Commands;
using Plate.GridGraph.Core;
using Plate.GridGraph.Core.Models;
using Plate.ModernSatsuma;

namespace Plate.GridGraph.Tests.Commands;

public class CommandTests
{
    #region AddNodeCommand Tests

    [Fact]
    public void AddNodeCommand_Execute_AddsNode()
    {
        // Arrange
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "TestNode", typeof(string), new Point(10, 20));

        // Act
        command.Execute();

        // Assert
        Assert.Equal(1, model.NodeCount);
        var nodes = model.Nodes.ToList();
        Assert.Equal("TestNode", nodes[0].DisplayName);
        Assert.Equal(new Point(10, 20), nodes[0].Position);
    }

    [Fact]
    public void AddNodeCommand_Undo_RemovesNode()
    {
        // Arrange
        var model = new GraphModel();
        var command = new AddNodeCommand(model, "TestNode", typeof(string), Point.Empty);

        command.Execute();

        // Act
        command.Undo();

        // Assert
        Assert.Equal(0, model.NodeCount);
    }

    #endregion

    #region DeleteNodeCommand Tests

    [Fact]
    public void DeleteNodeCommand_Execute_RemovesNode()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node1", typeof(string), Point.Empty);
        var command = new DeleteNodeCommand(model, node.GraphNode);

        // Act
        command.Execute();

        // Assert
        Assert.Equal(0, model.NodeCount);
    }

    [Fact]
    public void DeleteNodeCommand_Undo_RestoresNode()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node1", typeof(string), new Point(10, 20));
        node.Color = NodeColor.Primary;
        node.SetProperty("CustomProp", "TestValue");

        var command = new DeleteNodeCommand(model, node.GraphNode);

        command.Execute();

        // Act
        command.Undo();

        // Assert
        Assert.Equal(1, model.NodeCount);
        var restored = model.Nodes.First();
        Assert.Equal("Node1", restored.DisplayName);
        Assert.Equal(new Point(10, 20), restored.Position);
        Assert.Equal(NodeColor.Primary, restored.Color);
        Assert.Equal("TestValue", restored.GetProperty<string>("CustomProp"));
    }

    [Fact]
    public void DeleteNodeCommand_Undo_RestoresConnections()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), Point.Empty);
        var node2 = model.AddNode("Node2", typeof(string), Point.Empty);
        var node3 = model.AddNode("Node3", typeof(string), Point.Empty);

        model.ConnectNodes(node1.GraphNode, node2.GraphNode, Directedness.Directed);
        model.ConnectNodes(node2.GraphNode, node3.GraphNode, Directedness.Directed);

        var command = new DeleteNodeCommand(model, node2.GraphNode);

        command.Execute();

        // Act
        command.Undo();

        // Assert
        Assert.Equal(3, model.NodeCount);
        Assert.Equal(2, model.ArcCount);
    }

    #endregion

    #region ConnectNodesCommand Tests

    [Fact]
    public void ConnectNodesCommand_Execute_CreatesConnection()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), Point.Empty);
        var node2 = model.AddNode("Node2", typeof(string), Point.Empty);

        var command = new ConnectNodesCommand(model, node1.GraphNode, node2.GraphNode, Directedness.Directed);

        // Act
        command.Execute();

        // Assert
        Assert.Equal(1, model.ArcCount);
    }

    [Fact]
    public void ConnectNodesCommand_Undo_RemovesConnection()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = model.AddNode("Node1", typeof(string), Point.Empty);
        var node2 = model.AddNode("Node2", typeof(string), Point.Empty);

        var command = new ConnectNodesCommand(model, node1.GraphNode, node2.GraphNode, Directedness.Directed);

        command.Execute();

        // Act
        command.Undo();

        // Assert
        Assert.Equal(0, model.ArcCount);
    }

    [Fact]
    public void ConnectNodesCommand_CanExecute_ReturnsFalse_WhenNodesNotInGraph()
    {
        // Arrange
        var model = new GraphModel();
        var node1 = new Node(999); // Invalid node
        var node2 = new Node(1000); // Invalid node

        var command = new ConnectNodesCommand(model, node1, node2, Directedness.Directed);

        // Act
        var canExecute = command.CanExecute();

        // Assert
        Assert.False(canExecute);
    }

    #endregion

    #region MoveNodeCommand Tests

    [Fact]
    public void MoveNodeCommand_Execute_MovesNode()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node1", typeof(string), new Point(10, 10));

        var command = new MoveNodeCommand(node, new Point(20, 30));

        // Act
        command.Execute();

        // Assert
        Assert.Equal(new Point(20, 30), node.Position);
    }

    [Fact]
    public void MoveNodeCommand_Undo_RestoresPosition()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node1", typeof(string), new Point(10, 10));

        var command = new MoveNodeCommand(node, new Point(20, 30));

        command.Execute();

        // Act
        command.Undo();

        // Assert
        Assert.Equal(new Point(10, 10), node.Position);
    }

    [Fact]
    public void MoveNodeCommand_CanExecute_ReturnsFalse_WhenNodeLocked()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node1", typeof(string), Point.Empty);
        node.IsLocked = true;

        var command = new MoveNodeCommand(node, new Point(10, 10));

        // Act
        var canExecute = command.CanExecute();

        // Assert
        Assert.False(canExecute);
    }

    [Fact]
    public void MoveNodeCommand_CanExecute_ReturnsFalse_WhenPositionUnchanged()
    {
        // Arrange
        var model = new GraphModel();
        var node = model.AddNode("Node1", typeof(string), new Point(10, 10));

        var command = new MoveNodeCommand(node, new Point(10, 10)); // Same position

        // Act
        var canExecute = command.CanExecute();

        // Assert
        Assert.False(canExecute);
    }

    #endregion

    #region Integration Tests

    [Fact]
    public void MultipleCommands_UndoRedo_WorksCorrectly()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();

        var addCmd1 = new AddNodeCommand(model, "Node1", typeof(string), Point.Empty);
        var addCmd2 = new AddNodeCommand(model, "Node2", typeof(string), Point.Empty);

        // Act - Execute multiple commands
        executor.Execute(addCmd1);
        executor.Execute(addCmd2);

        Assert.Equal(2, model.NodeCount);

        // Undo both
        executor.Undo();
        Assert.Equal(1, model.NodeCount);

        executor.Undo();
        Assert.Equal(0, model.NodeCount);

        // Redo both
        executor.Redo();
        Assert.Equal(1, model.NodeCount);

        executor.Redo();
        Assert.Equal(2, model.NodeCount);
    }

    [Fact]
    public void ComplexScenario_MoveConnectUndo_WorksCorrectly()
    {
        // Arrange
        var executor = new CommandExecutor();
        var model = new GraphModel();

        var node1 = model.AddNode("Node1", typeof(string), new Point(0, 0));
        var node2 = model.AddNode("Node2", typeof(string), new Point(10, 10));

        // Act - Execute commands
        var moveCmd = new MoveNodeCommand(node1, new Point(5, 5));
        executor.Execute(moveCmd);

        var connectCmd = new ConnectNodesCommand(model, node1.GraphNode, node2.GraphNode, Directedness.Directed);
        executor.Execute(connectCmd);

        Assert.Equal(new Point(5, 5), node1.Position);
        Assert.Equal(1, model.ArcCount);

        // Undo
        executor.Undo(); // Remove connection
        Assert.Equal(0, model.ArcCount);

        executor.Undo(); // Restore old position
        Assert.Equal(new Point(0, 0), node1.Position);

        // Redo
        executor.Redo(); // Move
        Assert.Equal(new Point(5, 5), node1.Position);

        executor.Redo(); // Connect
        Assert.Equal(1, model.ArcCount);
    }

    #endregion
}
