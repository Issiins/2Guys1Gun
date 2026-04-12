using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using PlayerScripts;
using BaseScripts;
using Entity.Enemy;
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
        private bool _isInGameplayScene = false;

        private void Awake()
        {
            _manager = GetComponent<NetworkManagerGame>();
            _sceneHandler = GetComponent<NetworkScene>();
            _camera = GetComponent<NetworkCamera>();
        }
        private void OnEnable()
        {
            _isInGameplayScene = false;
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
            _isInGameplayScene = true;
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
            // position the already-spawned player
            gamePlayer.transform.position = spawnPoint.position;
            gamePlayer.transform.rotation = spawnPoint.rotation;
            players.Add(gamePlayer);
            camera.SetTarget(gamePlayer.transform);
            NetworkServer.Spawn(gamePlayer, conn);
            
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
        public void TryAssignCameras()
        {
            StartCoroutine(AssignCamerasCoroutine());
        }
        private IEnumerator AssignCamerasCoroutine()
        {
            while (!_camera.TryAssignCamerasToPlayers())
            {
                yield return new WaitForSeconds(0.5f);
            }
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
    }
}