using System;
using System.Collections.Generic;
using UnityEngine;

namespace BaseScripts
{

    public class Node : MonoBehaviour
    {
        [SerializeField] private NodeType nodeType = NodeType.Walk;
        [SerializeField] private List<Node> neighbours;
        [SerializeField] private bool isScipted = false;
        public NodeType NodeType => nodeType;
        public float GScore { get;  set; }
        private float Amplifier { get; set; }
        public float FScore { get; set; }
        void Start()
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.enabled = false;
            GScore = float.PositiveInfinity;
            FScore = float.NegativeInfinity;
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
            return Vector2.Distance(transform.position, otherNode.transform.position) * Amplifier;
        }
    }
}
