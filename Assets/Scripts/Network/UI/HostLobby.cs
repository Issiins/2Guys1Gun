using UnityEngine;
using Mirror;

namespace Network.UI
{
    public class HostLobby : MonoBehaviour
    {
        [SerializeField] private NetworkManager networkManagerLobby;

        public void HostGame()
        {
            networkManagerLobby.StartHost();
        }
    }
}

