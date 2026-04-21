using System;
using Mirror;
using UnityEngine;

namespace Game.Level
{
    public abstract class LevelGoal : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnCompletedChanged))]
        protected bool _isCompleted = false;
        public abstract string GoalDescription { get; }
        public bool IsCompleted => _isCompleted;
        public event Action OnGoalCompleted;
        protected void CompleteGoal()
        {
            if (!isServer) return;
            if (_isCompleted) return;
            _isCompleted = true;
            Debug.Log("Reached the zone, goal completed");
            OnGoalCompleted?.Invoke();
        }
        private void OnCompletedChanged(bool oldValue, bool newValue)
        {
            if (newValue)
                OnGoalCompleted?.Invoke();
        }
    }
       
    
}