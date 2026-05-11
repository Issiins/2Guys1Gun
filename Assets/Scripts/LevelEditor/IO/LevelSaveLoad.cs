using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BaseScripts;
using Entity;
using Entity.Enemy;
using Game;
using Game.Level;
using JetBrains.Annotations;
using LevelEditor.IO.Data;
using LevelEditor.Tiles;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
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
        private Toggle _goalToggle;
        private PlainMessage _messageObj;
        private void Awake()
        {
            _goalToggle = FindFirstObjectByType<Toggle>();
            _editorController = GetComponent<EditorController>();
            StartCoroutine(CheckForAutoLoad());
            _messageObj = FindFirstObjectByType<PlainMessage>();
        }
        # region save methods        
        private void SavePrefabs(LevelData levelData)
        {
            _loadingPrefabs?.RemoveAll(item => item is null);
            LevelObject[] levelObjects = FindObjectsByType<LevelObject>(FindObjectsSortMode.None);
            foreach (LevelObject levelObject in levelObjects)
            {
                if (levelObject is null) continue;
                if(levelObject.gameObject.layer == LayerMask.NameToLayer("Interatable")) continue;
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
        private void SaveGoals(LevelData levelData, bool killAllActive)
        {
            if (killAllActive)
                levelData.goals.Add(new GoalData { goalType = GoalType.KillAllEnemies });
            var exitGate = GameObject.FindWithTag("ExitGate"); 
            if (exitGate != null)
                levelData.goals.Add(new GoalData { goalType = GoalType.ReachGoal });
        }
        public void SaveLevel(string savePath, bool killAllActive)
        {
            LevelData levelData = new();
            SaveTiles(levelData);
            SavePrefabs(levelData);
            SaveSpawners(levelData);
            SaveWorldBorder(levelData);
            SaveGoals(levelData, killAllActive);
            SaveChests(levelData);
            string json = JsonUtility.ToJson(levelData, false);
            _savePath = PathBuilder(savePath);
            Debug.Log($"Saved to: {_savePath}");
            File.WriteAllText(_savePath, json);
        }
        private void SaveChests(LevelData levelData)
        {
            foreach (Chest chest in FindObjectsByType<Chest>(FindObjectsSortMode.None))
            {
                if (chest == null) continue;
                Transform t = chest.transform;
                BaseWeapon weapon = chest.GetWeaponPrefab();
                levelData.chests.Add(new ChestData
                {
                    prefabName = chest.gameObject.name.Replace("(Clone)", "").Trim(),
                    x = t.position.x, y = t.position.y, z = t.position.z,
                    rotX = t.rotation.x, rotY = t.rotation.y, rotZ = t.rotation.z, rotW = t.rotation.w,
                    weaponPrefabName = weapon != null ? weapon.name : ""
                });
            }
        }
        #endregion
        #region level restoration
        public void SaveOriginalState()
        {
            _originalState = new LevelData();
            SaveTiles(_originalState);
            SavePrefabs(_originalState);
            SaveSpawners(_originalState);
            SaveGoals(_originalState, _goalToggle.isOn);
            SaveChests(_originalState);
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
            try {
                levelData = JsonUtility.FromJson<LevelData>(json);
                if (levelData == null) {
                    _messageObj.Show("[Error] Level file is corrupted");
                    return;
                }
            }
            catch
            {
                _messageObj.Show("[Error] Level file is corrupted");
                return;
            }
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
            _levelBuilder.BuildChests(levelData.chests);
            var managerObj = FindFirstObjectByType<LevelGoalManager>()?.gameObject;
            if(managerObj != null)
                _levelBuilder.BuildGoals(levelData.goals);
            _goalToggle.isOn = levelData.goals.Any(goal => goal.goalType == GoalType.KillAllEnemies);
        }
        private void DestroyAllLevelObjects()
        {
            foreach (LevelObject obj in FindObjectsByType<LevelObject>(FindObjectsSortMode.None))
                Destroy(obj.gameObject);
            _loadingPrefabs?.Clear();
        }
        public void InitSaveLoad(Tilemap tilemap, GroundTile[] tiles, GameObject[] prefabs, List<GameObject> 
            placedPrefabs, BaseEnemy[] enemies, BaseWeapon[] weapons, EditorContext context)
        {
            this._tilemap = tilemap;
            _loadingPrefabs = placedPrefabs;
            _levelBuilder = new LevelBuilder(tilemap, tiles, prefabs, enemies, weapons, context);
        }
        private IEnumerator CheckForAutoLoad()
        {
            yield return new WaitForEndOfFrame();
            if (string.IsNullOrEmpty(LevelMainMenu.LevelToLoad)) yield break;
            string levelName = LevelMainMenu.LevelToLoad;
            LevelMainMenu.LevelToLoad = "";
            LoadLevel(levelName);
        }
    }
}