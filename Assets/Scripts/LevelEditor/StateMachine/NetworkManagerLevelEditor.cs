using Mirror;
using UnityEngine;

namespace LevelEditor.StateMachine
{
    public class NetworkManagerLevelEditor : NetworkManager
    {
        private Transform _spawnPoint;
        private CamaraFollower _camaraFollower;
        private GameObject _currentPlayer;
        public override void OnStartHost()
        {
            base.OnStartHost();
            GameObject spawnObject = GameObject.FindGameObjectWithTag("SpawnPoint");
            _camaraFollower = FindFirstObjectByType<CamaraFollower>();
            _spawnPoint = spawnObject.transform;
        }
        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            _currentPlayer = Instantiate(playerPrefab, _spawnPoint.position, _spawnPoint.rotation);
            _camaraFollower.SetTarget(_currentPlayer.transform);
            NetworkServer.AddPlayerForConnection(conn, _currentPlayer);
        }

        public override void OnStopHost()
        {
            base.OnStopHost();
            _camaraFollower.SetTarget(null);
            _currentPlayer = null;
        }

        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            _currentPlayer = null;
        }
    }
}