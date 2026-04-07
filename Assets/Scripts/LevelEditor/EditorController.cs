using System.Collections.Generic;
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
        [SerializeField] private GameObject[] prefabs;
        [SerializeField] private EditorInputHandler input;
        [SerializeField] private WorldBounds worldBounds;
        [SerializeField] private GameObject middleWallPrefab;

        private readonly List<GameObject> _placedPrefabs = new();

        private int _selectedIndex;
        private bool _isTileMode = true;
        private LevelSaveLoad _levelSaveLoad;
        private GroundTile _selectedTile;
        private Camera _camera;
        public bool HasSelection => _selectedIndex >= 0;

        private void Awake()
        {
            _camera = Camera.main;
            SetWorldBounds();
            SetUpCamera();
            SetWall();
        }

        private void Start()
        {
            _levelSaveLoad = GetComponent<LevelSaveLoad>();
            _levelSaveLoad.InitSaveLoad(tilemap, tiles, prefabs, _placedPrefabs);
            if (tiles.Length > 0)
                _selectedTile = tiles[0];
        }

        public void HandlePlacement()
        {
            HandleTilePlacement();
        }

        private void HandleTilePlacement()
        {
            Vector3 worldPos = _camera.ScreenToWorldPoint(input.MousePosition);
            worldPos.z = 0;
            Vector3Int cellPos = tilemap.WorldToCell(worldPos);

            if (input.AddTile)
                Place(cellPos, worldPos);
            else if (input.RemoveTile)
                Remove(cellPos, worldPos);
        }

        private void Place(Vector3Int cellPos, Vector3 worldPos)
        {
            if (_isTileMode)
                tilemap.SetTile(cellPos, _selectedTile);
            else
                PlacePrefab(worldPos);
        }

        private void Remove(Vector3Int cellPos, Vector3 worldPos)
        {
            if (_isTileMode)
                tilemap.SetTile(cellPos, null);
            else
                RemovePrefab(worldPos);
        }
        // TODO Add better solution
        private readonly Key[] _digitKeys =
        {
            Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
            Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
        };

        private void PlacePrefab(Vector3 worldPos)
        {
            if (_selectedIndex >= prefabs.Length) return;
            GameObject instance = Instantiate(prefabs[_selectedIndex], worldPos, Quaternion.identity);
            _placedPrefabs.Add(instance);
        }

        private void RemovePrefab(Vector3 worldPos)
        {
            Collider2D hit = Physics2D.OverlapPoint(worldPos);
            if (hit is null) return;
            foreach (GameObject prefab in prefabs)
            {
                if (hit.gameObject.name.Replace("(Clone)", "").Trim() != prefab.name) continue;
                _placedPrefabs.Remove(hit.gameObject);
                Destroy(hit.gameObject);
                break;
            }
        }
        public void HandleHotkeys()
        {
            for (int i = 0; i < _digitKeys.Length; i++)
            {
                if (!Keyboard.current[_digitKeys[i]].wasPressedThisFrame) continue;
                SelectIndex(i);
                Debug.Log("Selected: " + _selectedIndex);
                break;
            }
            if (input.SwitchMode)
                _isTileMode = !_isTileMode;
        }
        private void SelectIndex(int index)
        {
            _selectedIndex = index;
            if (_isTileMode && index < tiles.Length)
                _selectedTile = tiles[index];
        }
        private void SetWorldBounds()
        {
            worldBounds.SetSize(new Vector2(LevelSettings.Width * 2, LevelSettings.Height));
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
        public void ClearSelection()
        {
            _selectedIndex = -1;
            _selectedTile = null;
        }
        public bool CanTest()
        {
            return GameObject.FindGameObjectsWithTag("SpawnPoint").Length >= 2;
        }
        public void SaveLevel()
        {
            _levelSaveLoad.SaveLevel();
        }
        public void LoadLevel()
        {
            _levelSaveLoad.LoadLevel();
        }
    }
}