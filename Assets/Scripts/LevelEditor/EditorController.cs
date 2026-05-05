using System.Collections.Generic;
using BaseScripts;
using Entity;
using Entity.Enemy;
using Game;
using LevelEditor.IO;
using LevelEditor.IO.Data;
using LevelEditor.IO.UI;
using LevelEditor.StateMachine.States;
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
        [SerializeField] private BaseEnemy[] enemies;
        [SerializeField] private BaseWeapon[] weapons;
        [SerializeField] private EditorInputHandler input;
        [SerializeField] private WorldBounds worldBounds;
        [SerializeField] private GameObject middleWallPrefab;
        [Header("Visual Feedback")]
        [SerializeField] private EditorCursor editorCursor;
        [SerializeField] private PlainMessage plainMessage;
        [SerializeField] private SpawnerEditorUI spawnerEditorUI;
        [SerializeField] private  ChestEditorUI chestEditorUI;
        private readonly List<GameObject> _placedPrefabs = new();
        private int _selectedIndex = -1;
        private bool _isTileMode = true;
        private GroundTile _selectedTile;
        private Camera _camera;
        private LevelSaveLoad _levelSaveLoad;
        public bool HasSelection => _selectedIndex >= 0;
        public EditorContext GetContext() => new()
        {
            Enemies = enemies,
            Weapons = weapons,
            SpawnerEditorUI = spawnerEditorUI,
            ChestEditorUI = chestEditorUI
        };
        private void Awake()
        {
            _camera = Camera.main;
            SetWorldBounds();
            SetUpCamera();
        }

        private void Start()
        {
            _levelSaveLoad = GetComponent<LevelSaveLoad>();
            _levelSaveLoad.InitSaveLoad(tilemap, tiles, prefabs, _placedPrefabs, enemies, weapons, GetContext());
            if (tiles.Length > 0)
                _selectedTile = tiles[0];
        }

        private void Update()
        {
            UpdateCursorVisual();
        }
        private void UpdateCursorVisual()
        {
            if (editorCursor == null) return;
            Sprite previewSprite = null;
            if (HasSelection)
            {
                if (_isTileMode && _selectedTile != null)
                {
                    previewSprite = _selectedTile.sprite;
                }
                else if (!_isTileMode && _selectedIndex < prefabs.Length && prefabs[_selectedIndex] != null)
                {
                    var sr = prefabs[_selectedIndex].GetComponent<SpriteRenderer>();
                    if (sr != null) previewSprite = sr.sprite;
                }
            }
            editorCursor.UpdateCursor(HasSelection, previewSprite, !_isTileMode);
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
            {
                if (IsSpawnPointPrefab(_selectedIndex) && GetSpawnPointCount() >= 2)
                {
                    plainMessage.Show("[Warning] You can only place a maximum of 2 spawn points");
                    return;
                }
                if (IsSpawnPointPrefab(_selectedIndex) && IsThereSpawnpointInTheSame(worldPos.x))
                {
                    plainMessage.Show("[Warning] You can only place single spawn point on one side");
                    return;
                }
                PlacePrefab(worldPos);
            }
        }
        private void Remove(Vector3Int cellPos, Vector3 worldPos)
        {
            if (_isTileMode)
                tilemap.SetTile(cellPos, null);
            else
                RemovePrefab(worldPos);
        }
        private void PlacePrefab(Vector3 worldPos)
        {
            if (_selectedIndex < 0 || _selectedIndex >= prefabs.Length) return;
            GameObject instance = Instantiate(prefabs[_selectedIndex], worldPos, Quaternion.identity);
            if (instance.TryGetComponent<IEditorObject>(out var editorObject))
                editorObject.Init(GetContext());
            _placedPrefabs.Add(instance);
        }
        private void RemovePrefab(Vector3 worldPos)
        {
            Collider2D hit = Physics2D.OverlapPoint(worldPos);
            if (hit == null) return;
            _placedPrefabs.Remove(hit.gameObject);
            Destroy(hit.gameObject);
        }
        private bool IsSpawnPointPrefab(int index)
        {
            if (index < 0 || index >= prefabs.Length) return false;
            return prefabs[index].CompareTag("SpawnPoint");
        }
        private int GetSpawnPointCount()
        {
            return GameObject.FindGameObjectsWithTag("SpawnPoint").Length;
        }
        private bool IsThereSpawnpointInTheSame(float x)
        {
            var existing = GameObject.FindGameObjectWithTag("SpawnPoint");
            if (existing == null) return false;
            var foundSign = Mathf.Sign(existing.transform.position.x);
            return Mathf.Approximately(foundSign, Mathf.Sign(x));
        }
        public bool CanTest()
        {
            if (GetSpawnPointCount() == 2) 
                return true;
            plainMessage.Show("[Warning] You need 2 spawn points to test the level.");
            return false;
        }
        public void SelectTile(int index)
        {
            _isTileMode = true;
            _selectedIndex = index;
            if (index < tiles.Length)
                _selectedTile = tiles[index];
        }
        public void SelectPrefab(int index)
        {
            _isTileMode = false;
            _selectedIndex = index;
        }
        public void ClearSelection()
        {
            _selectedIndex = -1;
            _selectedTile = null;
            if (editorCursor != null)
                editorCursor.HideCursor();
        }
        public void SetWorldBounds()
        {
            worldBounds.SetSize(new Vector2(LevelSettings.Width * 2, LevelSettings.Height));
            SetWall();
        }
        public void SetUpCamera()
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
        public bool TryGetClickedEditorObject(out IEditorObject editorObject)
        {
            editorObject = null;
            if (!input.AddTile && !input.RemoveTile) return false;
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(input.MousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, Mathf.Infinity, LayerMask.GetMask("Interatable"));
            if (hit.collider == null) return false;
            editorObject = hit.collider.GetComponentInParent<IEditorObject>();
            return editorObject != null;
        }
        public void DisableInputs() => input.DisableInputs();
        public void EnableInputs() => input.EnableInputs();
    }
}