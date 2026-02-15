using UnityEngine;
using BaseScripts;
using PlayerScripts.States;
using UnityEngine.InputSystem;

namespace PlayerScripts
{
    public class MovementStateMachine : BaseStateMachine
    {
        [SerializeField] private InputActionAsset inputActionAsset;
        [SerializeField] private string nameOfMap;
        [SerializeField] private Player player;
        [SerializeField] private InputHandler input;
        private InputActionMap _actionMap;

        private MoveState _moveState;
        private JumpState _jumpState;
        private FallState _fallState;
        private IdleState _idleState;
        public MoveState MoveState => _moveState;
        public JumpState JumpState => _jumpState;
        public FallState FallState => _fallState;
        public IdleState IdleState => _idleState;
        
        private void Awake()
        {
            _actionMap = inputActionAsset.FindActionMap(nameOfMap);
            input.SetActionMap(_actionMap);
            InitStates();
            currentState = _moveState;
        }
        private void OnEnable() => _actionMap.Enable();
        private void OnDisable() => _actionMap.Disable();

        private void InitStates()
        {
            _moveState = new MoveState(player, this, input);
            _jumpState = new JumpState(player, this, input, player.Constants);
            _idleState = new IdleState(player, this, input, player.Constants);
            _fallState = new FallState(player, this, input, player.Constants);
        }
    }
}