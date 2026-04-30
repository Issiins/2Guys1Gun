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
            goals ??= new List<LevelGoal>();
        }

        [Server]
        public void ClearGoals()
        {
            if (goals == null) return;
            foreach (var goal in goals)
            {
                if (goal == null) continue;
                goal.ResetGoal();
                goal.OnGoalCompleted -= CheckAllGoals;
            }
            goals.Clear();
            _allGoalsCompleted = false;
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
        [Server]
        public void RegisterGoal(LevelGoal goal)
        {
            if (goals.Contains(goal)) return;
            goals.Add(goal);
            goal.OnGoalCompleted -= CheckAllGoals;
            goal.OnGoalCompleted += CheckAllGoals;
            if (goal is KillAllEnemiesGoal killGoal)
                killGoal.InitializeGoal();
        }
        [Server]
        public void OnGoalStatusChanged()
        {
            CheckAllGoals();
        }
        private void CheckAllGoals()
        {
            if (!isServer || _allGoalsCompleted) return;
            if (goals.Count == 0) return;
            if (!goals.TrueForAll(g => g.IsCompleted))
            {
                return;
            }
            _allGoalsCompleted = true;
            RpcLevelCompleted();

            var nm = FindFirstObjectByType<NetworkManagerGame>();
            if (nm != null) nm.GoToNextLevel();
        }
    }
}