using System;
using Entity.Enemy;
using UnityEngine;

namespace LevelEditor.IO.Data
{
    [Serializable]
    public class SpawnerData : PrefabData
    {
        public float spawnRate;
        public float health;
        public GameObject enemyPrefab;
    }
}