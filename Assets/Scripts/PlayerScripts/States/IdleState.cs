using BaseScripts;
using PlayerScripts;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.InputSystem;
namespace PlayerScripts.States
{
    public class IdleState : BaseState
    {
        private readonly PlayerMovement _movementHandler;
        private readonly StateTransition _transition;
        public IdleState(PlayerMovement movementHandler, StateTransition transition)
        {
            _movementHandler = movementHandler;
            _transition = transition;
        }
        public override void EnterState()
        {
            //Debug.Log("Entered IdleState");
        }

        public override void ExitState()
        {
            
        }

        public override void UpdateState() => _transition.CheckTransitions();
        public override void FixedUpdateState() => _movementHandler.Move(Vector2.zero);
    }
}