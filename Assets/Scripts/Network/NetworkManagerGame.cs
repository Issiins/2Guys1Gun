using System.Collections;
using System.Collections.Generic;
using BaseScripts;
using Entity.Enemy;
using Mirror;
using Network;
using PlayerScripts;
using UnityEngine;


namespace Network
{
    public class NetworkManagerGame : NetworkRoomManager
    {
        [SerializeField] private BaseWeapon gunPrefab;
        [SerializeField] private BaseEnemy alien;

        private List<WeaponTransfer> _playersWeaponTransfer = new();
        private List<GameObject> _players = new();

        public BaseWeapon GunPrefab => gunPrefab;
        public BaseEnemy Alien => alien;

        // Called when each player is spawned in game scene
        public override bool OnRoomServerSceneLoadedForPlayer(NetworkConnectionToClient conn, GameObject roomPlayer, GameObject gamePlayer)
        {
            var spawnHandler = GetComponent<NetworkStartGame>();
            spawnHandler.HandlePlayerSpawn(conn, gamePlayer, _players, _playersWeaponTransfer);
            return true;
        }
        
        public override void OnServerSceneChanged(string sceneName)
        {
            base.OnServerSceneChanged(sceneName);
            if (sceneName == GameplayScene)
            {
                GetComponent<NetworkScene>().OnSceneChanged();
            }
        }

        public override void OnRoomClientSceneChanged()
        {
            if (NetworkServer.active) return;

            if (networkSceneName != GameplayScene) return;
            GetComponent<NetworkScene>().OnSceneChanged();
            GetComponent<NetworkStartGame>().TryAssignCameras();
        }
        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            base.OnServerConnect(conn);
            if (numPlayers >= maxConnections)
                conn.Disconnect();
        }

        public override void OnStopHost()
        {
            base.OnStopHost();
            _players.Clear();
            _playersWeaponTransfer.Clear();
        }

        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            _players.Clear();
            _playersWeaponTransfer.Clear();
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            if (conn.identity is not null)
                _players.Remove(conn.identity.gameObject);
            base.OnServerDisconnect(conn);
        }
        
        public void StartGame()
        {
            ServerChangeScene(GameplayScene);
        }
        public override void OnRoomServerPlayersReady(){} // override, so the game won't start immediatly after both players are ready.
    }
}
