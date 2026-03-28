using Mirror;
using UnityEngine;

namespace Network.UI
{
    public class StartGame : MonoBehaviour
    {
        [SerializeField] private NetworkManagerGame networkManager;

        public void Start()
        {
            networkManager = FindFirstObjectByType<NetworkManagerGame>();
        }
        public void StartTheGame()
        {
            Debug.Log($"Server active: {NetworkServer.active}, All ready: {networkManager.allPlayersReady}");
            if (!NetworkServer.active) return;
            if(!networkManager.allPlayersReady) return;
            networkManager.StartGame();
        } 
    }
}