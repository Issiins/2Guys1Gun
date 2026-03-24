using System.Collections.Generic;
using BaseScripts;
using Entity.Enemy;
using Mirror;
using PlayerScripts;
using UnityEngine;


namespace Network
{
    public class NetworkManagerGame : NetworkManager
    {
        [SerializeField] private BaseWeapon gunPrefab;
        [SerializeField] private BaseEnemy alien;
        [Scene, SerializeField] private string nameOfGameScene;
        private List<WeaponTransfer> playersWeaponTransfer = new List<WeaponTransfer>();
        private List<GameObject> players = new List<GameObject>();
        public List<GameObject> Players => players;
        public List<WeaponTransfer> PlayerWeaponTransfers => playersWeaponTransfer;
        public BaseWeapon GunPrefab => gunPrefab;
        public BaseEnemy Alien => alien;
        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            var spawnHandler = GetComponent<NetworkStartGame>();
            spawnHandler.HandlePlayerSpawn(conn, players, playersWeaponTransfer);
        }
    }
} 
