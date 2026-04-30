using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;
using System.IO;
using Entity.Enemy;
using Game;
using Game.Level;
using LevelEditor.IO;
using LevelEditor.IO.Data;
using LevelEditor.Tiles;
using UnityEngine.Tilemaps;
using Network;

namespace LevelEditor.GameLoading
{
    public class GameplayLevelLoader : NetworkBehaviour
    {
        [Header("Level References")]
        [SerializeField] private Tilemap _tilemap;
        [SerializeField] private GroundTile[] _availableTiles;
        [SerializeField] private GameObject[] _availablePrefabs;
        [SerializeField] private BaseEnemy[] _availableEnemies;
        [SerializeField] private GameObject midWall;

        [Header("World Border References")]
        [SerializeField] private WorldBounds leftWorldBounds;
        [SerializeField] private WorldBounds rightWorldBounds;
        [SerializeField] private NodeGenerator nodeGenerator;

        [SyncVar] private string _levelJson;
        private LevelBuilder _levelBuilder;
        public static System.Action OnClientLevelLoaded;
        public static System.Action<GameplayLevelLoader> OnLoaderReady;

        private void Awake()
        {
            _levelBuilder = new LevelBuilder(_tilemap, _availableTiles, _availablePrefabs, _availableEnemies);
        }

        private void Start()
        {
            if (isServer)
                OnLoaderReady?.Invoke(this);
        }

        [Server]
        public void LoadLevel(string levelName)
        {
            var goalManager = FindFirstObjectByType<LevelGoalManager>();
            if (goalManager != null) goalManager.ClearGoals();
            ClearServerLevel();
            string levelPath = Path.Combine(Application.dataPath, "Levels", levelName + ".json");
            if (!File.Exists(levelPath)) return;
            string json = File.ReadAllText(levelPath);
            _levelJson = json;
            LevelData levelData = JsonUtility.FromJson<LevelData>(json);
            BuildLevelServer(levelData);
            RpcBuildLevelClient(json);
        }

        [ClientRpc]
        private void RpcBuildLevelClient(string json)
        {
            if (isServer) return;
            BuildLevelClient(JsonUtility.FromJson<LevelData>(json));
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            if (isServer || string.IsNullOrEmpty(_levelJson)) return;
            BuildLevelClient(JsonUtility.FromJson<LevelData>(_levelJson));
        }

        private void BuildLevelServer(LevelData levelData)
        {
            _levelBuilder.PlaceTiles(levelData.tiles);
            var loadedPrefabs = _levelBuilder.BuildPrefabs(levelData.prefabs);
            var loadedSpawners = _levelBuilder.BuildSpawners(levelData.spawners);
            SpawnObjects(loadedPrefabs);
            SpawnObjects(loadedSpawners);
            SetupDividedWorldBorders(levelData.worldBounds.x, levelData.worldBounds.y);
            SetWall();
            nodeGenerator?.GenerateNodes();
            StartCoroutine(FinalizeLevel(levelData.goals));
        }
        [Server]
        private void SetupLevelGoals(List<GoalData> goals)
        {
            var goalManager = FindFirstObjectByType<LevelGoalManager>();
            if (goalManager == null) return;

            foreach (var data in goals)
            {
                if (data.goalType != GoalType.KillAllEnemies) continue;
                var killGoal = goalManager.GetComponent<KillAllEnemiesGoal>();
                if (killGoal == null)
                    killGoal = goalManager.gameObject.AddComponent<KillAllEnemiesGoal>();
                goalManager.RegisterGoal(killGoal);
            }
        }
        private IEnumerator FinalizeLevel(List<GoalData> goals)
        {
            yield return null;
            SetupLevelGoals(goals);
            var networkScene = FindFirstObjectByType<NetworkScene>();
            if (networkScene != null)
                networkScene.OnSceneChanged();
            FindFirstObjectByType<NetworkStartGame>()?.OnServerLevelReady();
        }
        private void BuildLevelClient(LevelData levelData)
        {
            _levelBuilder.ClearTiles();
            _levelBuilder.PlaceTiles(levelData.tiles);
            SetupDividedWorldBorders(levelData.worldBounds.x, levelData.worldBounds.y);
            SetWall();
            nodeGenerator?.GenerateNodes();
            OnClientLevelLoaded?.Invoke();
        }
        private void SpawnObjects(List<GameObject> objects)
        {
            foreach (var instance in objects)
                NetworkServer.Spawn(instance);
        }
        private void SetupDividedWorldBorders(float fullWidth, float fullHeight)
        {
            if (leftWorldBounds == null || rightWorldBounds == null) return;
            leftWorldBounds.transform.position = new Vector3(-fullWidth / 2f, 0, 0);
            leftWorldBounds.SetSize(new Vector2(fullWidth, fullHeight));
            rightWorldBounds.transform.position = new Vector3(fullWidth / 2f, 0, 0);
            rightWorldBounds.SetSize(new Vector2(fullWidth, fullHeight));
        }
        [ClientRpc]
        private void RpcToggleLoading(bool show, string msg)
        {
            if (isServer) return;
            if (show)
                UIManager.ShowLoading(msg);
            else
                UIManager.HideLoading();
        }
        [Server]
        private void ClearServerLevel()
        {
            _levelBuilder.ClearTiles();
            foreach (var netObj in FindObjectsByType<LevelObject>(FindObjectsSortMode.None))
                if (netObj is not null && netObj.gameObject.scene.IsValid())
                    NetworkServer.Destroy(netObj.gameObject);
        }
        private void SetWall()
        {
            GameObject wall = Instantiate(midWall, Vector3.zero, Quaternion.identity);
            float height = leftWorldBounds.transform.localScale.y;
            wall.transform.localScale = new Vector3(wall.transform.localScale.x, height, 1);
        }
    }
}