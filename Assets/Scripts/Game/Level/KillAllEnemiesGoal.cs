using Entity;
using Entity.Enemy;
using Game.Level;
using Mirror;
using UnityEngine;

namespace Game.Level
{
    public class KillAllEnemiesGoal : LevelGoal
    {
        public override string GoalDescription => "Eliminate all enemies";

        private int _remainingEnemies;
        private bool _isInitialized;

        public void InitializeGoal()
        {
            if (_isInitialized) return;
            _isInitialized = true;
            CountTotalEnemies();
            BaseEnemy.OnAnyEnemyDied -= OnEnemyDied;
            BaseEnemy.OnAnyEnemyDied += OnEnemyDied;
        }
        public override void ResetGoal()
        {
            base.ResetGoal();
            _isInitialized = false;
            _remainingEnemies = 0;
            BaseEnemy.OnAnyEnemyDied -= OnEnemyDied;
        }
        private void CountTotalEnemies()
        {
            _remainingEnemies = FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Length;
            var spawners = FindObjectsByType<Spawner>(FindObjectsSortMode.None);
            foreach (var spawner in spawners)
                _remainingEnemies += spawner.GetNumOfEnemies();
        }
        private void OnEnemyDied(BaseEnemy enemy)
        {
            if (!NetworkServer.active) return;
            _remainingEnemies--;
            if (_remainingEnemies <= 0 && _isInitialized)
                CompleteGoal();
        }
    }
}