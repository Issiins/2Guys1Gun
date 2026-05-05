using BaseScripts;
using LevelEditor.StateMachine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Entity;

namespace LevelEditor.IO.UI
{
    public class ChestEditorUI : ObjectUI
    {
        [SerializeField] private TMP_Dropdown weaponDropdown;
        [SerializeField] private Button closeButton;
        private Chest _currentChest;
        private BaseWeapon[] _availableWeapons;

        protected override void Awake()
        {
            base.Awake();
            closeButton.onClick.AddListener(ClosePanel);
            weaponDropdown.onValueChanged.AddListener(_ => ApplyChanges());
        }

        public void ShowForChest(Chest chest, BaseWeapon[] weapons)
        {
            if (chest == null) return;
            _currentChest = chest;
            _availableWeapons = weapons;
            Show();
            PopulateWeaponDropdown();
        }

        private void PopulateWeaponDropdown()
        {
            weaponDropdown.ClearOptions();
            var options = new List<TMP_Dropdown.OptionData>();
            foreach (var weapon in _availableWeapons)
                if (weapon != null)
                    options.Add(new TMP_Dropdown.OptionData(weapon.name));
            weaponDropdown.AddOptions(options);
            if (_currentChest.GetWeaponPrefab() != null)
            {
                string currentName = _currentChest.GetWeaponPrefab().name;
                int index = options.FindIndex(opt => opt.text == currentName);
                if (index >= 0) weaponDropdown.value = index;
            }
            else if (options.Count > 0)
            {
                weaponDropdown.value = 0;
                ApplyChanges();
            }
        }

        private void ApplyChanges()
        {
            if (_currentChest == null) return;
            if (weaponDropdown.value >= 0 && weaponDropdown.value < _availableWeapons.Length)
                _currentChest.SetWeaponPrefab(_availableWeapons[weaponDropdown.value]);
        }
        public void ClosePanel()
        {
            ApplyChanges();
            Hide();
            var stateMachine = FindFirstObjectByType<EditorStateMachine>();
            stateMachine?.QueueNextState(stateMachine.IdleState);
            _currentChest = null;
            _availableWeapons = null;
        }
    }
}