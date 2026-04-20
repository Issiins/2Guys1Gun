using System;
using System.Collections.Generic;
using Game.Level;
using UnityEngine;
using Mirror;

namespace Game.Level
{
    public class LevelGoalManager : NetworkBehaviour
    {
        [SerializeField] private List<LevelGoal> goals;

        [SyncVar(hook = nameof(OnAllGoalsCompletedChanged))]
        private bool _allGoalsCompleted;
        public bool AllGoalsCompleted => _allGoalsCompleted;
        public event Action OnLevelCompleted;

        public override void OnStartServer()
        {
            foreach (var goal in goals)
            {
                if (goal != null)
                    goal.OnGoalCompleted += CheckAllGoals;
            }
        }
        private void CheckAllGoals()
        {
            if (!isServer) return;

            if (!goals.TrueForAll(g => g.IsCompleted) || _allGoalsCompleted) return;
            _allGoalsCompleted = true;
            RpcLevelCompleted();
        }
        [ClientRpc]
        private void RpcLevelCompleted()
        {
            OnLevelCompleted?.Invoke();
        }
        private void OnAllGoalsCompletedChanged(bool oldValue, bool newValue)
        {
            if (!newValue || oldValue) return;
            OnLevelCompleted?.Invoke();
        }
    }
}