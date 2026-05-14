using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using PlayerScripts;
using BaseScripts;
using Entity;
using Game;
using LevelEditor.GameLoading;

namespace Network
{
    public class NetworkStartGame : MonoBehaviour
    {
        [SerializeField] private RuntimeAnimatorController leftPlayerAnimator;
        [SerializeField] private RuntimeAnimatorController rightPlayerAnimator;
        private NetworkManagerGame _manager;
        private NetworkScene _sceneHandler;
        private NetworkCamera _camera;
        private WorldBounds _leftWorldBounds;
        private WorldBounds _rightWorldBounds;
        private readonly Dictionary<NetworkConnectionToClient, int> _playerSpawnIndex = new();

        private void Awake()
        {
            _manager = GetComponent<NetworkManagerGame>();
            _sceneHandler = GetComponent<NetworkScene>();
            _camera = GetComponent<NetworkCamera>();
        }
        private void OnEnable()
        {
            _leftWorldBounds = null;
            _rightWorldBounds = null;
            GameplayLevelLoader.OnClientLevelLoaded += OnClientLevelReady;
        }
        private void OnDisable()
        {
            GameplayLevelLoader.OnClientLevelLoaded -= OnClientLevelReady;
        }
        public void OnGameplaySceneLoaded()
        {
            FindWorldBorderObjects();
        }
        private void FindWorldBorderObjects()
        {
            foreach (var wb in FindObjectsByType<WorldBounds>(FindObjectsSortMode.None))
            {
                if (wb.gameObject.name.ToLower().Contains("left"))
                    _leftWorldBounds = wb;
                else if (wb.gameObject.name.ToLower().Contains("right"))
                    _rightWorldBounds = wb;
            }
        }
        public void HandlePlayerSpawn(NetworkConnectionToClient conn, GameObject gamePlayer, List<GameObject> players, List<WeaponTransfer> weaponTransfers)
        {
            if (_sceneHandler.LeftSpawn == null || _sceneHandler.RightSpawn == null)
                _sceneHandler.OnSceneChanged();
            var (spawnPoint, camera) = GetSpawnData(players.Count);
            _playerSpawnIndex[conn] = players.Count;
            gamePlayer.transform.position = spawnPoint.position;
            gamePlayer.transform.rotation = spawnPoint.rotation;
            Player playerScript = gamePlayer.GetComponent<Player>();
            if (playerScript != null)
            {
                int sideIndex = (players.Count == 0) ? 0 : 1;
                playerScript.SetPlayerSide(sideIndex);
            }
            players.Add(gamePlayer);
            NetworkServer.Spawn(gamePlayer, conn);
            camera.SetTarget(gamePlayer.transform);
            WeaponTransfer weaponTransfer = gamePlayer.GetComponentInChildren<WeaponTransfer>();
            if (weaponTransfer is null) return;
            weaponTransfers.Add(weaponTransfer);

            switch (players.Count)
            {
                case 1:
                    SpawnGunForPlayer(weaponTransfer, gamePlayer, players);
                    break;
                case 2:
                    OnBothPlayersJoined(weaponTransfers, players);
                    break;
            }
        }
        private (Transform spawnPoint, CamaraFollower camera) GetSpawnData(int playerCount)
        {
            return playerCount == 0
                ? (_sceneHandler.LeftSpawn, _sceneHandler.LeftCamera)
                : (_sceneHandler.RightSpawn, _sceneHandler.RightCamera);
        }
        private void SpawnGunForPlayer(WeaponTransfer slot, GameObject player, List<GameObject> players)
        {
            BaseWeapon gun = Instantiate(_manager.GunPrefab, slot.transform.position, slot.transform.rotation);
            NetworkIdentity playerIdentity = player.GetComponent<NetworkIdentity>();
            NetworkServer.Spawn(gun.gameObject, playerIdentity.connectionToClient);
            gun.ServerSetOwner(playerIdentity, player.GetComponentInChildren<InputHandler>());
        }
        private void OnBothPlayersJoined(List<WeaponTransfer> weaponTransfers, List<GameObject> players)
        {
            SetWeaponTransfers(weaponTransfers);
        }
        private void SetWeaponTransfers(List<WeaponTransfer> weaponTransfers)
        {
            if (weaponTransfers.Count != 2) return;
            weaponTransfers[0].SetWeaponSlot(weaponTransfers[1]);
            weaponTransfers[1].SetWeaponSlot(weaponTransfers[0]);
        }
        private IEnumerator AssignCamerasCoroutine()
        {
            yield return new WaitForSeconds(0.3f);
            yield return new WaitUntil(() => _camera.TryAssignCamerasToPlayers());
        }
        public void OnServerLevelReady()
        {
            FindWorldBorderObjects();
            AssignBoundsTocameras();
            RepositionPlayersToSpawns();
            UIManager.HideLoading();
        }
        private void OnClientLevelReady()
        {
            _sceneHandler.OnSceneChanged();
            FindWorldBorderObjects();
            AssignBoundsTocameras();
            StartCoroutine(AssignCamerasCoroutine());
            StartCoroutine(SetupCompleteSequence());
        }

        private void AssignBoundsTocameras()
        {
            if (_leftWorldBounds != null)
                _sceneHandler.LeftCamera.SetBounds(_leftWorldBounds);
            if (_rightWorldBounds != null)
                _sceneHandler.RightCamera.SetBounds(_rightWorldBounds);
        }
        public void RestartGame()
        {
            if (!NetworkServer.active) return;
            var loader = FindFirstObjectByType<GameplayLevelLoader>();
            loader?.LoadLevel(_manager.CurrentLevelName, _manager.LevelSubfolder);
            DeathScreenManager.Instance?.RpcHideDeathScreen();
        }
        private void RepositionPlayersToSpawns()
        {
            foreach (var player in FindObjectsByType<Player>(FindObjectsSortMode.None))
            {
                var netIdentity = player.GetComponent<NetworkIdentity>();
                var conn = netIdentity.connectionToClient;
                var weapon = player.GetComponentInChildren<BaseWeapon>();
                weapon?.ResetAmmo();
                if (conn == null) continue;
                if (!_playerSpawnIndex.TryGetValue(conn, out var index)) continue;
                var rb = player.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                    rb.simulated = false; 
                }
                var playerHealthManager = player.GetComponent<HealthManager>();
                playerHealthManager.Heal(playerHealthManager.GetMaxHealth());
                Transform spawnPoint = index == 0 ? _sceneHandler.LeftSpawn : _sceneHandler.RightSpawn;
                player.transform.position = spawnPoint.position;
                var netTransform = player.GetComponent<NetworkTransformBase>();
                netTransform?.RpcTeleport(spawnPoint.position, spawnPoint.rotation);
                if (rb != null) rb.simulated = true; 
                player.RpcRevive();
            }
        }
        public void ReturnToLobby()
        {
            if (!NetworkServer.active) return;
            _playerSpawnIndex.Clear();
            _manager.ServerChangeScene(_manager.RoomScene);
        }
        private IEnumerator SetupCompleteSequence()
        {
            yield return new WaitForSeconds(0.5f);
            UIManager.HideLoading();
        }
    }
}