using Entity;
using Entity.Enemy;
using Game.Level;
using UnityEngine;

namespace Game.Level
{
    public class KillAllEnemiesGoal : LevelGoal
    {
        public override string GoalDescription => "Eliminate all enemies";

        private int remainingEnemies = 0;

        public override void OnStartServer()
        {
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
            if (remainingEnemies <= 0)
                CompleteGoal();
        }
        private void OnDestroy()
        {
            BaseEnemy.OnAnyEnemyDied -= OnEnemyDied;
        }
    }
}