using Entity.Enemy.States;
using UnityEngine;

namespace Entity.Enemy.Demon
{
    public class Demon : BaseEnemy
    {
        protected override void Update()
        {
            base.Update();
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
            Rigidbody.linearVelocityY = currentStats.jumpPower;
        }
    }
}