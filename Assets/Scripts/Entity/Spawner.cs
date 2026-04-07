using BaseScripts;
using Entity.Enemy;
using UnityEngine;

namespace Entity
{
    public class Spawner : BaseEntity
    {
        private float spawnRate = 1f;
        private GameObject enemyPrefab;

        public void SetSpawnrate(float rate)
        {
            spawnRate = rate;
        }

        public void SetEnemy(GameObject enemy)
        {
            enemyPrefab = enemy;
        }

        public float GetSpawnrate()
        {
            return spawnRate;
        }

        public GameObject GetEnemyPrefab()
        {
            return enemyPrefab;
        }
    }
}