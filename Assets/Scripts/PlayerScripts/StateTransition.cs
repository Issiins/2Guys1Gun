using System;
using UnityEngine;
namespace PlayerScripts
{
    public class StateTransition
    {
        private readonly MovementStateMachine _stateMachine;
        private readonly Player _playerRef;
        private readonly InputHandler _input;

        public StateTransition(MovementStateMachine stateMachine, Player playerRef, InputHandler input)
        {
            _stateMachine = stateMachine;
            _playerRef = playerRef;
            _input = input;
        }
        public void CheckTransitions()
        {
            if (!_playerRef.GroundCheck.IsGrounded)
            {
                _stateMachine.QueueNextState(_stateMachine.FallState);
            }
            else
            {
                if (_input.JumpPressed)
                {
                    _stateMachine.QueueNextState(_stateMachine.JumpState);
                }
                else if (Mathf.Abs(_input.Move.x) > 0f)
                {
                    _stateMachine.QueueNextState(_stateMachine.MoveState);
                }
                else
                {
                    _stateMachine.QueueNextState(_stateMachine.IdleState);
                }
            }
        }
    }
}