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

        private int remainingEnemies = 0;
        private bool isInitialized = false;

        public override void OnStartServer()
        {
            Invoke(nameof(InitializeGoal), 0.5f);
        }
        private void InitializeGoal()
        {
            isInitialized = true;
            CountTotalEnemies();
            BaseEnemy.OnAnyEnemyDied += OnEnemyDied;
        }

        private void CountTotalEnemies()
        {
            remainingEnemies = FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None).Length;
            var spawners = FindObjectsByType<Spawner>(FindObjectsSortMode.None);
            foreach (var spawner in spawners)
                remainingEnemies += spawner.GetNumOfEnemies();
        }
        private void OnEnemyDied(BaseEnemy enemy)
        {
            if (!isServer) return;
            remainingEnemies--;
            if (remainingEnemies <= 0 && isInitialized)
                CompleteGoal();
        }
        public override void OnStopServer()
        {
            BaseEnemy.OnAnyEnemyDied -= OnEnemyDied;
            isInitialized = false;
        }
        [Server]
        public void ResetGoal()
        {
            for(int i = 0; i < remainingEnemies; i++)
                BaseEnemy.OnAnyEnemyDied -= OnEnemyDied;
            isInitialized = false;
            remainingEnemies = 0;
            InitializeGoal();
        }
    }
}