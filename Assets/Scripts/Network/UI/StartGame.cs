using System.Collections;
using System.IO;
using System.Collections.Generic;
using Game;
using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Network.UI
{
    public class StartGame : MonoBehaviour
    {
        [SerializeField] private NetworkManagerGame networkManager;
        [SerializeField] private TMP_Dropdown levelDropdown;
        [SerializeField] private Toggle campaignToggle;
        [SerializeField] private PlainMessage errorPlainMessage;
        private bool _isCampaign;
        private void Start()
        {
            networkManager = FindFirstObjectByType<NetworkManagerGame>();
            PopulateLevelDropdown();
            _isCampaign = true;
            campaignToggle.isOn = true;
            levelDropdown.gameObject.SetActive(!_isCampaign);
        }
        private void PopulateLevelDropdown()
        {
            string levelsPath = Path.Combine(Application.dataPath, "Levels");
            levelDropdown.ClearOptions();

            if (!Directory.Exists(levelsPath))
            {
                Directory.CreateDirectory(levelsPath);
                return;
            }

            var options = new List<string>();
            foreach (var file in Directory.GetFiles(levelsPath, "*.json"))
                options.Add(Path.GetFileNameWithoutExtension(file));

            levelDropdown.AddOptions(options);
        }
        public void OnCampaignToggled()
        {
            _isCampaign = campaignToggle.isOn;
            levelDropdown.gameObject.SetActive(!_isCampaign);
        }
        public void StartTheGame()
        {
            if (!NetworkServer.active) return;
            if (networkManager.roomSlots.Count < 2)
            {
                errorPlainMessage.Show("[Warning] Waiting for another player");
                return;
            }
            if (!networkManager.allPlayersReady)
            {
                errorPlainMessage.Show("[Warning] Not all players are ready");
                return;
            }
            
            if (levelDropdown.options.Count == 0)
            {
                errorPlainMessage.Show("[Warning] No levels found in Levels folder");
                return;
            }
            string levelName = levelDropdown.options[levelDropdown.value].text;
            string levelPath = Path.Combine(Application.dataPath, "Levels", levelName + ".json");
            if (!File.Exists(levelPath))
            {
                errorPlainMessage.Show("[Warning] Level doesn't exist in the Levels folder");
                return;
            }
            gameObject.SetActive(false);
            Debug.Log($"[StartTheGame] allPlayersReady:{networkManager.allPlayersReady} roomSlots:{networkManager.roomSlots.Count}");
            UIManager.ShowLoading("Loading level...");
            networkManager.NotifyClientsLoading();
            if (_isCampaign)
            {
                networkManager.TryStartGame(true);
                return;
            }
            networkManager.TryStartGame(false, levelName);
        }
    }
}