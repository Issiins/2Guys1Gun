using BaseScripts;
using UnityEngine;
namespace PlayerScripts.States
{
    public class MoveState : BaseState
    {
        private static readonly int IsMoving = Animator.StringToHash("IsMoving");
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
        private readonly InputHandler _input;
        private readonly PlayerMovement _movementHandler;
        private readonly StateTransition _transition;
        private readonly Animator _animator;
        public MoveState(InputHandler handler, PlayerMovement playerMovement, StateTransition transition, Animator animator)
        {
            _input = handler;
            _movementHandler = playerMovement;
            _transition = transition;
            _animator = animator;
        }
        public override void EnterState()
        {
            _animator.SetBool(IsMoving, true);
            _animator.SetBool(IsGrounded, true);
        }
        public override void ExitState() { }
        public override void UpdateState() => _transition.CheckTransitions();
        public override void FixedUpdateState() => _movementHandler.Move(_input.Move);
    }
}