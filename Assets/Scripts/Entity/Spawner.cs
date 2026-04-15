using System;
using System.Collections;
using BaseScripts;
using UnityEngine;

namespace Entity
{
    public class Spawner : BaseEntity
    {
        [SerializeField] private float spawnRate = 1f;
        [SerializeField] private GameObject enemyPrefab;
        [Range(1,15)] 
        [SerializeField] private int numOfEnemies;
        private Coroutine spawnCoroutine;
        public void StartSpawning()
        {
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
                float randomXpos = UnityEngine.Random.Range(-1, 1);
                float randomYpos = UnityEngine.Random.Range(0, 2);
                Vector3 spawnPosOffset = new Vector3(randomXpos, randomYpos, 0); 
                Instantiate(enemyPrefab, transform.position + spawnPosOffset, Quaternion.identity);
            }
            StopSpawning();
        }
        private void OnEnable()=> StartSpawning();
        private void OnDisable() => StopSpawning();
        public void SetSpawnrate(float rate) => spawnRate = rate;
        public void SetEnemy(GameObject enemy) => enemyPrefab = enemy;
        public float GetSpawnrate() => spawnRate;
        public GameObject GetEnemyPrefab() => enemyPrefab;
    }
}