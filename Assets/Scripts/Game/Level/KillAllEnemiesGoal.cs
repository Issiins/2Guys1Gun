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
        private bool _isInitialized ;
        public override void OnStartServer() { }
        public void InitializeGoal()
        {
            _isInitialized = true;
            CountTotalEnemies();
            BaseEnemy.OnAnyEnemyDied += OnEnemyDied;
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
            if (!isServer) return;
            _remainingEnemies--;
            if (_remainingEnemies <= 0 && _isInitialized)
                CompleteGoal();
        }
        public override void OnStopServer()
        {
            BaseEnemy.OnAnyEnemyDied -= OnEnemyDied;
            _isInitialized = false;
            _remainingEnemies = 0;
        }
        [Server]
        public void ResetGoal()
        {
            _isInitialized = false;
            _remainingEnemies = 0;
            BaseEnemy.OnAnyEnemyDied -= OnEnemyDied;
        }
    }
}