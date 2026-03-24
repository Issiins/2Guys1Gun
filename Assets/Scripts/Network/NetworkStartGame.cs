using System.Collections.Generic;
using UnityEngine;
using Mirror;
using PlayerScripts;
using BaseScripts;
using Entity.Enemy;

namespace Network
{
      public class NetworkStartGame : MonoBehaviour
    {
        private NetworkManagerGame _manager;
        private NetworkScene _sceneHandler;

        private void Awake()
        {
            _manager = GetComponent<NetworkManagerGame>();
            _sceneHandler = GetComponent<NetworkScene>();
        }

        public void HandlePlayerSpawn(NetworkConnectionToClient conn, List<GameObject> players, List<WeaponTransfer> weaponTransfers)
        {
            var (spawnPoint, camera) = GetSpawnData(players.Count);
            
            GameObject player = Instantiate(_manager.playerPrefab, spawnPoint.position, spawnPoint.rotation);
            players.Add(player);
            camera.SetTarget(player.transform);
            NetworkServer.AddPlayerForConnection(conn, player);

            WeaponTransfer weaponTransfer = player.GetComponentInChildren<WeaponTransfer>();
            if (weaponTransfer is null) return;

            weaponTransfers.Add(weaponTransfer);

            switch (players.Count)
            {
                case 1:
                    SpawnGunForPlayer(weaponTransfer, player, players);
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
            NetworkServer.Spawn(gun.gameObject);
            NetworkIdentity playerIdentity = players[0].GetComponent<NetworkIdentity>();
            gun.ServerSetOwner(playerIdentity, player.GetComponentInChildren<InputHandler>());
        }

        private void OnBothPlayersJoined(List<WeaponTransfer> weaponTransfers, List<GameObject> players)
        {
            SetWeaponTransfers(weaponTransfers);
            SpawnEnemy();
        }

        private void SpawnEnemy()
        {
            BaseEnemy enemy = Instantiate(_manager.Alien, _manager.Alien.transform.position, _manager.Alien.transform.rotation);
            NetworkServer.Spawn(enemy.gameObject);
        }

        private void SetWeaponTransfers(List<WeaponTransfer> weaponTransfers)
        {
            if (weaponTransfers.Count != 2) return;
            weaponTransfers[0].SetWeaponSlot(weaponTransfers[1]);
            weaponTransfers[1].SetWeaponSlot(weaponTransfers[0]);
        }
    }
}