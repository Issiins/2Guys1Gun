using System;
using LevelEditor.IO;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LevelEditor
{
    public class UIController : MonoBehaviour
    {
        [SerializeField] private GameObject bottomPanel;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button loadButton;
        [SerializeField] private GameObject saveWindowUI;
        [SerializeField] private GameObject loadWindowUI;
        [SerializeField] private TMP_InputField savePathInput;
        [SerializeField] private TMP_InputField loadPathInput;
        private LevelSaveLoad _levelSaveLoad;
        private EditorController _controller;
        private bool _isInWindowMode;
        private void Awake()
        {
            _levelSaveLoad = FindFirstObjectByType<LevelSaveLoad>();
            _controller = FindFirstObjectByType<EditorController>();
        }
        public void OnClickSavePanelButton()
        {
            _controller.DisableInputs();
            bottomPanel.SetActive(false);
            saveWindowUI.SetActive(true);
            _isInWindowMode = true;
        }
        public void OnClickLoadPanelButton()
        {
            _controller.DisableInputs();
            bottomPanel.SetActive(false);
            loadWindowUI.SetActive(true);
            _isInWindowMode = true;
        }
        public void OnClickSaveButton()
        {
            _levelSaveLoad.SaveLevel(savePathInput.text);
            ExitWindowMode();
        }
        public void OnClickLoadButton()
        {
            _levelSaveLoad.LoadLevel(loadPathInput.text);
            ExitWindowMode();
        }
        private void Update()
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame && _isInWindowMode)
                ExitWindowMode();
        }
        private void ExitWindowMode()
        {
            _isInWindowMode = false;
            _controller.EnableInputs();
            saveWindowUI.SetActive(false);
            loadWindowUI.SetActive(false);
            bottomPanel.SetActive(true);
        }
        public void SetActivePanel(bool active) => bottomPanel.SetActive(active);
    }
}