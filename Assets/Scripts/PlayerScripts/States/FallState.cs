using BaseScripts;
using PlayerScripts;
using UnityEngine;

namespace PlayerScripts.States
{
    public class FallState :  BaseState
    {
        private readonly MovementStateMachine _stateMachine;
        private readonly Player _playerRef;
        private readonly InputHandler _input;
        private readonly PlayerConstants _constants;
        
        public FallState(Player playerRef, MovementStateMachine stateMachine, InputHandler handler, PlayerConstants constants)
        {
            _playerRef = playerRef;
            _stateMachine = stateMachine;
            _input = handler;
            _constants = constants;
        }
        public override void EnterState()
        {
            
        }

        public override void ExitState()
        {
            
        }

        public override void UpdateState()
        {
            if (Mathf.Abs(_input.Move.x) > _constants.movementVelocityThreshold)
            {
                _stateMachine.QueueNextState(_stateMachine.MoveState);
            }
            if(_input.JumpPressed && _playerRef.GroundCheck.IsGrounded)
            {
                _stateMachine.QueueNextState(_stateMachine.JumpState);
            }
            if (Mathf.Approximately(_playerRef.Rigidbody.linearVelocityX, 0) && _playerRef.GroundCheck.IsGrounded)
            {
                _stateMachine.QueueNextState(_stateMachine.IdleState);
            }
        }
    }
}