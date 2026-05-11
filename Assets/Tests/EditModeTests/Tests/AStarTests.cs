using NUnit.Framework;
using UnityEngine;
using BaseScripts;
using PathFinding;
using System.Collections.Generic;
using System.Reflection;

public class AStarTests
{
    private readonly List<GameObject> _createdObjects = new();

    private Node CreateNode(float x, float y)
    {
        var go = new GameObject($"Node_{x}_{y}");
        var node = go.AddComponent<Node>();
        go.transform.position = new Vector3(x, y, 0f);
        _createdObjects.Add(go);
        var field = typeof(Node).GetField("neighbours",
            BindingFlags.NonPublic | BindingFlags.Instance);
        field.SetValue(node, new List<Node>());

        return node;
    }

    private void ConnectNodes(Node a, Node b)
    {
        var field = typeof(Node).GetField("neighbours",
            BindingFlags.NonPublic | BindingFlags.Instance);
        var aNeighbours = (List<Node>)field.GetValue(a);
        var bNeighbours = (List<Node>)field.GetValue(b);
        if (aNeighbours == null)
        {
            aNeighbours = new List<Node>();
            field.SetValue(a, aNeighbours);
        }
        if (bNeighbours == null)
        {
            bNeighbours = new List<Node>();
            field.SetValue(b, bNeighbours);
        }

        aNeighbours.Add(b);
        bNeighbours.Add(a);
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var go in _createdObjects)
            Object.DestroyImmediate(go);
        _createdObjects.Clear();
    }

    [Test]
    public void CalculatePath_NullNodes_ReturnsEmptyStack()
    {
        var result = AStar.CalculatePath(null, null);
        Assert.AreEqual(0, result.Count);
    }

    [Test]
    public void CalculatePath_SameStartAndEnd_ReturnsSingleNode()
    {
        var node = CreateNode(0, 0);
        var result = AStar.CalculatePath(node, node);
        Assert.AreEqual(1, result.Count);
    }

    [Test]
    public void CalculatePath_DirectConnection_ReturnsPath()
    {
        var start = CreateNode(0, 0);
        var end = CreateNode(1, 0);
        ConnectNodes(start, end);
        var result = AStar.CalculatePath(start, end);
        Assert.Greater(result.Count, 0);
    }

    [Test]
    public void CalculatePath_NoConnection_ReturnsEmptyStack()
    {
        var start = CreateNode(0, 0);
        var end = CreateNode(5, 5);
        var result = AStar.CalculatePath(start, end);
        Assert.AreEqual(0, result.Count);
    }

    [Test]
    public void CalculatePath_ConnectedNodes_ReturnsNonEmptyPath([Values(1, 2, 3, 5, 8, 10)] int chainLength)
    {
        var nodes = new List<Node>();
        for (int i = 0; i <= chainLength; i++)
            nodes.Add(CreateNode(i, 0));
        for (int i = 0; i < nodes.Count - 1; i++)
            ConnectNodes(nodes[i], nodes[i + 1]);
        var result = AStar.CalculatePath(nodes[0], nodes[^1]);
        Assert.Greater(result.Count, 0);
    }

    [Test]
    public void Cost_BetweenSamePosition_IsZero()
    {
        var node1 = CreateNode(0, 0);
        var node2 = CreateNode(0, 0);
        Assert.AreEqual(0f, node1.Cost(node2));
    }

    [Test]
    public void Cost_IsAlwaysPositive()
    {
        var node1 = CreateNode(1, 2);
        var node2 = CreateNode(4, 6);
        Assert.Greater(node1.Cost(node2), 0f);
    }

    [Test]
    public void Cost_IsSymmetric()
    {
        var node1 = CreateNode(1, 2);
        var node2 = CreateNode(4, 6);
        Assert.AreEqual(node1.Cost(node2), node2.Cost(node1));
    }
}