using BaseScripts;
using PlayerScripts;
using UnityEngine;

namespace PlayerScripts.States
{
    public class FallState :  BaseState
    {
        private readonly InputHandler _input;
        private readonly PlayerMovement _movementHandler;
        private readonly StateTransition _transition;
        
        public FallState(InputHandler handler, PlayerMovement playerMovement, StateTransition transition)
        {
            _input = handler;
            _movementHandler = playerMovement;
            _transition = transition;
        }
        public override void EnterState()
        {
            //Debug.Log("Entered FallState");
        }

        public override void ExitState()
        {
            
        }

        public override void UpdateState() => _transition.CheckTransitions();
        public override void FixedUpdateState() => _movementHandler.Move(_input.Move);

    }
}