using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace LevelEditor
{
    public class EditorCursor : MonoBehaviour
    {
        [SerializeField] private Tilemap tilemap;
        [SerializeField] private SpriteRenderer cursorRenderer;

        [Header("Visual Settings")]
        [SerializeField] private Color hoverColor = new Color(0.6f, 1f, 1f, 0.4f);      // Light cyan hover
        [SerializeField] private Color selectedColor = new Color(1f, 1f, 1f, 0.95f);   // Bright when selected
        [SerializeField] private float scaleOnSelect = 1.08f;

        private Camera _camera;
        private Vector3Int _lastCell = new Vector3Int(-9999, -9999, -9999);
        private Vector3 _originalScale;

        private void Awake()
        {
            _camera = Camera.main;
            _originalScale = transform.localScale;
            if (cursorRenderer != null)
                cursorRenderer.enabled = false;
        }

        public void UpdateCursor(bool hasSelection, Sprite previewSprite, bool isPrefabMode)
        {
            Vector3 mouseWorld = _camera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mouseWorld.z = 0;

            if (isPrefabMode)
            {
                transform.position = mouseWorld;
                cursorRenderer.sprite = previewSprite;
                cursorRenderer.color = selectedColor;
                cursorRenderer.enabled = true;
                transform.localScale = _originalScale * scaleOnSelect;
            }
            else
            {
                Vector3Int cellPos = tilemap.WorldToCell(mouseWorld);
                if (cellPos == _lastCell) return;
                _lastCell = cellPos;
                transform.position = tilemap.GetCellCenterWorld(cellPos);
                cursorRenderer.enabled = true;
                if (hasSelection && previewSprite != null)
                {
                    cursorRenderer.sprite = previewSprite;
                    cursorRenderer.color = selectedColor;
                    transform.localScale = _originalScale * scaleOnSelect;
                }
                else
                {
                    // No tool selected = faint grid highlight
                    cursorRenderer.sprite = null;
                    cursorRenderer.color = hoverColor;
                    cursorRenderer.drawMode = SpriteDrawMode.Sliced;
                    cursorRenderer.size = Vector2.one;
                    transform.localScale = _originalScale;
                }
            }
        }
        public void HideCursor()
        {
            if (cursorRenderer != null)
                cursorRenderer.enabled = false;
        }
    }
}