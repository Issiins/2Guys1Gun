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
        public JumpState(PlayerMovement movementHandler, StateTransition transition)
        {
            _movementHandler = movementHandler;
            _transition = transition;
        }

        public override void EnterState()
        {
            Debug.Log("Entered JumpState");
            _movementHandler.Jump();
        }

        public override void ExitState()
        {
        }

        public override void UpdateState() => _transition.CheckTransitions();
    }
}