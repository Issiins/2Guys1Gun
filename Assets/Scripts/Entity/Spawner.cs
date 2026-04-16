using System;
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
        [SerializeField] private BaseEnemy enemyPrefab;
        [Range(1,15)] 
        [SerializeField] private int numOfEnemies;
        private Coroutine spawnCoroutine;
        private void Start()
        {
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
                GameObject enemy = Instantiate(enemyPrefab.gameObject, spawnPos, Quaternion.identity);
                NetworkServer.Spawn(enemy); 
            }
            spawnCoroutine = null;
        }
        private void OnDisable() => StopSpawning();
        public void SetSpawnrate(float rate) => spawnRate = rate;
        public void SetEnemy(BaseEnemy enemy) => enemyPrefab = enemy;
        public float GetSpawnrate() => spawnRate;
        public GameObject GetEnemyPrefab() =>enemyPrefab.gameObject;
    }
}