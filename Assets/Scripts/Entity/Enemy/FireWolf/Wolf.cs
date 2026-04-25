using Entity.Enemy.States;
using UnityEngine;
namespace Entity.Enemy.FireWolf
{
    public class Wolf : BaseEnemy
    {
        private static readonly int IsMoving = Animator.StringToHash("IsMoving");
        private static readonly int Range = Animator.StringToHash("Range");

        [Header("Wolf settings")]
        [SerializeField] private float lungeForce = 5f;

        protected override void Update()
        {
            //if (!isServer) return;
            base.Update();
            if (!targetPlayer) return;
            float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
            Animator.SetBool(IsMoving, Mathf.Abs(Rigidbody.linearVelocityX) > 0.1f);
            Animator.SetFloat(Range, distanceToPlayer);
            if (distanceToPlayer <= CurrentAttack?.AttackRange)
            {
                Attack();
            }
        }
        public override void Attack()
        {
           LungeTowardsPlayer();
           StateMachine?.QueueNextState(new AttackState(this, StateMachine, CurrentAttack));
        }

        private void LungeTowardsPlayer()
        {
            Vector2 lungeDir = (targetPlayer.position - transform.position).normalized;
            Rigidbody.AddForce(new Vector2(lungeDir.x * lungeForce, 0.5f), ForceMode2D.Impulse);
        }

        public override void Move() => FollowPath();

        public override void Jump()
        {
            if (abilityToJump)
            {
                Rigidbody.linearVelocityY = currentStats.jumpPower;
            }
        }
    }
}