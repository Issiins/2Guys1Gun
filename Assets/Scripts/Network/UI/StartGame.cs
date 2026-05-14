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
            Directory.CreateDirectory(levelsPath);
            Directory.CreateDirectory(Path.Combine(levelsPath, "Campaign"));
            Directory.CreateDirectory(Path.Combine(levelsPath, "Tutorial"));
            levelDropdown.ClearOptions();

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
        public void StartTheGame() => StartWithLevel(null, null);
        public void StartTutorial() => StartWithLevel("TutorialLevel", "Tutorial");
        private void StartWithLevel(string overrideLevelName, string subfolder)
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
            if (_isCampaign && overrideLevelName == null)
            {
                gameObject.SetActive(false);
                UIManager.ShowLoading("Loading level...");
                networkManager.NotifyClientsLoading();
                networkManager.TryStartGame(true);
                return;
            }

            string levelName = overrideLevelName ?? levelDropdown.options[levelDropdown.value].text;
            if (string.IsNullOrEmpty(levelName) || levelDropdown.options.Count == 0 && overrideLevelName == null)
            {
                errorPlainMessage.Show("[Warning] No levels found in Levels folder");
                return;
            }
            string effectiveSubfolder = subfolder;
            string baseFolder = Path.Combine(Application.dataPath, "Levels");
            string folder = string.IsNullOrEmpty(effectiveSubfolder) ? baseFolder : Path.Combine(baseFolder, effectiveSubfolder);
            string levelPath = Path.Combine(folder, levelName + ".json");
            if (!File.Exists(levelPath))
            {
                errorPlainMessage.Show($"[Warning] Level doesn't exist in Levels{(effectiveSubfolder != null ? "/" + effectiveSubfolder : "")}");
                return;
            }

            gameObject.SetActive(false);
            UIManager.ShowLoading("Loading level...");
            networkManager.NotifyClientsLoading();
            networkManager.TryStartGame(false, levelName, effectiveSubfolder);
        }
    }
}