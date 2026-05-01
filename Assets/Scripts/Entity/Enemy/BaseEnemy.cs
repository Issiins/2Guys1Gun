using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using BaseScripts;
using Entity.Enemy.States;
using LevelEditor;
using Mirror;
using NUnit.Framework;
using PathFinding;
using PathFinding.Nodes;
using PlayerScripts;
using TMPro;
using UnityEngine;

namespace Entity.Enemy
{
    public abstract class BaseEnemy : BaseEntity
    {
        [Header("Enemy settings")] protected Transform targetPlayer;
        private GameObject nodeGrid;
        [SerializeField] protected bool abilityToJump = true;
        [SerializeField] protected float waypointDistance = 0.5f;
        [SerializeField] protected float pathUpdateRate = 1f;
        [SerializeField] protected float directChaseDistance = 3f;
        [SerializeField] protected float pathAbandonDistance = 5f;
        [SerializeField] protected BaseEnemyAttackData[] possibleAttacks;
        public EnemyDamageSourceAdapter DamageSourceAdapter { get; private set; }
        protected Grounded groundCheck;
        protected EnemyStateMachine StateMachine { get; private set; }
        private BaseEnemyAttackData _currentAttack;
        private bool _playerInRange = false;
        private Node[] _nodes;
        private Stack<Node> _currentPath;
        private Node _nextNode;
        private float _stuckTimer;
        private Vector3 _lastStuckPosition;
        public abstract void Attack();
        public abstract void Move();
        public abstract void Jump();
        public bool IsGrounded => groundCheck.IsGrounded;
        public BaseEnemyAttackData CurrentAttack => _currentAttack;
        public static event Action<BaseEnemy> OnAnyEnemyDied;
        public event Action OnDied;
        protected override void Awake()
        {
            base.Awake();
            StateMachine = GetComponent<EnemyStateMachine>();
            DamageSourceAdapter = GetComponent<EnemyDamageSourceAdapter>();
            InitGrid();
            InitTargetPlayer();
            InitStats();
            _healthManager.OnDeath += Die;
            //NodeGenerator.OnNodesGenerated += RefreshNodes;
        }

        private void RefreshNodes()
        {
            InitGrid();
            InitNodes();
        }

        protected virtual void Start()
        {
            RefreshNodes();
            StartCoroutine(StartPathfindingRoutine());
            groundCheck = GetComponentInChildren<Grounded>();
        }

        private IEnumerator StartPathfindingRoutine()
        {
            while (true)
            {
                FindPathToPlayer();
                SelectAttack();
                yield return new WaitForSeconds(pathUpdateRate);
            }
        }
        // Character loop
        protected virtual void Update() { }
        #region init methods
        private void InitNodes()
        {
            if (nodeGrid is not null)
            {
                _nodes = nodeGrid.GetComponentsInChildren<Node>();
            }
        }
        void InitStats()
        {
            currentStats.jumpPower = maxStats.jumpPower;
            currentStats.acceleration = maxStats.acceleration;
            currentStats.deceleration = maxStats.deceleration; 
        }
        private void InitGrid()
        {
            GameObject[] allGrids = GameObject.FindGameObjectsWithTag("Grid");
            var enemyPos = transform.position.x;
            foreach (var grid in allGrids)
            {
                if (!HaveSameSign(enemyPos, grid.transform.position.x)) continue;
                nodeGrid = grid;
            }
        }

        private void InitTargetPlayer()
        {
            GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");
            var enemyPos = transform.position.x;
            foreach (var player in playerObjects)
            {
                if (!HaveSameSign(enemyPos, player.transform.position.x)) continue;
                targetPlayer = player.transform;
            }
        }
        #endregion
        #region movement
        private float CalculateTargetSpeed(float direction)
        {
            return Mathf.Approximately(direction, 0f) ? ApplyDeceleration(Rigidbody.linearVelocityX) : ApplyAcceleration(Rigidbody.linearVelocityX, direction);
        }
        private float ApplyDeceleration(float currentSpeed)
        {
            return Mathf.MoveTowards(currentSpeed, 0f, currentStats.deceleration * Time.deltaTime);
        }
        private float ApplyAcceleration(float currentSpeed, float direction)
        {
            return currentSpeed + currentStats.acceleration * direction * Time.deltaTime;
        }
        
        private void ApplySpeed(Vector3 direction)
        {
            var random = UnityEngine.Random.Range(0.9f, 1f);
            Vector3 moveDir = direction.normalized;
            float targetSpeed = CalculateTargetSpeed(moveDir.x);
            float clampedSpeed = Mathf.Clamp(targetSpeed, -maxStats.speed*random, maxStats.speed*random);
            Rigidbody.linearVelocity = new Vector2(clampedSpeed, Rigidbody.linearVelocity.y);
            if (!(Mathf.Abs(moveDir.x) > 0.1f)) return;
            var scale = transform.localScale;
            transform.localScale = new Vector3(moveDir.x > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x), scale.y,
                scale.z);
        }
        #endregion
        #region pathfinding
        protected void FindPathToPlayer()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
            if (distanceToPlayer < directChaseDistance)
            {
                _playerInRange = true;
                _currentPath = null;
                return;
            }
            _playerInRange = false;
            var closestNodeToPlayer = FindClosestNode(targetPlayer);
            var closestNodeToEnemy = FindClosestNode(transform);
            var newPath = AStar.CalculatePath(closestNodeToEnemy, closestNodeToPlayer);
            if (newPath is null || newPath.Count == 0) return;
            _currentPath = newPath;
            _nextNode = _currentPath.Peek();
            _playerInRange = false;
        }
        protected void FollowPath()
        {
            float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
            if (distanceToPlayer < directChaseDistance || _playerInRange)
            {
                ChaseDirectly();
                if (distanceToPlayer > pathAbandonDistance) _playerInRange = false;
                return;
            }
            if (_currentPath == null || _currentPath.Count == 0)
            {
                FindPathToPlayer();
                return;
            }
            _nextNode = _currentPath.Peek();
            Vector3 targetPos = _nextNode.transform.position;
            if (_nextNode.NodeType == NodeType.Jump && abilityToJump && IsGrounded)
            {
                if (Vector3.Distance(transform.position, targetPos) < waypointDistance)
                {
                    if (ShouldItJump(_nextNode))
                    {
                        TryPopTheNode();
                        StateMachine?.QueueNextState(new JumpState(this, StateMachine));
                        return;
                    }
                }
            }
            _stuckTimer += Time.deltaTime;
            if (_stuckTimer > 1f)
            {
                _stuckTimer = 0f;
                float distanceMoved = Vector3.Distance(transform.position, _lastStuckPosition);
                _lastStuckPosition = transform.position;
                if (distanceMoved < 0.2f && IsGrounded && abilityToJump)
                {
                    FindPathToPlayer();
                    StateMachine?.QueueNextState(new JumpState(this, StateMachine));
                    return;
                }
            }
            Vector3 direction = targetPos - transform.position;
            ApplySpeed(direction);
            if (Vector3.Distance(transform.position, targetPos) < waypointDistance)
            {
                TryPopTheNode();
            }
        }
        private void TryPopTheNode()
        {
            _currentPath.Pop();
            if (_currentPath.Count > 0)
            {
                _nextNode = _currentPath.Peek();
            }
        }
        private bool ShouldItJump(Node jumpNode)
        {
            if (_currentPath.Count < 2) return false;
            Node nextNode = _currentPath.ToArray()[1]; 
            float heightDistance = nextNode.transform.position.y - jumpNode.transform.position.y;
            return heightDistance > 0.5f;
        }
        protected void ChaseDirectly()
        {
            if (targetPlayer is null) return;
            
            Vector3 direction = targetPlayer.position - transform.position;
            ApplySpeed(direction);
        }
        protected Node FindClosestNode(Transform target)
        {
            Node closest = null;
            float minDistance = float.MaxValue;
            Vector3 targetPos = target.position;
            for (int i = 0; i < _nodes.Length; i++)
            {
                if (_nodes[i] == null) continue;
                float dist = (targetPos - _nodes[i].transform.position).sqrMagnitude;
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closest = _nodes[i];
                }
            }
            return closest;
        }
        #endregion
        
        private void SelectAttack()
        {
            if (targetPlayer == null)
            {
                _currentAttack = null;
                return;
            }
            float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
            BaseEnemyAttackData bestAttack = null;
            float bestScore = float.MaxValue;
            foreach (var attack in possibleAttacks)
            {
                if (!attack.CanAttack(transform, targetPlayer.transform)) 
                    continue; 
                float rangeDifference = Mathf.Abs(attack.AttackRange - distanceToPlayer);
                if (rangeDifference >= bestScore) 
                    continue;
                bestScore = rangeDifference;
                bestAttack = attack;
            }
            _currentAttack = bestAttack;
        }
        bool HaveSameSign(float a, float b)
        {
            return Math.Sign(a) == Math.Sign(b);
        }
        public Transform TargetPlayer => targetPlayer;
        public virtual void Die()
        {
            _healthManager.OnDeath -= Die;
            OnAnyEnemyDied?.Invoke(this);
            OnDied?.Invoke();
            NetworkServer.Destroy(gameObject);
        }
    }
}