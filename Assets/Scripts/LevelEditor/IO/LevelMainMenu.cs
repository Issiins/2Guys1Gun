using System;
using System.Collections.Generic;
using System.IO;
using Game;
using LevelEditor.IO.Data;
using TMPro;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LevelEditor.IO
{
    public class LevelMainMenu : MonoBehaviour
    {
        private const string EditorSceneName = "Level Editor";
        private const string MainMenu = "MainMenu";
        [SerializeField] private GameObject mainMenu;
        [SerializeField] private GameObject creationMenu;
        [SerializeField] private Message message;
        [Header("New Level Settings")]
        [SerializeField] TMP_InputField widthInput;
        [SerializeField] TMP_InputField heightInput;
        [Header("Load Existing Level")]
        [SerializeField] private GameObject loadMenu;
        [SerializeField] private TMP_Dropdown levelDropdown;
        public static string LevelToLoad = "";
        private void Start()
        {
            UIManager.HideLoading();
            PopulateLevelDropdown();
        }
        private void PopulateLevelDropdown()
        {
            if (levelDropdown == null) return;
            string levelsPath = Path.Combine(Application.dataPath, "Levels");
            levelDropdown.ClearOptions();
            if (!Directory.Exists(levelsPath))
            {
                Directory.CreateDirectory(levelsPath);
                return;
            }
            var options = new List<string>();
            foreach (var file in Directory.GetFiles(levelsPath, "*.json"))
            {
                options.Add(Path.GetFileNameWithoutExtension(file));
            }
            levelDropdown.AddOptions(options);
        }
        public void OnButtonOpenLoadMenu()
        {
            mainMenu.SetActive(false);
            loadMenu.SetActive(true);
            PopulateLevelDropdown(); 
        }
        public void OnButtonLoadSelectedLevel()
        {
            UIManager.ShowLoading("Loading editor...");
            if (levelDropdown.options.Count == 0) return;
            LevelToLoad = levelDropdown.options[levelDropdown.value].text;
            SceneManager.LoadScene(EditorSceneName);
        }
        public void OnButtonGenerateLevel()
        {
            LevelToLoad = "";
            LevelSettings.Height = int.Parse(heightInput.text);
            LevelSettings.Width = int.Parse(widthInput.text);
            bool isTooSmall = LevelSettings.Width < 20f || LevelSettings.Height < 20f;
            bool isTooLarge =  LevelSettings.Width > 75f || LevelSettings.Height > 75f;
            if (isTooSmall || isTooLarge)
            {
                message.Show("[Warning] selected values are out of range.\n Range is [20-75]");
                return;
            }
            UIManager.ShowLoading("Loading editor...");
            SceneManager.LoadSceneAsync(EditorSceneName);
        }
        public void OnButtonClickStartCreation()
        {
            mainMenu.SetActive(false);
            creationMenu.SetActive(true);
        }
        public void OnButtonClickBackToMain()
        {
            creationMenu.SetActive(false);
            loadMenu.SetActive(false);
            mainMenu.SetActive(true);
        }
        public void OnButtonClickBackToMenu() => NetworkManagerUtils.StopAndLoadScene(MainMenu);
    }
}