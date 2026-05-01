using BaseScripts;
using PlayerScripts;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.InputSystem;
namespace PlayerScripts.States
{
    public class IdleState : BaseState
    {
        private static readonly int IsMoving = Animator.StringToHash("IsMoving");
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
        private readonly PlayerMovement _movementHandler;
        private readonly StateTransition _transition;
        private readonly Animator _animator;
        public IdleState(PlayerMovement movementHandler, StateTransition transition, Animator animator)
        {
            _movementHandler = movementHandler;
            _transition = transition;
            _animator = animator;
        }
        public override void EnterState()
        {
            _animator.SetBool(IsMoving, false);
            _animator.SetBool(IsGrounded, true);
        }

        public override void ExitState() { }
        public override void UpdateState() => _transition.CheckTransitions();
        public override void FixedUpdateState() => _movementHandler.Move(Vector2.zero);
    }
}