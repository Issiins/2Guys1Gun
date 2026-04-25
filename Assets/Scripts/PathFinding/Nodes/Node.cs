using System;
using System.Collections.Generic;
using PathFinding.Nodes;
using UnityEngine;

namespace BaseScripts
{

    public class Node : MonoBehaviour
    {
        [SerializeField] private NodeType nodeType = NodeType.Walk;
        [SerializeField] private List<Node> neighbours;
        public NodeType NodeType 
        { 
            get => nodeType;
            set => nodeType = value;
        }
        private float Amplifier { get; set; }
        void Start()
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.enabled = false;
        }

        private void OnValidate()
        {
            switch (nodeType)
            {
                case NodeType.Walk:
                    Amplifier = 1f;
                    break;
                case NodeType.Jump:
                    Amplifier = 1.2f;
                    break;
            }
        }
        public List<Node> Neighbours => neighbours;

        /// <summary>
        /// Calculates H score for A* algorithm
        /// </summary>
        /// <param name="otherNode">Other point for distance</param>
        /// <returns>Cost value based distance and amplifation</returns>
        public float Cost(Node otherNode)
        {
            Vector2 diff = (Vector2)otherNode.transform.position - (Vector2)transform.position;
            return (diff.x * diff.x + diff.y * diff.y) * Amplifier;
        }
    }
}
