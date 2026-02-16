using UnityEngine;

namespace PlayerScripts
{
    public class PlayerMovement
    {
        private readonly Rigidbody2D _rigidbody;
        private readonly PlayerMaxStats _maxStats;
        private readonly PlayerRuntimeStats _currentStats;
        public PlayerMovement(Player playerRef)
        {
            _rigidbody = playerRef.Rigidbody;
            _maxStats = playerRef.MaxStats;
            _currentStats = playerRef.CurrentStats;
        }
        public void Move(Vector2 inputDirection)
        {
            float targetSpeed = CalculateTargetSpeed(inputDirection.x);
            float clampedSpeed = Mathf.Clamp(targetSpeed, -_maxStats.speed, _maxStats.speed);
            _rigidbody.linearVelocity = new Vector2(clampedSpeed, _rigidbody.linearVelocityY);
        }
        private float CalculateTargetSpeed(float direction)
        {
            return Mathf.Approximately(direction, 0f) ? ApplyDeceleration(_rigidbody.linearVelocityX) : ApplyAcceleration(_rigidbody.linearVelocityX, direction);
        }
        private float ApplyDeceleration(float currentSpeed)
        {
            return Mathf.MoveTowards(currentSpeed, 0f, _currentStats.deceleration * Time.deltaTime);
        }
        private float ApplyAcceleration(float currentSpeed, float direction)
        {
            return currentSpeed + _currentStats.acceleration * direction * Time.deltaTime;
        }
        public void Jump()
        {
            _rigidbody.AddForceY(_currentStats.jumpPower, ForceMode2D.Impulse);
        }
    }
}