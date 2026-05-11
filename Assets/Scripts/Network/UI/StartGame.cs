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
        public void StartTheGame() => StartWithLevel(null);
        public void StartTutorial() => StartWithLevel("TutorialLevel");
        private void StartWithLevel(string overrideLevelName)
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
            string levelName = overrideLevelName ?? levelDropdown.options[levelDropdown.value].text;
            if (string.IsNullOrEmpty(levelName) || levelDropdown.options.Count == 0 && overrideLevelName == null)
            {
                errorPlainMessage.Show("[Warning] No levels found in Levels folder");
                return;
            }
            string levelPath = Path.Combine(Application.dataPath, "Levels", levelName + ".json");
            if (!File.Exists(levelPath))
            {
                errorPlainMessage.Show("[Warning] Level doesn't exist in the Levels folder");
                return;
            }

            gameObject.SetActive(false);
            UIManager.ShowLoading("Loading level...");
            networkManager.NotifyClientsLoading();
            if (_isCampaign && overrideLevelName == null)
            {
                networkManager.TryStartGame(true);
                return;
            }
            networkManager.TryStartGame(false, levelName);
        }
    }
}