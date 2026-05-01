using BaseScripts;
using PlayerScripts;
using UnityEngine;

namespace PlayerScripts.States
{
    public class FallState :  BaseState
    {
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int VerticalVelocity = Animator.StringToHash("VerticalVelocity");
        private readonly InputHandler _input;
        private readonly PlayerMovement _movementHandler;
        private readonly StateTransition _transition;
        private readonly Animator _animator;
        public FallState(InputHandler handler, PlayerMovement playerMovement, StateTransition transition, Animator animator)
        {
            _input = handler;
            _movementHandler = playerMovement;
            _transition = transition;
            _animator = animator;
        }
        public override void EnterState()
        {
            _animator.SetBool(IsGrounded, false);
            _animator.SetFloat(VerticalVelocity, -1f);
        }
        public override void ExitState() { }
        public override void UpdateState() => _transition.CheckTransitions();
        public override void FixedUpdateState() => _movementHandler.Move(_input.Move);

    }
}