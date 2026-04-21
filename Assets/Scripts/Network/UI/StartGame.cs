using System.IO;
using Game;
using Mirror;
using TMPro;
using UnityEngine;

namespace Network.UI
{
    public class StartGame : MonoBehaviour
    {
        [SerializeField] private NetworkManagerGame networkManager;
        [SerializeField] private TMP_InputField mapInputField;
        [SerializeField] private PlainMessage errorPlainMessage;

        public void Start()
        {
            networkManager = FindFirstObjectByType<NetworkManagerGame>();
        }
        public void StartTheGame()
        {
            if (!NetworkServer.active) return;
            if(!networkManager.allPlayersReady) return;
            
            string levelName = mapInputField.text.Trim();
            if (string.IsNullOrEmpty(levelName))
            {
                errorPlainMessage.Show("[Warning] Level input is empty");
                return;
            }
            string levelPath = Path.Combine(Application.dataPath, "Levels", levelName + ".json");
            if (!File.Exists(levelPath))
            {
                errorPlainMessage.Show("[Warning] Level doesn't exist in the Level Folder");
                return;
            }
            networkManager.SetPendingLevel(levelName);
            networkManager.StartGame();
        }

        public void StartCampaign()
        {
            if (!NetworkServer.active) return;
            if(!networkManager.allPlayersReady) return;
            NetworkManagerGame manager = FindFirstObjectByType<NetworkManagerGame>();
            manager.StartCampaign();
        }
    }
}