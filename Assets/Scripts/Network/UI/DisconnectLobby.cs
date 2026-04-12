using Mirror;
using UnityEngine;

namespace Network.UI
{
    public class DisconnectLobby : MonoBehaviour
    {
        public void Disconnect()
        {
            if (NetworkServer.active)
                NetworkManager.singleton.StopHost();
            else
                NetworkManager.singleton.StopClient();
            NetworkClient.Disconnect();
        }
    }
}