using System;
using System.Collections.Generic;
using BaseScripts;
using UnityEngine;

namespace PathFinding
{
    public static class AStar
    {
        /// <summary>
        /// Using A* pathfinding algorithm finds the path between starting and ending nodes
        /// </summary>
        /// <param name="startNode">Starting node</param>
        /// <param name="endNode">Ending node</param>
        /// <returns>The path towards the ending node</returns>
        public static Stack<Node> CalculatePath(Node startNode, Node endNode)
        {
            var priorityQueue = new PriorityQueue<Node>();
            var containsInQueue = new HashSet<Node>();
            var cameFrom = new Dictionary<Node, Node>();
            var modified = new HashSet<Node>();
            startNode.GScore = 0;
            startNode.FScore = HeuristicCost(startNode, endNode);
            priorityQueue.Enqueue(startNode, (int) startNode.FScore);
            containsInQueue.Add(startNode);
            modified.Add(startNode);
            while (!priorityQueue.IsEmpty())
            {
                var currentNode = priorityQueue.Dequeue();
                containsInQueue.Remove(currentNode);
                if (currentNode.Equals(endNode))
                {
                    var path = ReconstructPath(cameFrom, currentNode);
                    ResetScores(modified);
                    return path;
                }
                foreach (var neighbour in currentNode.Neighbours)
                {
                    var tentativeG = currentNode.GScore + currentNode.Cost(neighbour);
                    
                    if (!(tentativeG < neighbour.GScore)) continue;
                    
                    cameFrom[neighbour] = currentNode;
                    neighbour.GScore = tentativeG;
                    neighbour.FScore = neighbour.GScore + HeuristicCost(neighbour, endNode);
                    modified.Add(neighbour);
                    
                    if (containsInQueue.Contains(neighbour)) continue;
                    
                    priorityQueue.Enqueue(neighbour, (int) neighbour.FScore);
                    containsInQueue.Add(neighbour);
                }
            }
            ResetScores(modified);
            return new Stack<Node>();
        }
        /// <summary>
        ///  Calculates heuristicCost of the ndoe to the goal
        ///  It uses 2D Euclidean equation
        /// </summary>
        /// <param name="startNode">Starting node</param>
        /// <param name="endNode">Goal node</param>
        /// <returns>distance between the nodes</returns>
        private static float HeuristicCost(Node startNode, Node endNode)
        {
            var startingNodePosition = startNode.transform.position;
            var endNodePosition = endNode.transform.position;
            var xDistance = (endNodePosition.x - startingNodePosition.x);
            var yDistance = (endNodePosition.y - startingNodePosition.y);
            return (float) Math.Sqrt(xDistance * xDistance + yDistance * yDistance);
        }
        
        /// <summary>
        /// Builds the path that algorithm found
        /// </summary>
        /// <param name="cameFrom">Nodes in the path</param>
        /// <param name="current">End node</param>
        /// <returns>The path</returns>
        private static Stack<Node> ReconstructPath(Dictionary<Node, Node> cameFrom, Node endNode)
        {
            var path = new Stack<Node>();
            var current = endNode;
            while (current is not null)
            {
                path.Push(current);
                cameFrom.TryGetValue(current, out current);
            }
            if(path.Count < 2) return path;
            var firstNode = path.Pop();
            var secondNode = path.Peek();
            if(secondNode.FScore < firstNode.FScore || Mathf.Approximately(secondNode.FScore, firstNode.FScore))
                return path;
            path.Push(firstNode);
            return path;
        }

        private static void ResetScores(HashSet<Node> allNodes) 
        {
            foreach (var node in allNodes)
            {
                node.GScore = float.PositiveInfinity;
                node.FScore = float.PositiveInfinity;
            }
            allNodes.Clear();
        }
    }
}