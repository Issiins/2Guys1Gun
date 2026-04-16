using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Entity;
using Entity.Enemy;
using JetBrains.Annotations;
using LevelEditor.IO.Data;
using LevelEditor.Tiles;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace LevelEditor.IO
{
    public class LevelSaveLoad : MonoBehaviour
    {
        private EditorController  _editorController;
        private Tilemap _tilemap;
        private GroundTile[] _tiles;
        private GameObject[] _prefabs;
        private List<GameObject> _loadingPrefabs;
        private LevelData _originalState;
        private string _savePath;

        private void Awake()
        {
            _editorController = GetComponent<EditorController>();
        }
        # region save methods        
        private void SavePrefabs(LevelData levelData)
        {
            if (_loadingPrefabs != null)
                _loadingPrefabs.RemoveAll(item => item is null);
            LevelObject[] levelObjects = FindObjectsByType<LevelObject>(FindObjectsSortMode.None);
            foreach (LevelObject levelObject in levelObjects)
            {
                if (levelObject is null) continue;
                GameObject instance = levelObject.gameObject;
                Transform t = instance.transform;
                levelData.prefabs.Add(new PrefabData
                {
                    prefabName = instance.name.Replace("(Clone)", "").Trim(),
                    x = t.position.x, y = t.position.y, z = t.position.z,
                    rotX = t.rotation.x, rotY = t.rotation.y,
                    rotZ = t.rotation.z, rotW = t.rotation.w
                });
            }
        }
        private void SaveSpawners(LevelData levelData)
        {
            foreach (Spawner spawner in FindObjectsByType<Spawner>(FindObjectsSortMode.None))
            {
                Transform t = spawner.transform;
                levelData.spawners.Add(new SpawnerData
                {
                    prefabName = spawner.gameObject.name.Replace("(Clone)", "").Trim(),
                    x = t.position.x, y = t.position.y, z = t.position.z,
                    rotX = t.rotation.x, rotY = t.rotation.y,
                    rotZ = t.rotation.z, rotW = t.rotation.w,
                    spawnRate = spawner.GetSpawnrate(),
                    health = spawner.GetHealthManager().GetMaxHealth(),
                    enemyPrefab = spawner.GetEnemyPrefab()
                });
            }
        }
        private void SaveTiles(LevelData levelData)
        {
            BoundsInt bounds = _tilemap.cellBounds;
            foreach (Vector3Int pos in bounds.allPositionsWithin)
            {
                GroundTile tile = _tilemap.GetTile<GroundTile>(pos);
                if (tile is null) continue;
                levelData.tiles.Add(new TileData
                {
                    tileID = tile.tileID,
                    x = pos.x,
                    y = pos.y,
                    tileType = tile.tileType
                });
            }
        }
        private void SaveWorldBorder(LevelData levelData)
        {
            levelData.worldBounds = new WorldBorderData()
            {
                x = LevelSettings.Width,
                y = LevelSettings.Height
            };
        }
        public void SaveLevel(string savePath)
        {
            LevelData levelData = new();
            SaveTiles(levelData);
            SavePrefabs(levelData);
            SaveSpawners(levelData);
            SaveWorldBorder(levelData);
            string json = JsonUtility.ToJson(levelData, false);
            _savePath = PathBuilder(savePath);
            Debug.Log($"Saved to: {_savePath}");
            File.WriteAllText(_savePath, json);
        }
        #endregion
        #region level restoration
        public void SaveOriginalState()
        {
            _originalState = new LevelData();
            SaveTiles(_originalState);
            SavePrefabs(_originalState);
            SaveSpawners(_originalState);
        }
        
        public void RestoreOriginalState()
        {
            if (_originalState is null)
            {
                return;
            }
            RemoveAllLevelObjects();
            LoadTiles(_originalState);
            LoadPrefabs(_originalState);
            LoadSpawners(_originalState);
            _loadingPrefabs?.Clear();
        }
        private void RemoveAllLevelObjects()
        {
            foreach (LevelObject obj in FindObjectsByType<LevelObject>(FindObjectsSortMode.None))
                Destroy(obj.gameObject);
        }
        #endregion
        # region load methods
        private void LoadPrefabs(LevelData levelData)
        {
            RemovePrefabs();
            var cache = CachePrefabs(_prefabs);
            foreach (PrefabData data in levelData.prefabs)
            {
                if (!cache.TryGetValue(data.prefabName, out GameObject prefab)) continue;
                Instantiate(prefab,
                    new Vector3(data.x, data.y, data.z),
                    new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW));
            }
        }
        private void RemovePrefabs()
        {
            var allLevelObjects = FindObjectsByType<LevelObject>(FindObjectsSortMode.None);
            foreach (LevelObject old in allLevelObjects)
                Destroy(old.gameObject);
            _loadingPrefabs.Clear();
        }
        private void LoadSpawners(LevelData levelData)
        {
            var cache = CachePrefabs(_prefabs);
            foreach (SpawnerData data in levelData.spawners)
            {
                if (!cache.TryGetValue(data.prefabName, out GameObject prefab)) continue;
                GameObject instance = Instantiate(prefab,
                    new Vector3(data.x, data.y, data.z),
                    new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW));

                Spawner spawner = instance.GetComponent<Spawner>();
                if (spawner is null) continue;
                spawner.SetSpawnrate(data.spawnRate);
                spawner.GetHealthManager().UpdateMaxHealth(data.health);
                spawner.SetEnemy(data.enemyPrefab.GetComponent<BaseEnemy>());
            }
        }
        private void LoadTiles(LevelData levelData)
        {
            _tilemap.ClearAllTiles();
            var cachedTiles = CacheTiles();
            foreach (TileData tileData in levelData.tiles)
            {
                GroundTile tile = cachedTiles[tileData.tileID];
                if (tile is null) continue;
                _tilemap.SetTile(new Vector3Int(tileData.x, tileData.y, 0), tile);
            }
        }

        private void LoadWorldBounds(LevelData levelData)
        {
            LevelSettings.Width = levelData.worldBounds.x;
            LevelSettings.Height = levelData.worldBounds.y;
            _editorController.SetWorldBounds();
            _editorController.SetUpCamera();
        }
        public void LoadLevel([CanBeNull] string path)
        {
            var loadPath = string.IsNullOrEmpty(path) ? _savePath : PathBuilder(path);
            if (string.IsNullOrEmpty(loadPath) || !File.Exists(loadPath))
                return;
            string json = File.ReadAllText(loadPath);
            LevelData levelData = JsonUtility.FromJson<LevelData>(json);
            LoadTiles(levelData);
            LoadPrefabs(levelData);
            LoadSpawners(levelData);
            LoadWorldBounds(levelData);
        }
        #endregion
        #region cache methods
        private Dictionary<string, GroundTile> CacheTiles()
        {
            var tileCache = new Dictionary<string, GroundTile>();
            foreach (GroundTile tile in _tiles) 
                tileCache.TryAdd(tile.tileID, tile);
            return tileCache;
        }
        private Dictionary<string, GameObject> CachePrefabs(GameObject[] prefabs)
        {
            var cache = new Dictionary<string, GameObject>();
            foreach (GameObject prefab in prefabs)
                cache.TryAdd(prefab.name, prefab);
            return cache;
        }
        #endregion
        private string PathBuilder(string path)
        {
            string saveBase = Path.Combine(Application.dataPath, "Levels");
            string fileEnd = ".json";
            if (!Directory.Exists(saveBase))
                Directory.CreateDirectory(saveBase);
            return Path.Combine(saveBase, path + fileEnd);
        }
        public void InitSaveLoad(Tilemap tilemap, GroundTile[] tiles, GameObject[] prefabs, List<GameObject> placedPrefabs)
        {
            this._tilemap = tilemap;
            this._tiles = tiles;
            this._prefabs = prefabs;
            _loadingPrefabs = placedPrefabs;
        }
    }
}