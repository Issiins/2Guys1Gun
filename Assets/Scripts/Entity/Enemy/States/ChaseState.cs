using BaseScripts;
using UnityEngine;

namespace Entity.Enemy.States
{
    public class ChaseState : BaseState
    {
        private readonly BaseEnemy _enemy;
        private readonly EnemyStateMachine _stateMachine;
        
        public ChaseState(BaseEnemy enemy, EnemyStateMachine stateMachine)
        {
            _enemy = enemy;
            _stateMachine = stateMachine;
        }
        
        public override void EnterState()
        {
            //Debug.Log("Entered ChaseState");
        }
        
        public override void UpdateState()
        {
            if (_enemy is null) return;
            
            // Move towards player
            _enemy.Move();
            
            // Check if we should attack
            if (_enemy.TargetPlayer is null)
            {
                float distance = Vector3.Distance(_enemy.transform.position, _enemy.TargetPlayer.position);
                float attackRange = 2f; // TODO Remove hardcode
                
                if (distance <= attackRange)
                {
                    _stateMachine.TransitionToAttack();
                }
            }
        }
        
        public override void ExitState()
        {
            //Debug.Log("Exited ChaseState");
        }
        
    }
}