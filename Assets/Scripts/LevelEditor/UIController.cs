using LevelEditor.IO;
using LevelEditor.Tiles;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LevelEditor
{
    
    public class UIController : MonoBehaviour
    {

        [Header("Bottom Panel")]
        [SerializeField] private GameObject bottomPanel;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button loadButton;
        [Header("Save/Load Windows")]
        [SerializeField] private GameObject saveWindowUI;
        [SerializeField] private GameObject loadWindowUI;
        [SerializeField] private TMP_InputField savePathInput;
        [SerializeField] private TMP_InputField loadPathInput;
        [SerializeField] private SelectionButton[] tileButtons;
        [SerializeField] private SelectionButton[] prefabButtons;
        private LevelSaveLoad _levelSaveLoad;
        private EditorController _controller;
        private bool _isInWindowMode;

        private void Awake()
        {
            _levelSaveLoad = FindFirstObjectByType<LevelSaveLoad>();
            _controller = FindFirstObjectByType<EditorController>();
        }
        private void Start()
        {
            for (int i = 0; i < tileButtons.Length; i++)
                tileButtons[i].Setup(i, SelectionType.Tile, _controller);
            for (int i = 0; i < prefabButtons.Length; i++)
                prefabButtons[i].Setup(i, SelectionType.Prefab, _controller);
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