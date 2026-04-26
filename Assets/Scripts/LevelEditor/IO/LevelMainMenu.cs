using System;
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
        [SerializeField] TMP_InputField widthInput;
        [SerializeField] TMP_InputField heightInput;
        
        public void OnButtonGenerateLevel()
        {
            LevelSettings.Height = int.Parse(heightInput.text);
            LevelSettings.Width = int.Parse(widthInput.text);
            SceneManager.LoadSceneAsync(EditorSceneName);
        }
        public void OnButtonClickStartCreation()
        {
            mainMenu.SetActive(false);
            creationMenu.SetActive(true);
        }
        public void OnButtonClickBackToEditorMenu()
        {
            creationMenu.SetActive(false);
            mainMenu.SetActive(true);
        }
        public void OnButtonClickBackToMenu() => NetworkManagerUtils.StopAndLoadScene(MainMenu);
    }
}