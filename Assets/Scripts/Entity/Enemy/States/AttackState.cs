using BaseScripts;
using Entity.Enemy.Attacks;
using UnityEngine;

namespace Entity.Enemy.States
{
    public class AttackState : BaseState
    {
        private readonly BaseEnemy _enemy;
        private readonly EnemyStateMachine _stateMachine;
        private readonly BaseEnemyAttackData _currentAttack;
        private float _attackTimer;
        private bool _hasAttacked;
        
        public AttackState(BaseEnemy enemy, EnemyStateMachine stateMachine, BaseEnemyAttackData attack)
        {
            _enemy = enemy;
            _stateMachine = stateMachine;
            _currentAttack = attack;
        }
        
        public override void EnterState()
        {
            _attackTimer = 0f;
            _hasAttacked = false;
            _enemy.Rigidbody.linearVelocity = Vector2.zero;
            _enemy.DamageSourceAdapter.SetAttack(_currentAttack);
            if (_currentAttack is RangedAttackData)
                _enemy.Rigidbody.linearVelocity = Vector2.zero;
        }
        
        public override void UpdateState()
        {
            _attackTimer += Time.deltaTime;
            
            if (_enemy.TargetPlayer is not null)
            {
                float distance = Vector3.Distance(_enemy.transform.position, _enemy.TargetPlayer.position);
                if (distance > _enemy.CurrentAttack.AttackRange)
                {
                    _stateMachine.QueueNextState(new ChaseState(_enemy, _stateMachine));
                }
            }
            if (_attackTimer < _currentAttack.WindupTime)
                return;
            if (!_hasAttacked)
            {
                _currentAttack.PerformAttack(_enemy.transform, LayerMask.GetMask("Player"));
                _hasAttacked = true;
            }
            if (_attackTimer < _currentAttack.WindupTime + _currentAttack.AttackCooldown)
                return;
            _stateMachine.QueueNextState(new ChaseState(_enemy, _stateMachine));
        }
        public override void ExitState()
        {
            //Debug.Log("Exited AttackState");
        }
    }
}