using System.Collections.Generic;
using Entity;
using Entity.Enemy;
using LevelEditor.StateMachine;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace LevelEditor.IO.UI
{
    public class SpawnerEditorUI : MonoBehaviour
    {
        [Header("Spawner Editor Panel")]
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Dropdown enemyDropdown;
        [SerializeField] private TMP_InputField numberOfEnemiesInput;
        [SerializeField] private Button closeButton;
        private Spawner _currentSpawner;
        private BaseEnemy[] _availableEnemies;

        private void Awake()
        {
            panel.SetActive(false);
            closeButton.onClick.AddListener(ClosePanel);
            enemyDropdown.onValueChanged.AddListener(_ => ApplyChanges());
            numberOfEnemiesInput.onEndEdit.AddListener(_ => ApplyChanges());
        }
        public void ShowForSpawner(Spawner spawner, BaseEnemy[] allAvailableEnemies)
        {
            if (spawner == null)
            {
                Debug.LogWarning("SpawnerEditorUI: Spawner is null");
                return;
            }
            _currentSpawner = spawner;
            _availableEnemies = allAvailableEnemies;
            panel.SetActive(true);
            PopulateEnemyDropdown();
            LoadCurrentValues();
        }

        private void PopulateEnemyDropdown()
        {
            enemyDropdown.ClearOptions();
            var options = new List<TMP_Dropdown.OptionData>();

            if (_availableEnemies == null || _availableEnemies.Length == 0)
            {
                options.Add(new TMP_Dropdown.OptionData("No enemies available"));
            }
            else
            {
                foreach (var enemy in _availableEnemies)
                {
                    if (enemy != null)
                        options.Add(new TMP_Dropdown.OptionData(enemy.name));
                }
            }
            enemyDropdown.AddOptions(options);
            if (_currentSpawner.GetEnemyPrefab() != null)
            {
                string currentName = _currentSpawner.GetEnemyPrefab().name;
                int index = options.FindIndex(opt => opt.text == currentName);
                if (index >= 0)
                    enemyDropdown.value = index;
            }
            else if (options.Count > 0 && options[0].text != "No enemies available")
            {
                enemyDropdown.value = 0;
                ApplyChanges();
            }
        }
        private void LoadCurrentValues()
        {
            numberOfEnemiesInput.text = _currentSpawner.GetNumOfEnemies().ToString();
        }
        private void ApplyChanges()
        {
            if (_currentSpawner == null) return;
            if (enemyDropdown.value >= 0 && enemyDropdown.value < _availableEnemies.Length)
            {
                BaseEnemy selectedEnemy = _availableEnemies[enemyDropdown.value];
                if (selectedEnemy != null)
                    _currentSpawner.SetEnemyPrefab(selectedEnemy);
            }
            if (int.TryParse(numberOfEnemiesInput.text, out int count))
            {
                _currentSpawner.SetNumOfEnemies(count);
            }
        }
        public void ClosePanel()
        {
            ApplyChanges();
            panel.SetActive(false);
            var stateMachine = FindFirstObjectByType<EditorStateMachine>();
            if (stateMachine != null)
            {
                stateMachine.QueueNextState(stateMachine.IdleState);
            }
            _currentSpawner = null;
            _availableEnemies = null;
        }
    }
}