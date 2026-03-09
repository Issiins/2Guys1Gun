using UnityEngine;

namespace PlayerScripts

{
    public class Grounded : MonoBehaviour
    {
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float checkDistance = 0.5f;
        [SerializeField] private LayerMask groundLayer;
        public bool IsGrounded { get; private set; }
        private void Update()
        {
            CheckGrounded();
        }
        private void CheckGrounded()
        {
            IsGrounded = Physics2D.Raycast(
                groundCheck.position,
                Vector2.down,
                checkDistance,
                groundLayer
            );
        }
    }
}