using Mirror;
using UnityEngine;

namespace Network
{
    public class AplicatationQuit : MonoBehaviour
    {
        private void OnApplicationQuit()
        {
            if (NetworkServer.active)
                NetworkManager.singleton.StopHost();
            else if (NetworkClient.isConnected)
                NetworkManager.singleton.StopClient();
#if !UNITY_EDITOR
Application.Quit();
System.Diagnostics.Process.GetCurrentProcess().Kill();
#endif
        }
    }
}