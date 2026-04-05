using System;
using LevelEditor.IO;
using LevelEditor.IO.Data;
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
        [SerializeField] private EditorInputHandler input;
        [SerializeField] private WorldBounds worldBounds;
        [SerializeField] private GameObject middleWallPrefab;
        private LevelSaveLoad _levelSaveLoad;
        private GroundTile _selectedTile;
        private Camera _camera;

        private void Awake()
        {
            SetWorldBounds();
            _camera = Camera.main;
            SetUpCamera();
            SetWall();
        }

        private void Start()
        {
            _levelSaveLoad = GetComponent<LevelSaveLoad>();
            _levelSaveLoad.InitSaveLoad(tilemap, tiles);
            if (tiles.Length > 0)
                _selectedTile = tiles[0];
        }

        private void Update()
        {
            HandleTilePlacement();
            HandleHotkeys();
            if (Keyboard.current[Key.C].wasPressedThisFrame)
            {
                _levelSaveLoad.SaveLevel();
            }
            else if (Keyboard.current[Key.L].wasPressedThisFrame)
            {
                _levelSaveLoad.LoadLevel();
            }
        }

        private void HandleTilePlacement()
        {
            if (input.AddTile)
            {
                Vector3 worldPos = _camera.ScreenToWorldPoint(input.MousePosition);
                worldPos.z = 0;
                Vector3Int cellPos = tilemap.WorldToCell(worldPos);
                tilemap.SetTile(cellPos, _selectedTile);
            }
            else if (input.RemoveTile)
            {
                Vector3 worldPos = _camera.ScreenToWorldPoint(input.MousePosition);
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
        private void SetWorldBounds()
        {
            int totalWidth = LevelSettings.Width * 2;
            worldBounds.SetSize(new Vector2(totalWidth, LevelSettings.Height));
        }
        private void SetUpCamera()
        {
            var cameraLimiter = _camera.GetComponent<CamaraFollower>();
            cameraLimiter.SetBounds(worldBounds);
            cameraLimiter.enabled = true;
        }
        private void SetWall()
        {
            GameObject wall = Instantiate(middleWallPrefab, Vector3.zero, Quaternion.identity);
            wall.transform.localScale = new Vector3(wall.transform.localScale.x, LevelSettings.Height, 1);
        }
    }
}