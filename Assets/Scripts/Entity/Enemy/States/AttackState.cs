using BaseScripts;
using UnityEngine;

namespace Entity.Enemy.States
{
    public class AttackState : BaseState
    {
        private readonly BaseEnemy _enemy;
        private readonly EnemyStateMachine _stateMachine;
        private float _attackTimer;
        private float _attackDuration = 1f;
        private bool _hasAttacked;
        
        public AttackState(BaseEnemy enemy, EnemyStateMachine stateMachine)
        {
            _enemy = enemy;
            _stateMachine = stateMachine;
        }
        
        public override void EnterState()
        {
            //Debug.Log("Entered AttackState");
            _attackTimer = _attackDuration;
            _hasAttacked = false;
            
            if (_enemy.Rigidbody is not null)
                _enemy.Rigidbody.linearVelocity = Vector2.zero;
        }
        
        public override void UpdateState()
        {
            if (_enemy is null) return;
            
            _attackTimer -= Time.deltaTime;
            
            if (!_hasAttacked)
            {
                _enemy.Attack();
                _hasAttacked = true;
            }
            
            if (_enemy.TargetPlayer is not null)
            {
                float distance = Vector3.Distance(_enemy.transform.position, _enemy.TargetPlayer.position);
                float attackRange = 2f;
                
                if (distance > attackRange)
                {
                    _stateMachine.TransitionToChase();
                    return;
                }
            }
            if (_attackTimer <= 0)
            {
                _stateMachine.TransitionToChase();
            }
        }
        public override void ExitState()
        {
            //Debug.Log("Exited AttackState");
        }
    }
}