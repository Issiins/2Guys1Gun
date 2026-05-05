using Game.Level;
using UnityEngine;
using Mirror;
namespace Game.Level
{
    [RequireComponent(typeof(Collider2D))]
    public class ReachGoalZone : LevelGoal
    {
        public override string GoalDescription => "Reach the exit";
        private void Start()
        {
            if (!isServer) return;
            var manager = FindFirstObjectByType<LevelGoalManager>();
            if (manager == null) return;
            manager.RegisterGoal(this);
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isServer || _isCompleted) return;
            if (!other.CompareTag("Player")) return;
            CmdChangeColor(Color.darkRed);
            CompleteGoal();
        }
        [Command]
        private void CmdChangeColor(Color color) => RpcChangeColor(color);
        
        [ClientRpc]
        private void RpcChangeColor(Color color) => GetComponent<SpriteRenderer>().color = color;
        
    }
}