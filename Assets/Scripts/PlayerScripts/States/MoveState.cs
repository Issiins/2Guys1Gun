using BaseScripts;
using UnityEngine;
namespace PlayerScripts.States
{
    public class MoveState : BaseState
    {
        private readonly MovementStateMachine _stateMachine;
        private readonly Player _playerRef;
        private Rigidbody2D _rigidbody;
        private readonly InputHandler _input;
        private Vector2 _direction;
        private readonly PlayerConstants _constants;
        public MoveState(Player playerRef, MovementStateMachine stateMachine, InputHandler handler)
        {
            _playerRef = playerRef;
            _stateMachine = stateMachine;
            _input = handler;
        }
        public override void EnterState()
        {
            _rigidbody = _playerRef.Rigidbody;
        }
        public override void ExitState()
        {
            Debug.Log("Exit State");
        }
        public override void UpdateState()
        {
            
             if (_input.JumpPressed && _playerRef.GroundCheck.IsGrounded)
             {
                 _stateMachine.QueueNextState(_stateMachine.JumpState);
             }
             if (Mathf.Approximately(_rigidbody.linearVelocityX, 0f) && _playerRef.GroundCheck.IsGrounded)
             {
                 _stateMachine.QueueNextState(_stateMachine.IdleState);
             }
             if (!_playerRef.GroundCheck.IsGrounded && _rigidbody.linearVelocityY < 0f)
             {
                 _stateMachine.QueueNextState(_stateMachine.FallState);
             }
             _direction = _input.Move; 
        }

        public override void FixedUpdateState() => Move();
        
        public void Move()
        {
            float targetSpeed = CalculateTargetSpeed();
            float clampSpeed = Mathf.Clamp(targetSpeed, -_playerRef.MaxStats.speed, _playerRef.MaxStats.speed);
            _rigidbody.linearVelocity = new Vector2(clampSpeed, _rigidbody.linearVelocityY);
        }
        private float CalculateTargetSpeed()
        {
            return Mathf.Approximately(_direction.x, 0f) ? ApplyDeceleration(_rigidbody.linearVelocityX) : ApplyAcceleration(_rigidbody.linearVelocityX, _direction.x);
        }
        private float ApplyDeceleration(float currentSpeed)
        {
            return Mathf.MoveTowards(currentSpeed, 0f, _playerRef.CurrentStats.deceleration * Time.deltaTime);
        }
        private float ApplyAcceleration(float currentSpeed, float direction)
        {
            return currentSpeed + _playerRef.CurrentStats.acceleration * direction * Time.deltaTime;
        }
    }
}