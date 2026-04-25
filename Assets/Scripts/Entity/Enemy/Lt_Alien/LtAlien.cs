using Entity.Enemy;
using Entity.Enemy.States;
using UnityEngine;

public class LtAlien : BaseEnemy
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
