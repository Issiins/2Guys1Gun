using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using PlayerScripts;
using BaseScripts;
using Entity.Enemy;
using Game;
using LevelEditor.GameLoading;
using Unity.VisualScripting;

namespace Network
{
      public class NetworkStartGame : MonoBehaviour
    {
        private NetworkManagerGame _manager;
        private NetworkScene _sceneHandler;
        private NetworkCamera _camera;
        private WorldBounds _leftWorldBounds;
        private WorldBounds _rightWorldBounds;
        private readonly Dictionary<NetworkConnectionToClient, Transform> _playerSpawnPoints = new();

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
            var allBounds = FindObjectsByType<WorldBounds>(FindObjectsSortMode.None);

            foreach (var wb in allBounds)
            {
                if (wb.gameObject.name.Contains("Left") || wb.gameObject.name.ToLower().Contains("left"))
                    _leftWorldBounds = wb;
                else if (wb.gameObject.name.Contains("Right") || wb.gameObject.name.ToLower().Contains("right"))
                    _rightWorldBounds = wb;
            }
        }
        public void HandlePlayerSpawn(NetworkConnectionToClient conn, GameObject gamePlayer, List<GameObject> players, List<WeaponTransfer> weaponTransfers)
        {
            var (spawnPoint, camera) = GetSpawnData(players.Count);
            _playerSpawnPoints[conn] = spawnPoint;
            gamePlayer.transform.position = spawnPoint.position;
            gamePlayer.transform.rotation = spawnPoint.rotation;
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
        private void TryAssignCameras()
        {
            StartCoroutine(AssignCamerasCoroutine());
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
        }
        private void OnClientLevelReady()
        {
            _sceneHandler.OnSceneChanged();
            FindWorldBorderObjects();
            AssignBoundsTocameras();
            TryAssignCameras();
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
            string levelToLoad = _manager.CurrentLevelName;
            var loader = FindFirstObjectByType<GameplayLevelLoader>();
            loader?.LoadLevel(levelToLoad);

            foreach (var player in FindObjectsByType<Player>(FindObjectsSortMode.None))
                player.RpcRevive();

            RepositionPlayersToSpawns();
            DeathScreenManager.Instance?.RpcHideDeathScreen();
        }
        private void RepositionPlayersToSpawns()
        {
            foreach (var player in FindObjectsByType<Player>(FindObjectsSortMode.None))
            {
                var conn = player.GetComponent<NetworkIdentity>().connectionToClient;
                if (!_playerSpawnPoints.TryGetValue(conn, out var spawnPoint)) continue;

                player.transform.position = spawnPoint.position;
                player.transform.rotation = spawnPoint.rotation;

                var netTransform = player.GetComponent<NetworkTransformBase>();
                netTransform?.RpcTeleport(spawnPoint.position, spawnPoint.rotation);
            }
        }
        public void ReturnToLobby()
        {
            if (!NetworkServer.active) return;
            _manager.ServerChangeScene(_manager.RoomScene);
        }

    }
}