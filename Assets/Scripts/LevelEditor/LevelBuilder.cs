using System.Collections.Generic;
using Entity;
using Entity.Enemy;
using LevelEditor.IO.Data;
using LevelEditor.Tiles;
using UnityEngine;
using UnityEngine.Tilemaps;
using TileData = LevelEditor.IO.Data.TileData;

namespace LevelEditor
{
    public class LevelBuilder
    {
        private readonly Tilemap _tilemap;
        private readonly Dictionary<string, GroundTile> _tileCache;
        private readonly Dictionary<string, GameObject> _prefabCache;
        private readonly BaseEnemy[] _availableEnemies;
        public LevelBuilder(Tilemap tilemap, GroundTile[] tiles, GameObject[] prefabs, BaseEnemy[] availableEnemies = null)
        {
            _tilemap = tilemap;
            _tileCache = new Dictionary<string, GroundTile>();
            _prefabCache = new Dictionary<string, GameObject>();
            CacheTiles(_tileCache, tiles);
            CachePrefabs(_prefabCache, prefabs);
            _availableEnemies = availableEnemies;
        }
        private static void CacheTiles(Dictionary<string, GroundTile> catche ,GroundTile[] tiles)
        {
            foreach (var tile in tiles)
                catche.TryAdd(tile.tileID, tile);
        }
        private static void CachePrefabs(Dictionary<string, GameObject> catche , GameObject[] prefabs)
        {
            foreach (var prefab in prefabs)
                catche.TryAdd(prefab.name, prefab);
        }

        public void PlaceTiles(IEnumerable<TileData> tiles)
        {
            foreach (var tileData in tiles)
                if (_tileCache.TryGetValue(tileData.tileID, out var tile))
                    _tilemap.SetTile(new Vector3Int(tileData.x, tileData.y, 0), tile);
        }
        public List<GameObject> BuildPrefabs(IEnumerable<PrefabData> prefabs)
        {
            var instances = new List<GameObject>();
            foreach (var data in prefabs)
            {
                if (!_prefabCache.TryGetValue(data.prefabName, out var prefab)) continue;
                instances.Add(Object.Instantiate(
                    prefab,
                    new Vector3(data.x, data.y, data.z),
                    new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW)));
            }
            return instances;
        }
        public List<GameObject> BuildSpawners(IEnumerable<SpawnerData> spawners)
        {
            var instances = new List<GameObject>();
            foreach (var data in spawners)
            {
                if (!_prefabCache.TryGetValue(data.prefabName, out var prefab)) 
                    continue;
                var instance = Object.Instantiate(prefab,
                    new Vector3(data.x, data.y, data.z),
                    new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW));
                var spawner = instance.GetComponent<Spawner>();
                if (spawner != null)
                {
                    BaseEnemy enemy = _availableEnemies.Length > 0 ? _availableEnemies[0] : null; // force first enemy
                    Debug.Log($"[BuildSpawners] Initializing spawner with enemy = {(enemy != null ? enemy.name : "NULL")}");
                    spawner.InitializeSpawner(data.spawnRate, enemy, data.numOfEnemies);

                    spawner.GetHealthManager()?.UpdateMaxHealth(data.health);
                }
                instances.Add(instance);
            }
            return instances;
        }
        private BaseEnemy FindEnemyByName(string enemyName)
        {
            if (string.IsNullOrEmpty(enemyName))
            {
                Debug.LogError("enemyPrefabName is empty or null!");
                return null;
            }

            Debug.Log($"[LevelBuilder] Looking for enemy: '{enemyName}' | Available enemies count: {_availableEnemies.Length}");
            foreach (var enemy in _availableEnemies)
            {
                if (enemy != null && enemy.name == enemyName)
                {
                    Debug.Log($"[LevelBuilder] ✅ FOUND enemy: {enemy.name}");
                    Debug.Log(enemy.gameObject.name);
                    return enemy;
                }
            }
            Debug.LogError($"[LevelBuilder] ❌ Enemy '{enemyName}' NOT FOUND in availableEnemies array!");
            return null;
        }
        public void ClearTiles() => _tilemap.ClearAllTiles();
    }
}