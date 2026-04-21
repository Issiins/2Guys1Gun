using System.Collections.Generic;
using Mirror;
using Network;
using UnityEngine;

namespace Game.Level
{
    public class LevelGoalManager : NetworkBehaviour
    {
        [SerializeField] private List<LevelGoal> goals;
        [SyncVar(hook = nameof(OnAllGoalsCompletedChanged))]
        private bool _allGoalsCompleted;
        public bool AllGoalsCompleted => _allGoalsCompleted;
        public event System.Action OnLevelCompleted;
        public override void OnStartServer()
        {
            foreach (var goal in goals)
                if (goal != null)
                    goal.OnGoalCompleted += CheckAllGoals;
        }
        private void CheckAllGoals()
        {
            if (!isServer) return;
            if (_allGoalsCompleted) return;
            if (!goals.TrueForAll(g => g.IsCompleted)) return;
            _allGoalsCompleted = true;
            RpcLevelCompleted();
            FindFirstObjectByType<NetworkManagerGame>()?.GoToNextLevel();
        }
        [ClientRpc]
        private void RpcLevelCompleted()
        {
            OnLevelCompleted?.Invoke();
        }
        private void OnAllGoalsCompletedChanged(bool oldValue, bool newValue)
        {
            if (newValue && !oldValue)
                OnLevelCompleted?.Invoke();
        }
    }
}