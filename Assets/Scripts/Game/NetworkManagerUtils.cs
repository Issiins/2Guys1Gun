using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
    public static class NetworkManagerUtils
    {
        private static void StopAndDestroy()
        {
            if (NetworkManager.singleton == null) return;
        
            if (NetworkServer.active && NetworkClient.isConnected)
                NetworkManager.singleton.StopHost();
            else if (NetworkClient.isConnected)
                NetworkManager.singleton.StopClient();
            else if (NetworkServer.active)
                NetworkManager.singleton.StopServer();
            Object.Destroy(NetworkManager.singleton.gameObject);
        }
        public static void StopAndLoadScene(string sceneName)
        {
            StopAndDestroy();
            SceneManager.LoadScene(sceneName);
        }
    }
}