using Entity.Enemy.States;
using UnityEngine;

namespace Entity.Enemy.Ghoul
{
    public class Ghoul : BaseEnemy
    {
        private static readonly int IsMoving = Animator.StringToHash("IsMoving");
        private static readonly int Range = Animator.StringToHash("Range");

        protected override void Update()
        {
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
            StateMachine?.QueueNextState(new AttackState(this,StateMachine, CurrentAttack));
        }
        public override void Move()
        {
            FollowPath();
        }
        public override void Jump()
        {
            Rigidbody.linearVelocityY = currentStats.jumpPower;
        }
    }
}