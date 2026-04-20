using System.Collections;
using BaseScripts;
using Entity.Enemy;
using Mirror;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Entity
{
    public class Spawner : BaseEntity
    {
        [SerializeField] private float spawnRate = 1f;
        [Range(1, 15)]
        [SerializeField] private int numOfEnemies;
        [SerializeField] private float initialDelay = 3f;
        private Coroutine spawnCoroutine;
        private BaseEnemy cachedEnemy;
        
        public void SetSpawnrate(float rate) => spawnRate = Mathf.Max(0.1f, rate);
        public void SetNumOfEnemies(int count) => numOfEnemies = Mathf.Clamp(count, 1, 20);
        public void SetInitialDelay(float delay) => initialDelay = Mathf.Max(0f, delay);
        public void SetEnemyPrefab(BaseEnemy enemy)
        {
            cachedEnemy = enemy;
        }
        public GameObject GetEnemyPrefab() => cachedEnemy != null ? cachedEnemy.gameObject : null;
        public int GetNumOfEnemies() => numOfEnemies;
        public float GetSpawnRate() => spawnRate;
        public float GetInitialDelay() => initialDelay;
        public void InitializeSpawner(float rate, BaseEnemy enemy, int count = 5, float delay = 3f)
        {
            SetSpawnrate(rate);
            SetNumOfEnemies(count);
            SetInitialDelay(delay);
            SetEnemyPrefab(enemy);
        }
        public override void OnStartServer()
        {
            base.OnStartServer();
            StartSpawning();
        }
        public void StartSpawning()
        {
            if (!isServer) return;
            if (spawnCoroutine != null)
                StopSpawning();
            spawnCoroutine = StartCoroutine(SpawnRoutine());
        }
        public void StopSpawning()
        {
            if (spawnCoroutine == null) return;
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
        private IEnumerator SpawnRoutine()
        {
            int count = 0;
            while (count < numOfEnemies)
            {
                float waitTime = (count == 0) ? initialDelay : spawnRate;
                yield return new WaitForSeconds(waitTime);
                count++;
                float randomXpos = Random.Range(-1f, 1f);
                float randomYpos = Random.Range(1f, 2f);
                Vector3 spawnPos = transform.position + new Vector3(randomXpos, randomYpos, 0);
                if (cachedEnemy == null)
                {
                    continue;
                }
                GameObject enemy = Instantiate(cachedEnemy.gameObject, spawnPos, Quaternion.identity);
                NetworkServer.Spawn(enemy);
            }
            spawnCoroutine = null;
        }
        private void OnDisable() => StopSpawning();
    }
}