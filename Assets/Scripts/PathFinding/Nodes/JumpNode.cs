using BaseScripts;
using UnityEngine;

namespace PathFinding.Nodes
{
    public class JumpNode : BaseNode
    {
        protected override float Amplifier => 1.5f;
    }
}