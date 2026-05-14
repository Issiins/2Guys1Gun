using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;
using System.IO;
using BaseScripts;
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
        [SerializeField] private BaseWeapon[] _availableWeapons;
        [SerializeField] private GameObject midWall;

        [Header("World Border References")]
        [SerializeField] private WorldBounds leftWorldBounds;
        [SerializeField] private WorldBounds rightWorldBounds;
        [SerializeField] private NodeGenerator nodeGenerator;

        [SyncVar] private string _levelJson;
        private LevelBuilder _levelBuilder;
        private LevelGoalManager _goalManager;
        public static System.Action OnClientLevelLoaded;
        public static System.Action<GameplayLevelLoader> OnLoaderReady;
        private PlainMessage _messageObject;

        private void Awake()
        {
            _levelBuilder = new LevelBuilder(_tilemap, _availableTiles, _availablePrefabs, _availableEnemies, _availableWeapons);
            _goalManager = FindFirstObjectByType<LevelGoalManager>();
            _messageObject = FindFirstObjectByType<PlainMessage>(FindObjectsInactive.Include);
        }

        private void Start()
        {
            if (isServer)
                OnLoaderReady?.Invoke(this);
        }

        [Server]
        public void LoadLevel(string levelName, string subfolder = null)
        {
            if (_goalManager != null) _goalManager.ClearGoals();
            ClearServerLevel();
            string baseFolder = Path.Combine(Application.dataPath, "Levels");
            string folder = string.IsNullOrEmpty(subfolder) ? baseFolder : Path.Combine(baseFolder, subfolder);
            string levelPath = Path.Combine(folder, levelName + ".json");
            if (!File.Exists(levelPath)) return;
            string json = File.ReadAllText(levelPath);
            LevelData levelData;
            try {
                levelData = JsonUtility.FromJson<LevelData>(json);
                if (levelData == null) {
                    _messageObject.Show("[Error] Level file is corrupted");
                    return;
                }
            }
            catch
            {
                _messageObject.Show("[Error] Level file is corrupted");
                return;
            }
            _levelJson = json;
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
            var loadedChests = _levelBuilder.BuildChests(levelData.chests);
            SpawnObjects(loadedPrefabs);
            SpawnObjects(loadedSpawners);
            SpawnObjects(loadedChests);
            SetupDividedWorldBorders(levelData.worldBounds.x, levelData.worldBounds.y);
            SetWall();
            nodeGenerator?.GenerateNodes();
            StartCoroutine(FinalizeLevel(levelData.goals));
        }
        [Server]
        private void SetupLevelGoals(List<GoalData> goals)
        {
            if (_goalManager == null) return;

            foreach (var data in goals)
            {
                if (data.goalType != GoalType.KillAllEnemies) continue;
                var killGoal = _goalManager.GetComponent<KillAllEnemiesGoal>();
                if (killGoal == null)
                    killGoal = _goalManager.gameObject.AddComponent<KillAllEnemiesGoal>();
                _goalManager.RegisterGoal(killGoal);
            }
        }
        private IEnumerator FinalizeLevel(List<GoalData> goals)
        {
            yield return null;
            SetupLevelGoals(goals);
            HideSpawnpoints();
            var networkScene = FindFirstObjectByType<NetworkScene>();
            if (networkScene != null)
                networkScene.OnSceneChanged();
            FindFirstObjectByType<NetworkStartGame>()?.OnServerLevelReady();
            string goalsStr = BuildGoalMessage();
            yield return new WaitForSeconds(1f); RpcShowGoals(goalsStr);
        }
        private string BuildGoalMessage()
        {
            bool hasKillGoal = false;
            bool hasReachGoal = false;
            foreach (var goal in _goalManager.Goals)
            {
                switch (goal)
                {
                    case KillAllEnemiesGoal:
                        hasKillGoal = true;
                        break;
                    case ReachGoalZone:
                        hasReachGoal = true;
                        break;
                }
            }
            var sb = new System.Text.StringBuilder("Level goals: ");
            bool first = true;
            if (hasKillGoal)
            {
                sb.Append("Eliminate all enemies");
                first = false;
            }
            if (!hasReachGoal) return sb.ToString();
            if (!first) sb.Append(" & ");
            sb.Append("Reach the goals");
            return sb.ToString();
        }
        [ClientRpc]
        private void RpcShowGoals(string message)
        {
            if (_messageObject == null) return;
            _messageObject.Show(message);
        }
        private void BuildLevelClient(LevelData levelData)
        {
            _levelBuilder.ClearTiles();
            _levelBuilder.PlaceTiles(levelData.tiles);
            SetupDividedWorldBorders(levelData.worldBounds.x, levelData.worldBounds.y);
            SetWall();
            nodeGenerator?.GenerateNodes();
            HideSpawnpoints();
            OnClientLevelLoaded?.Invoke();
        }

        private void HideSpawnpoints()
        {
            foreach (var spawnPoint in GameObject.FindGameObjectsWithTag("SpawnPoint"))
                spawnPoint.GetComponent<SpriteRenderer>().enabled = false;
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