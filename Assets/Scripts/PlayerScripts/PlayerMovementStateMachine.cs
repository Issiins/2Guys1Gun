using UnityEngine;
using BaseScripts;
using PlayerScripts.States;
using UnityEngine.InputSystem;

namespace PlayerScripts
{
    public class PlayerMovementStateMachine : BaseStateMachine
    {
        [SerializeField] private InputActionAsset inputActionAsset;
        [SerializeField] private string nameOfMap;
        [SerializeField] private Player player;
        [SerializeField] private InputHandler input;
        private PlayerMovement _movement;
        private StateTransition _transition;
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
        }
        private void Start()
        {
            _movement = new PlayerMovement(player);
            _transition = new StateTransition(this, player, input);
            InitStates();
            currentState = _idleState;
        }
        private void OnEnable() => _actionMap.Enable();
        private void OnDisable() => _actionMap.Disable();
        private void InitStates()
        {
            _moveState = new MoveState(input, _movement, _transition);
            _jumpState = new JumpState(input ,_movement, _transition);
            _idleState = new IdleState(_movement, _transition);
            _fallState = new FallState(input, _movement, _transition);
        }
    }
}