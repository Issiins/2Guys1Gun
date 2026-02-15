using BaseScripts;
using PlayerScripts;
using UnityEngine;
using UnityEngine.InputSystem;
namespace PlayerScripts.States
{
    public class JumpState : BaseState
    {
        private readonly MovementStateMachine _stateMachine;
        private readonly Player _playerRef;
        private Vector2 _direction;
        private readonly InputHandler _input;
        private readonly PlayerConstants _constants;
        public JumpState(Player playerRef, MovementStateMachine stateMachine, InputHandler handler, PlayerConstants constants)
        {
            _playerRef = playerRef;
            _stateMachine = stateMachine;
            _input = handler;
            _constants = constants;
        }

        public override void EnterState()
        {
            Jump();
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
            if (Mathf.Approximately(_playerRef.Rigidbody.linearVelocityX, 0) && _playerRef.GroundCheck.IsGrounded)
            {
                _stateMachine.QueueNextState(_stateMachine.IdleState);
            }
            if (!_playerRef.GroundCheck.IsGrounded &&_playerRef.Rigidbody.linearVelocityY < 0f)
            {
                _stateMachine.QueueNextState(_stateMachine.FallState);
            }
        }
        private void Jump()
        {
            _playerRef.Rigidbody.AddForceY(_playerRef.CurrentStats.jumpPower, ForceMode2D.Impulse);
        }
        
    }
}