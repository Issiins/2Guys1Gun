using UnityEngine;
using Mirror;
using TMPro;

namespace Network.UI
{
    public class JoinLobby : MonoBehaviour
    {
        [SerializeField] private NetworkManagerGame networkManager;
        [SerializeField] private TMP_InputField ipInputField;
        
        public void JoinGame()
        {
            if (NetworkClient.active) return;
            string ip =  ipInputField.text.Trim();
            if (string.IsNullOrEmpty(ip)) 
                ip = "localhost";

            networkManager.networkAddress = ip;
            networkManager.StartClient();
        }
    }
}