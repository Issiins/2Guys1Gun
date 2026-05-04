using Game;
using UnityEngine;
using Mirror;

namespace Network.UI
{
    public class HostLobby : MonoBehaviour
    {
        [SerializeField] private NetworkManagerGame networkManagerLobby;

        void Start()
        {
            UIManager.HideLoading();
        }
        public void HostGame()
        {
            UIManager.ShowLoading("Creating lobby...");
            networkManagerLobby.StartEdgegapHost();
        }
    }
}

