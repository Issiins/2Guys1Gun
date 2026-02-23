using Entity;
using UnityEngine;
using UnityEngine.InputSystem;
namespace PlayerScripts
{
    public class InputHandler : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public bool JumpPressed { get; private set; }
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputActionMap _actionMap;
        void Update()
        {
            Move = _moveAction.ReadValue<Vector2>();
            JumpPressed = _jumpAction.WasPressedThisFrame();
        }
        public void SetActionMap(InputActionMap inputActionMap)
        {
            _actionMap = inputActionMap;
            SetActions();
        }
        private void SetActions()
        {
            _moveAction = _actionMap.FindAction("Move");
            _jumpAction = _actionMap.FindAction("Jump");
        }
    }
}