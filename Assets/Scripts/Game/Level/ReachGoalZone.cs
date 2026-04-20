using Game.Level;
using UnityEngine;

namespace Game.Level
{
    [RequireComponent(typeof(Collider2D))]
    public class ReachGoalZone : LevelGoal
    {
        public override string GoalDescription => "Reach the exit";

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isServer) return;
            if (other.CompareTag("Player") && !_isCompleted)
            {
                CompleteGoal();
            }
        }
    }
}