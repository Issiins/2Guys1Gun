using Entity.Enemy.States;
using Unity.VisualScripting;
using UnityEngine;

namespace Entity.Enemy.LittleAlien
{
    public class LittleAlien : BaseEnemy
    {
        [Header("Little Alien Stats")] 
        [SerializeField] private float attackDamage = 5f;
        [SerializeField] private float attackRange = 2f;
        
        protected override void Update()
        {
            base.Update();
            if (!targetPlayer) return;
            float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
            if (distanceToPlayer <= attackRange)
            {
                StateMachine?.QueueNextState(new AttackState(this,StateMachine));
            }
        }
        public override void Attack()
        {
            Debug.Log("Attack");
        }

        public override void Move()
        {
            if (Rigidbody.linearVelocityY <= 0)
            {
                FollowPath();
            }
        }

        public override void Jump()
        {
            if (abilityToJump)
            {
                Rigidbody.AddForceY(currentStats.jumpPower, ForceMode2D.Impulse);   
            }
        }
    }
}