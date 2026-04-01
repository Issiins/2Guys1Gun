using System;
using UnityEngine;
using UnityEngine.InputSystem;
namespace LevelEditor
{
    public class EditorInputHandler : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActionAsset;
        private InputActionMap _inputMap;
        private InputAction _addTile;
        private InputAction _removeTile;
        private InputAction _mousePosition;

        public bool AddTile { get; private set; }
        public bool RemoveTile { get; private set; }
        public Vector2 MousePosition { get; private set; }

        private void Awake()
        {
            _inputMap = inputActionAsset.FindActionMap("LevelEditor");
            SetActions();
            _inputMap.Enable();
        }

        private void Update()
        {
            AddTile = _addTile.WasPerformedThisFrame();
            RemoveTile = _removeTile.WasPerformedThisFrame();
            MousePosition = _mousePosition.ReadValue<Vector2>();
        }
        private void SetActions()
        {
            _addTile = _inputMap.FindAction("Put Tile");
            _removeTile = _inputMap.FindAction("Delete Tile");
            _mousePosition = _inputMap.FindAction("MousePosition");
        }

        private void OnDisable()
        {
            _inputMap.Disable();
        }
    }
}