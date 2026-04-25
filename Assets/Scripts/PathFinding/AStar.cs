using System;
using System.Collections.Generic;
using System.Text;
using BaseScripts;
using UnityEngine;

namespace PathFinding
{
    public static class AStar
    {
        private const int ScoreAplifier = 1000; 
        /// <summary>
        /// Using A* pathfinding algorithm finds the path between starting and ending nodes
        /// </summary>
        /// <param name="startNode">Starting node</param>
        /// <param name="endNode">Ending node</param>
        /// <returns>The path towards the ending node</returns>
        public static Stack<Node> CalculatePath(Node startNode, Node endNode)
        {
            if (!startNode || !endNode) return new Stack<Node>();
            var gScore = new Dictionary<Node, float>();
            var fScore = new Dictionary<Node, float>();
            var priorityQueue = new PriorityQueue<Node>();
            var containsInQueue = new HashSet<Node>();
            var cameFrom = new Dictionary<Node, Node>();
            gScore[startNode] = 0;
            fScore[startNode] = HeuristicCost(startNode, endNode);
            priorityQueue.Enqueue(startNode, (int) (fScore[startNode]*ScoreAplifier));
            containsInQueue.Add(startNode);
            while (!priorityQueue.IsEmpty())
            {
                var currentNode = priorityQueue.Dequeue();
                containsInQueue.Remove(currentNode);
                if (currentNode.Equals(endNode))
                {
                    var path = ReconstructPath(cameFrom, fScore, currentNode);
                    return path;
                }
                foreach (var neighbour in currentNode.Neighbours)
                {
                    float currentG = gScore.GetValueOrDefault(currentNode, float.MaxValue);
                    var tentativeG = currentG + currentNode.Cost(neighbour);
                    float neighbourG =  gScore.GetValueOrDefault(neighbour, float.MaxValue);
                    if (!(tentativeG < neighbourG)) continue;
                    cameFrom[neighbour] = currentNode;
                    gScore[neighbour] = tentativeG;
                    fScore[neighbour] = tentativeG + HeuristicCost(neighbour, endNode);
                    if (containsInQueue.Contains(neighbour)) continue;
                    priorityQueue.Enqueue(neighbour, (int) (fScore[neighbour]*ScoreAplifier));
                    containsInQueue.Add(neighbour);
                }
            }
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
            return xDistance * xDistance + yDistance * yDistance;
        }
        
        /// <summary>
        /// Builds the path that algorithm found
        /// </summary>
        /// <param name="cameFrom">Nodes in the path</param>
        /// <param name="endNode">End node</param>
        /// <returns>The path</returns>
        private static Stack<Node> ReconstructPath(Dictionary<Node, Node> cameFrom, Dictionary<Node, float> fScores, Node endNode)
        {
            StringBuilder sb = new  StringBuilder();
            var path = new Stack<Node>();
            var current = endNode;
            while (current)
            {
                path.Push(current);
                cameFrom.TryGetValue(current, out current);
            }
            if(path.Count < 2) return path;
            var firstNode = path.Pop();
            var secondNode = path.Peek();
            if(fScores[secondNode] < fScores[firstNode] || Mathf.Approximately(fScores[secondNode], fScores[firstNode]))
                return path;
            path.Push(firstNode);
            return path;
        }
    }
}