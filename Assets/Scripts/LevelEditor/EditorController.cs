using System;
using LevelEditor.Tiles;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
namespace LevelEditor
{
    public class EditorController : MonoBehaviour
    {
        [SerializeField] private Tilemap tilemap;
        [SerializeField] private GroundTile[] tiles;
        [SerializeField] private InputActionAsset inputActionAsset;
        private InputActionMap _inputMap;
        private InputAction _addTile;
        private InputAction _removeTile;
        private InputAction _mousePosition;
        private GroundTile _selectedTile;
        private Camera _camera;

        private void Start()
        {
            _inputMap = inputActionAsset.FindActionMap("LevelEditor");
            // Inputs
            _addTile = _inputMap.FindAction("Put Tile");
            _removeTile = _inputMap.FindAction("Delete Tile");
            _mousePosition = _inputMap.FindAction("MousePosition");
            _inputMap.Enable();
            /////////
            _camera = Camera.main;
            if (tiles.Length > 0)
                _selectedTile = tiles[0];
        }

        private void Update()
        {
            HandleTilePlacement();
            HandleHotkeys();
        }

        private void HandleTilePlacement()
        {
            if (_addTile.WasPerformedThisFrame())
            {
                Vector3 worldPos = _camera.ScreenToWorldPoint(_mousePosition.ReadValue<Vector2>());
                worldPos.z = 0;
                Vector3Int cellPos = tilemap.WorldToCell(worldPos);
                tilemap.SetTile(cellPos, _selectedTile);
            }

            if (!_removeTile.WasPerformedThisFrame()) return;
            {
                Vector3 worldPos = _camera.ScreenToWorldPoint(_mousePosition.ReadValue<Vector2>());
                worldPos.z = 0;
                Vector3Int cellPos = tilemap.WorldToCell(worldPos);
                tilemap.SetTile(cellPos, null);
            }
        }
        // TODO Add better solution
        private readonly Key[] _digitKeys = {
            Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
            Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
        };

        private void HandleHotkeys()
        {
            for (int i = 0; i < _digitKeys.Length; i++)
            {
                if (!Keyboard.current[_digitKeys[i]].wasPressedThisFrame) continue;
                SelectTile(i);
                break;
            }
        }

        private void SelectTile(int index)
        {
            if (index >= 0 && index < tiles.Length)
                _selectedTile = tiles[index];
        }

        private void OnDisable()
        {
            _inputMap.Disable();
        }
        
    }
}