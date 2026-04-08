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
        private InputAction _cameraControl;
        private InputAction _switchMode;
        public bool AddTile { get; private set; }
        public bool RemoveTile { get; private set; }
        public bool CameraControl { get; private set; }
        public Vector2 MousePosition { get; private set; }
        public bool SwitchMode { get; private set; }
        private void Awake()
        {
            _inputMap = inputActionAsset.FindActionMap("LevelEditor");
            SetActions();
            EnableInputs();
        }

        private void Update()
        {
            AddTile = _addTile.WasPerformedThisFrame();
            RemoveTile = _removeTile.WasPerformedThisFrame();
            CameraControl = _cameraControl.IsPressed();
            MousePosition = _mousePosition.ReadValue<Vector2>();
            SwitchMode = _switchMode.WasPerformedThisFrame();
        }
        private void SetActions()
        {
            _addTile = _inputMap.FindAction("Put Tile");
            _removeTile = _inputMap.FindAction("Delete Tile");
            _mousePosition = _inputMap.FindAction("MousePosition");
            _cameraControl = _inputMap.FindAction("CameraControl");
            _switchMode = _inputMap.FindAction("SwitchMode");
        }

        private void OnDisable()
        {
            DisableInputs();
        }
        public void DisableInputs() => _inputMap.Disable();
        public void EnableInputs() => _inputMap.Enable();
    }
}