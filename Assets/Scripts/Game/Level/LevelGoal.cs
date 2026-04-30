using System;
using Mirror;
using UnityEngine;

namespace Game.Level
{
    public abstract class LevelGoal : NetworkBehaviour
    {
        protected bool _isCompleted = false;
        public abstract string GoalDescription { get; }
        public bool IsCompleted => _isCompleted;
        public event Action OnGoalCompleted;

        protected void CompleteGoal()
        {
            if (!NetworkServer.active || _isCompleted) return;
            _isCompleted = true;
            var manager = FindFirstObjectByType<LevelGoalManager>();
            if (manager != null)
                manager.OnGoalStatusChanged();
            OnGoalCompleted?.Invoke();
        }

        public virtual void ResetGoal()
        {
            _isCompleted = false;
        }
    }
}