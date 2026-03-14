using BaseScripts;
using UnityEngine;
namespace PlayerScripts.States
{
    public class MoveState : BaseState
    {
        private readonly InputHandler _input;
        private readonly PlayerMovement _movementHandler;
        private readonly StateTransition _transition;
        public MoveState(InputHandler handler, PlayerMovement playerMovement, StateTransition transition)
        {
            _input = handler;
            _movementHandler = playerMovement;
            _transition = transition;
        }
        public override void EnterState()
        {
            //Debug.Log("Entered MoveState");
        }
        public override void ExitState()
        {
            // TODO memory cleaner
        }
        public override void UpdateState() => _transition.CheckTransitions();
        public override void FixedUpdateState() => _movementHandler.Move(_input.Move);
    }
}