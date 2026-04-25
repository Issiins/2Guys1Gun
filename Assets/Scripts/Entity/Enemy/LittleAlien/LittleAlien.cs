using Entity.Enemy.States;
using Unity.VisualScripting;
using UnityEngine;

namespace Entity.Enemy.LittleAlien
{
    public class LittleAlien : BaseEnemy
    {
        private static readonly int IsMoving = Animator.StringToHash("IsMoving");

        protected override void Update()
        {
            base.Update();
            Animator.SetBool(IsMoving, Mathf.Abs(Rigidbody.linearVelocityX) > 0.1f);
            if (!targetPlayer) return;
            float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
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
            if (abilityToJump)
            {
                Rigidbody.linearVelocityY = currentStats.jumpPower;
            }
        }
    }
}