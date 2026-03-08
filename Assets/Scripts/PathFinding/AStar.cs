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
        public static Stack<BaseNode> CalculatePath(BaseNode startNode, BaseNode endNode, IEnumerable<BaseNode> allNodes)
        {
            var priorityQueue = new PriorityQueue<BaseNode>();
            var containsInQueue = new HashSet<BaseNode>();
            var cameFrom = new Dictionary<BaseNode, BaseNode>();
            ResetScores(allNodes);
            startNode.GScore = 0;
            startNode.FScore = HeuristicCost(startNode, endNode);
            priorityQueue.Enqueue(startNode, (int) startNode.FScore);
            containsInQueue.Add(startNode);
            while (!priorityQueue.IsEmpty())
            {
                var currentNode = priorityQueue.Dequeue();
                containsInQueue.Remove(currentNode);
                if (currentNode.Equals(endNode))
                {
                    return ReconstructPath(cameFrom, currentNode);
                }
                foreach (var neighbour in currentNode.Neighbours)
                {
                    var tentativeG = currentNode.GScore + currentNode.Cost(neighbour);
                    
                    if (!(tentativeG < neighbour.GScore)) continue;
                    
                    cameFrom[neighbour] = currentNode;
                    neighbour.GScore = tentativeG;
                    neighbour.FScore = neighbour.GScore + HeuristicCost(neighbour, endNode);
                    
                    if (containsInQueue.Contains(neighbour)) continue;
                    
                    priorityQueue.Enqueue(neighbour, (int) neighbour.FScore);
                    containsInQueue.Add(neighbour);
                }
            }
            
            return new Stack<BaseNode>();
        }
        /// <summary>
        ///  Calculates heuristicCost of the ndoe to the goal
        ///  It uses 2D Euclidean equation
        /// </summary>
        /// <param name="startNode">Starting node</param>
        /// <param name="endNode">Goal node</param>
        /// <returns>distance between the nodes</returns>
        private static float HeuristicCost(BaseNode startNode, BaseNode endNode)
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
        private static Stack<BaseNode> ReconstructPath(Dictionary<BaseNode, BaseNode> cameFrom, BaseNode current)
        {
            var path = new Stack<BaseNode>();
            while (current is not null)
            {
                path.Push(current);
                cameFrom.TryGetValue(current, out current);
            }
            return path;
        }

        private static void ResetScores(IEnumerable<BaseNode> allNodes)
        { ;
            foreach (var node in allNodes)
            {
                node.GScore = float.PositiveInfinity;
                node.FScore = float.PositiveInfinity;
            }
        }
    }
}