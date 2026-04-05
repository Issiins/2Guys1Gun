using System;
using LevelEditor.IO;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace LevelEditor
{
    public class UIController : MonoBehaviour
    {
        private LevelSaveLoad _levelSaveLoad;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button loadButton;
        private void Awake()
        {
            _levelSaveLoad = FindFirstObjectByType<LevelSaveLoad>();
        }
        public void OnClickSaveButton()
        {
            _levelSaveLoad.SaveLevel();
        }
        public void OnClickLoadButton()
        {
            _levelSaveLoad.LoadLevel();
        }
    }
}