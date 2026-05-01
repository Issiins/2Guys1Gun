using BaseScripts;
using PlayerScripts;
using UnityEngine;
using UnityEngine.InputSystem;
namespace PlayerScripts.States
{
    public class JumpState : BaseState
    {
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int VerticalVelocity = Animator.StringToHash("VerticalVelocity");
        private readonly PlayerMovement _movementHandler;
        private readonly StateTransition _transition;
        private readonly InputHandler _input;
        private readonly Animator _animator;
        public JumpState(InputHandler input, PlayerMovement movementHandler, StateTransition transition,  Animator animator)
        {
            _movementHandler = movementHandler;
            _transition = transition;
            _input = input;
            _animator = animator;
        }
        public override void EnterState()
        {
            _animator.SetBool(IsGrounded, false);
            _animator.SetFloat(VerticalVelocity, 1f);
            _movementHandler.Jump();
        }
        public override void ExitState() { }
        public override void UpdateState() => _transition.CheckTransitions();
        public override void FixedUpdateState() => _movementHandler.Move(_input.Move);
    }
}