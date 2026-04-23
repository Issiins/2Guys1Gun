using System.Collections;
using Entity.Enemy.States;
using UnityEngine;

namespace Entity.Enemy.FlyingRobot
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class FlyingRobot : BaseEnemy
    {
        [Header("Flying Robot Stats")]
        [SerializeField] private float constantFlyingSpeed = 4f;
        [SerializeField] private float playerPullStrength = 2.5f;
        [SerializeField] private float directionChangeInterval = 1.2f;
        [SerializeField] private float bounceSpeedRetention = 0.85f;
        
        private Vector2 _driftDirection;
        private Coroutine _directionRoutine;
        protected override void Awake()
        {
            base.Awake();
            Rigidbody.gravityScale = 0f;
            Rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        protected override void Update()
        {
            base.Update();
            if (!isServer) return;
            if (!targetPlayer) return;

            if (Rigidbody.linearVelocity.x != 0)
                SpriteRenderer.flipX = Rigidbody.linearVelocity.x < 0;

            float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
            if (distanceToPlayer <= CurrentAttack?.AttackRange)
                Attack();
        }
        public override void Attack()
        {
            StateMachine?.QueueNextState(new AttackState(this, StateMachine, CurrentAttack));
        }

        public override void Move() => ApplyMovement();
        public override void Jump() { }

        public void ApplyMovement()
        {
            if (targetPlayer == null) return;
            Vector2 toPlayer = ((Vector2)targetPlayer.position - (Vector2)transform.position).normalized;
            Vector2 desired = (_driftDirection + toPlayer * playerPullStrength).normalized * constantFlyingSpeed;
            Rigidbody.linearVelocity = Vector2.Lerp(
                Rigidbody.linearVelocity,
                desired,
                Time.fixedDeltaTime * 5f
            );
        }
    }
}