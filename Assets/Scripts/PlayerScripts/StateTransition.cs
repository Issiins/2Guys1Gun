using System;
using UnityEngine;
namespace PlayerScripts
{
    // TODO Put this class into state machine and make it private
    public class StateTransition
    {
        private readonly PlayerMovementStateMachine _stateMachine;
        private readonly Player _playerRef;
        private readonly InputHandler _input;
        private bool _jumped;

        public StateTransition(PlayerMovementStateMachine stateMachine, Player playerRef, InputHandler input)
        {
            _stateMachine = stateMachine;
            _playerRef = playerRef;
            _input = input;
            _jumped = false;
        }
        public void CheckTransitions()
        {
            if (_playerRef.GroundCheck.IsGrounded)
            {
                _jumped = false;
                if (_input.JumpPressed)
                {
                    _stateMachine.QueueNextState(_stateMachine.JumpState);
                    _jumped = true;
                }
                else if (Mathf.Abs(_input.Move.x) > 0f && !_jumped)
                {
                    _stateMachine.QueueNextState(_stateMachine.MoveState);
                }
                else if(!_jumped)
                {
                    _stateMachine.QueueNextState(_stateMachine.IdleState);
                }
            }
            else if (_playerRef.Rigidbody.linearVelocityY < 0)
            {
                _stateMachine.QueueNextState(_stateMachine.FallState);
            }
        }
    }
}