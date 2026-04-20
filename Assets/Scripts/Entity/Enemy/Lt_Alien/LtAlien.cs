using Entity.Enemy;
using Entity.Enemy.States;
using UnityEngine;

public class LtAlien : BaseEnemy
{
    protected override void Update()
    {
        base.Update();
        
        if (!targetPlayer) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
        if (CurrentAttack != null && distanceToPlayer <= CurrentAttack.AttackRange)
        {
            Attack();
        }
    }

    public override void Attack()
    {
        StateMachine?.QueueNextState(new AttackState(this, StateMachine, CurrentAttack));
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
