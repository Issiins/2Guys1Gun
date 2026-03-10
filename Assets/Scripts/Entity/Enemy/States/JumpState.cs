using BaseScripts;
using UnityEngine;

namespace Entity.Enemy.States
{
    public class JumpState : BaseState
    {
        private readonly BaseEnemy _enemy;
        private readonly EnemyStateMachine _stateMachine;
        private float _jumpStartTime;
        private bool _hasJumped;
        
        public JumpState(BaseEnemy enemy, EnemyStateMachine stateMachine)
        {
            _enemy = enemy;
            _stateMachine = stateMachine;
        }
        
        public override void EnterState()
        {
            Debug.Log("[ENEMY] Entered JumpState");
            _jumpStartTime = Time.time;
            _hasJumped = false;
            _enemy.Jump();
        }
        
        public override void UpdateState()
        {
            if (_enemy is null) return;
            _enemy.Move();
            if (_enemy.IsGrounded && _hasJumped)
            {
                _stateMachine.TransitionToChase();
                return;
            }
            if (!_hasJumped && Time.time > _jumpStartTime + 0.1f)
            {
                _hasJumped = true;
            }
        }
        
        public override void ExitState()
        {
            Debug.Log("[ENEMY] Exited JumpState");
        }
        
    }
}