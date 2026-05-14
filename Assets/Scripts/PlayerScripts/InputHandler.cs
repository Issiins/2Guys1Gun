using Entity;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerScripts
{
    public class InputHandler : NetworkBehaviour
    {
        public Vector2 Move { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool AttackPressed  { get; private set; }
        public bool AttackHeld { get; private set; }
        public bool Transfer  { get; private set; }
        public bool Interact { get; private set; }
        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _attackAction;
        private InputAction _transferAction;
        private InputAction _interactAction;
        private InputActionMap _actionMap;
        void Update()
        {
            if (!isLocalPlayer) return;
            if (_actionMap is not { enabled: true })
            {
                Move = Vector2.zero;
                JumpPressed = false;
                AttackPressed = false;
                AttackHeld = false;
                Transfer = false;
                Interact = false;
                return;
            }
            Move = _moveAction.ReadValue<Vector2>();
            JumpPressed = _jumpAction.WasPressedThisFrame();
            AttackPressed = _attackAction.WasPressedThisFrame();
            AttackHeld = _attackAction.IsPressed();
            Transfer = _transferAction.WasPressedThisFrame();
            Interact = _interactAction.WasPressedThisFrame();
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
            _attackAction = _actionMap.FindAction("Attack");
            _transferAction = _actionMap.FindAction("Transfer");
            _interactAction = _actionMap.FindAction("Interact");
        }
        private void OnDisable()
        {
            if (!isLocalPlayer || _actionMap == null) return;
            DisableInput();
        }

        public void DisableInput() => _actionMap?.Disable();
        public void EnableInput() => _actionMap?.Enable();
        
    }
}