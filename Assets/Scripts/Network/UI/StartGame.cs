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
            if (!NetworkServer.active) return;
            networkManager.StartGame();
        } 
    }
}