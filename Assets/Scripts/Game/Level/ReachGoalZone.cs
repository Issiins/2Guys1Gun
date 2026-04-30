using Game.Level;
using UnityEngine;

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
            CompleteGoal();
        }
    }
}