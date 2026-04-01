using System;
using UnityEngine;

namespace LevelEditor
{
    public class CameraControl : MonoBehaviour
    {
        [SerializeField] private EditorInputHandler input;
        private float _speedModifier = 1f;
        private bool _isDragging;
        private Vector3 _lastMousePosition;

        private void Update()
        {
            if (!input.CameraControl)
            {
                _isDragging = false;
                return;
            }

            if (!_isDragging)
            {
                _isDragging = true;
                _lastMousePosition = input.MousePosition;
            }
            else
            {
                Vector3 mouseDelta = (Vector3)input.MousePosition - _lastMousePosition;
                Vector3 moveDelta = new Vector3(-mouseDelta.x, -mouseDelta.y, 0) * (_speedModifier * Time.deltaTime);
                transform.position += moveDelta;
                _lastMousePosition = input.MousePosition;
            }
        }
    }
}