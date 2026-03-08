using System.Collections.Generic;
using UnityEngine;

namespace BaseScripts
{
    public abstract class BaseNode : MonoBehaviour
    {
        [SerializeField] private List<BaseNode> neighbours;
        public float GScore { get;  set; }
        protected abstract float Amplifier { get; }
        public float FScore { get; set; }
        void Start()
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.enabled = false;
            GScore = float.PositiveInfinity;
            FScore = float.NegativeInfinity;
        }
        public List<BaseNode> Neighbours => neighbours;

        /// <summary>
        /// Calculates H score for A* algorithm
        /// </summary>
        /// <param name="otherNode">Other point for distance</param>
        /// <returns>Cost value based distance and amplifation</returns>
        public float Cost(BaseNode otherNode)
        {
            return Vector2.Distance(transform.position, otherNode.transform.position) * Amplifier;
        }
    }
}
