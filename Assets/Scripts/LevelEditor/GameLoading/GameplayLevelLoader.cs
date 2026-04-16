using Mirror;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Entity;
using Entity.Enemy;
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

        [Header("Scene References")]
        private NetworkScene  _networkScene;

        [Header("World Border References")]
        [SerializeField] private WorldBounds leftWorldBounds;
        [SerializeField] private WorldBounds rightWorldBounds;
        [SerializeField] private NodeGenerator nodeGenerator;

        [SyncVar] private string _levelJson;
        private bool _levelBuilt = false;
        private Dictionary<string, GroundTile> _tileCache;
        private Dictionary<string, GameObject> _prefabCache;
        
        public static System.Action OnClientLevelLoaded;
        public static System.Action<GameplayLevelLoader> OnLoaderReady;
        private void Awake()
        {
            BuildCaches();
        }
        private void Start()
        {
            if (isServer)
                OnLoaderReady?.Invoke(this);
        }
        private void BuildCaches()
        {
            _tileCache = new Dictionary<string, GroundTile>();
            foreach (GroundTile tile in _availableTiles)
                _tileCache.TryAdd(tile.tileID, tile);

            _prefabCache = new Dictionary<string, GameObject>();
            foreach (GameObject prefab in _availablePrefabs)
                _prefabCache.TryAdd(prefab.name, prefab);
        }

        [Server]
        public void LoadLevel(string levelName)
        {
            string levelPath = Path.Combine(Application.dataPath, "Levels", levelName + ".json");
            if (!File.Exists(levelPath))
            {
                Debug.LogError($"Level not found: {levelPath}");
                return;
            }
            string json = File.ReadAllText(levelPath);
            _levelJson = json;
            LevelData levelData = JsonUtility.FromJson<LevelData>(json);
            BuildLevelFromData(levelData);
            RpcLoadLevelOnClients(json);
        }

        [ClientRpc]
        private void RpcLoadLevelOnClients(string json)
        {
            if (isServer) return;
            LevelData levelData = JsonUtility.FromJson<LevelData>(json);
            BuildLevelOnClient(levelData);
        }


        private void BuildLevelFromData(LevelData levelData)
        {
            ClearLevel();
            foreach (var tileData in levelData.tiles)
            {
                if (!_tileCache.TryGetValue(tileData.tileID, out GroundTile tile)) continue;
                _tilemap.SetTile(new Vector3Int(tileData.x, tileData.y, 0), tile);
            }
            foreach (PrefabData data in levelData.prefabs)
            {
                if (!_prefabCache.TryGetValue(data.prefabName, out GameObject prefab)) continue;
                GameObject instance = Instantiate(prefab,
                    new Vector3(data.x, data.y, data.z),
                    new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW));
                NetworkServer.Spawn(instance);
            }
            foreach (SpawnerData data in levelData.spawners)
            {
                if (!_prefabCache.TryGetValue(data.prefabName, out GameObject prefab)) continue;
                GameObject instance = Instantiate(prefab,
                    new Vector3(data.x, data.y, data.z),
                    new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW));

                Spawner spawner = instance.GetComponent<Spawner>();
                if (spawner != null)
                {
                    spawner.SetSpawnrate(data.spawnRate);
                    spawner.SetEnemy(data.enemyPrefab.GetComponent<BaseEnemy>());
                }
                spawner?.GetHealthManager()?.UpdateMaxHealth(data.health);
                NetworkServer.Spawn(instance);
            }
            SetupDividedWorldBorders(levelData.worldBounds.x, levelData.worldBounds.y);
            nodeGenerator?.GenerateNodes();
            var networkScene = FindFirstObjectByType<NetworkScene>();
            if (networkScene != null)
                networkScene.OnSceneChanged();
            else
                Debug.LogError("NetworkScene not found!");
            
            FindFirstObjectByType<NetworkStartGame>()?.OnServerLevelReady();
        }
        public override void OnStartClient()
        {
            base.OnStartClient();
            if (isServer) return;
            if (string.IsNullOrEmpty(_levelJson)) return;
            LevelData levelData = JsonUtility.FromJson<LevelData>(_levelJson);
            BuildLevelOnClient(levelData);
        }
        private void BuildLevelOnClient(LevelData levelData)
        {
            if (_levelBuilt) return;
            _levelBuilt = true;
            _tilemap.ClearAllTiles();

            foreach (var tileData in levelData.tiles)
            {
                if (!_tileCache.TryGetValue(tileData.tileID, out GroundTile tile))
                {
                    continue;
                }
                _tilemap.SetTile(new Vector3Int(tileData.x, tileData.y, 0), tile);
            }
        
            SetupDividedWorldBorders(levelData.worldBounds.x, levelData.worldBounds.y);
            nodeGenerator?.GenerateNodes();
            OnClientLevelLoaded?.Invoke();
        }
        private void SetupDividedWorldBorders(float fullWidth, float fullHeight)
        {
            if (leftWorldBounds == null || rightWorldBounds == null)
            {
                return;
            }
            leftWorldBounds.transform.position = new Vector3(-fullWidth / 2f, 0, 0);
            leftWorldBounds.SetSize(new Vector2(fullWidth, fullHeight));
            rightWorldBounds.transform.position = new Vector3(fullWidth / 2f, 0, 0);
            rightWorldBounds.SetSize(new Vector2(fullWidth, fullHeight));
        }

        private void ClearLevel()
        {
            if (_tilemap != null)
                _tilemap.ClearAllTiles();

            foreach (LevelObject netObj in FindObjectsByType<LevelObject>(FindObjectsSortMode.None))
            {
                if (netObj != null && netObj.gameObject.scene.IsValid())
                    NetworkServer.Destroy(netObj.gameObject);
            }
        }
    }
}