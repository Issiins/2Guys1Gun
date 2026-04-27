using Game;
using UnityEngine;
using Mirror;

namespace Network.UI
{
    public class HostLobby : MonoBehaviour
    {
        [SerializeField] private NetworkManagerGame networkManagerLobby;

        public void HostGame()
        {
            UIManager.ShowLoading("Creating lobby...");
            networkManagerLobby.StartEdgegapHost();
        }
    }
}

