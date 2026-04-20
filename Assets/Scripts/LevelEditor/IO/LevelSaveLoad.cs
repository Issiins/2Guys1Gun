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
using TileData = LevelEditor.IO.Data.TileData;

namespace LevelEditor.IO
{
    public class LevelSaveLoad : MonoBehaviour
    {
        private EditorController  _editorController;
        private Tilemap _tilemap;
        private List<GameObject> _loadingPrefabs;
        private LevelBuilder _levelBuilder;
        private LevelData _originalState;
        private string _savePath;

        private void Awake()
        {
            _editorController = GetComponent<EditorController>();
        }
        # region save methods        
        private void SavePrefabs(LevelData levelData)
        {
            _loadingPrefabs?.RemoveAll(item => item is null);
            LevelObject[] levelObjects = FindObjectsByType<LevelObject>(FindObjectsSortMode.None);
            foreach (LevelObject levelObject in levelObjects)
            {
                if (levelObject is null) continue;
                if(levelObject.gameObject.GetComponent<Spawner>()) continue;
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
                if (spawner == null) continue;
                Transform t = spawner.transform;
                GameObject enemyPrefab = spawner.GetEnemyPrefab();
                levelData.spawners.Add(new SpawnerData
                {
                    prefabName = spawner.gameObject.name.Replace("(Clone)", "").Trim(),
                    x = t.position.x, y = t.position.y, z = t.position.z,
                    rotX = t.rotation.x, rotY = t.rotation.y, rotZ = t.rotation.z, rotW = t.rotation.w,
                    spawnRate = spawner.GetSpawnRate(),
                    numOfEnemies = spawner.GetNumOfEnemies(),
                    health = spawner.GetHealthManager()?.GetMaxHealth() ?? 100f,
                    enemyPrefabName = enemyPrefab != null ? enemyPrefab.name : ""
                });
            }
        }
        private void SaveTiles(LevelData levelData)
        {
            foreach (Vector3Int pos in _tilemap.cellBounds.allPositionsWithin)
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
            ApplyLevelData(_originalState);
            _loadingPrefabs?.Clear();
        }
        #endregion
        # region load methods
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
            ApplyLevelData(levelData);
            LoadWorldBounds(levelData);
        }
        #endregion
        public string PathBuilder(string path)
        {
            string saveBase = Path.Combine(Application.dataPath, "Levels");
            string cleanName = path.Trim();
            if (cleanName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                cleanName = cleanName.Substring(0, cleanName.Length - 5);
            }
            string fileEnd = ".json";
            if (!Directory.Exists(saveBase))
                Directory.CreateDirectory(saveBase);
            return Path.Combine(saveBase, cleanName + fileEnd);
        }
        private void ApplyLevelData(LevelData levelData)
        {
            DestroyAllLevelObjects();
            _levelBuilder.ClearTiles();
            _levelBuilder.PlaceTiles(levelData.tiles);
            _levelBuilder.BuildPrefabs(levelData.prefabs);
            _levelBuilder.BuildSpawners(levelData.spawners);
        }
        private void DestroyAllLevelObjects()
        {
            foreach (LevelObject obj in FindObjectsByType<LevelObject>(FindObjectsSortMode.None))
                Destroy(obj.gameObject);
            _loadingPrefabs?.Clear();
        }
        public void InitSaveLoad(Tilemap tilemap, GroundTile[] tiles, GameObject[] prefabs, List<GameObject> placedPrefabs, BaseEnemy[] enemies)
        {
            this._tilemap = tilemap;
            _loadingPrefabs = placedPrefabs;
            _levelBuilder = new LevelBuilder(tilemap, tiles, prefabs, enemies);
        }
    }
}