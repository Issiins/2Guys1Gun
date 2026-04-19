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
        [SyncVar]
        private string enemyName = "";
        private Coroutine spawnCoroutine;
        private BaseEnemy cachedEnemy;
        
        public void SetSpawnrate(float rate) => spawnRate = Mathf.Max(0.1f, rate);

        public void SetEnemy(BaseEnemy enemy)
        {
            if (enemy == null) return;
            enemyName = enemy.name;
            cachedEnemy = enemy;
        }
        public float GetSpawnrate() => spawnRate;

        public GameObject GetEnemyPrefab() 
            => cachedEnemy != null ? cachedEnemy.gameObject : null;
        public BaseEnemy GetEnemy() => cachedEnemy;
        
        public void InitializeSpawner(float rate, BaseEnemy enemy, int count = 5)
        {
            SetSpawnrate(rate);
            numOfEnemies = Mathf.Clamp(count, 1, 15);
            SetEnemy(enemy);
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
                if (count == 0)
                    yield return new WaitForSeconds(3f);
                else
                    yield return new WaitForSeconds(spawnRate);
                count++;
                float randomXpos = Random.Range(-1f, 1f);
                float randomYpos = Random.Range(0f, 2f);
                Vector3 spawnPos = transform.position + new Vector3(randomXpos, randomYpos, 0);
                BaseEnemy currentEnemy = GetCurrentEnemy();
                if (currentEnemy == null)
                {
                    continue;
                }
                GameObject enemy = Instantiate(currentEnemy.gameObject, spawnPos, Quaternion.identity);
                NetworkServer.Spawn(enemy);
            }
            spawnCoroutine = null;
        }
        private BaseEnemy GetCurrentEnemy()
        {
            if (cachedEnemy != null)
                return cachedEnemy;

            if (!string.IsNullOrEmpty(enemyName))
            {
                var allEnemies = FindObjectsByType<BaseEnemy>(FindObjectsSortMode.None);
                foreach (var e in allEnemies)
                {
                    if (e != null && e.name == enemyName)
                    {
                        cachedEnemy = e;
                        return e;
                    }
                }
            }
            return null;
        }
        private void OnDisable() => StopSpawning();
    }
}