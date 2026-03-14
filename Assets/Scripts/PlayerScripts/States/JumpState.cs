using BaseScripts;
using PlayerScripts;
using UnityEngine;
using UnityEngine.InputSystem;
namespace PlayerScripts.States
{
    public class JumpState : BaseState
    {
        private readonly PlayerMovement _movementHandler;
        private readonly StateTransition _transition;
        private readonly InputHandler _input;
        public JumpState(InputHandler input, PlayerMovement movementHandler, StateTransition transition)
        {
            _movementHandler = movementHandler;
            _transition = transition;
            _input = input;
        }

        public override void EnterState()
        {
           // Debug.Log("Entered JumpState");
            _movementHandler.Jump();
        }

        public override void ExitState()
        {
        }

        public override void UpdateState() => _transition.CheckTransitions();
        public override void FixedUpdateState() => _movementHandler.Move(_input.Move);
    }
}