using BaseScripts;
using Entity.Enemy.States;
using UnityEngine;

namespace Entity.Enemy
{
    public class EnemyStateMachine : BaseStateMachine
    {
         [Header("Enemy Reference")]
        [SerializeField] private BaseEnemy enemy;
        
        // State instances - just 3 as you requested
        private ChaseState _chaseState;
        private AttackState _attackState;
        private JumpState _jumpState;
 
        public ChaseState ChaseState => _chaseState;
        public AttackState AttackState => _attackState;
        public JumpState JumpState => _jumpState;
        
        private void Awake()
        {
            enemy = GetComponent<BaseEnemy>();
        }
        
        private void Start()
        {
            InitializeStates();
            if (_chaseState != null)
            {
                currentState = _chaseState;
                currentState.EnterState();
            }
        }
        
        private void InitializeStates()
        {
            _chaseState = new ChaseState(enemy, this);
        }
    }
}