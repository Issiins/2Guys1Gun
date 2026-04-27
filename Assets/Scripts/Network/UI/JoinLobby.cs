using Game;
using UnityEngine;
using Mirror;
using TMPro;

namespace Network.UI
{
    public class JoinLobby : MonoBehaviour
    {
        [SerializeField] private NetworkManagerGame networkManager;
        [SerializeField] private TMP_InputField roomCode;
        
        public void JoinGame()
        {
            if (NetworkClient.active) return;
            UIManager.ShowLoading("Joining lobby...");
            networkManager.StartEdgegapClient(roomCode.text);
        }
    }
}