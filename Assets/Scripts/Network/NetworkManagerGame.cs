using System.Collections;
using System.Collections.Generic;
using BaseScripts;
using Entity.Enemy;
using LevelEditor.GameLoading;
using Mirror;
using Network;
using PlayerScripts;
using UnityEngine;


namespace Network
{
    public class NetworkManagerGame : NetworkRoomManager
    {
        [SerializeField] private BaseWeapon gunPrefab;

        private List<WeaponTransfer> _playersWeaponTransfer = new();
        private List<GameObject> _players = new();
        private string _pendingLevelName;
        public BaseWeapon GunPrefab => gunPrefab;
        private GameplayLevelLoader _pendingLoader;
        public override bool OnRoomServerSceneLoadedForPlayer(NetworkConnectionToClient conn, GameObject roomPlayer, GameObject gamePlayer)
        {
            var spawnHandler = GetComponent<NetworkStartGame>();
            spawnHandler.HandlePlayerSpawn(conn, gamePlayer, _players, _playersWeaponTransfer);
            return true;
        }
        private void OnEnable()
        {
            GameplayLevelLoader.OnLoaderReady += HandleLoaderReady;
        }

        private void OnDisable()
        {
            GameplayLevelLoader.OnLoaderReady -= HandleLoaderReady;
        }
        private void HandleLoaderReady(GameplayLevelLoader loader)
        {
            Debug.Log($"[HandleLoaderReady] pendingLevelName: '{_pendingLevelName}' loader: {loader}");
            if (!string.IsNullOrEmpty(_pendingLevelName))
            {
                loader.LoadLevel(_pendingLevelName);
                _pendingLevelName = null;
            }
            else
            {
                _pendingLoader = loader;
            }
        }
        public override void OnServerSceneChanged(string sceneName)
        {
            base.OnServerSceneChanged(sceneName);
            Debug.Log($"[OnServerSceneChanged] scene: {sceneName} | GameplayScene: {GameplayScene}");
            if (sceneName != GameplayScene) return;

            _pendingLevelName = "NewLevel";
            Debug.Log($"[OnServerSceneChanged] pendingLoader: {_pendingLoader}");

            if (_pendingLoader != null)
            {
                _pendingLoader.LoadLevel(_pendingLevelName);
                _pendingLevelName = null;
                _pendingLoader = null;
            }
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
