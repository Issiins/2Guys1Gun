using BaseScripts;
using UnityEngine;

namespace PathFinding.Nodes
{
    public class JumpNode : BaseNode
    {
        [SerializeField] private bool scriptedJump = false;
        protected override float Amplifier => 1.5f;
    }
}