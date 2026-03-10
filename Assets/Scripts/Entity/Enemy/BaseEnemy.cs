using System.Collections.Generic;
using System.Linq;
using BaseScripts;
using NUnit.Framework;
using PathFinding;
using PathFinding.Nodes;
using PlayerScripts;
using UnityEngine;

namespace Entity.Enemy
{
    public abstract class BaseEnemy : BaseEntity
    {
        [Header("Enemy settings")] 
        [SerializeField] protected Transform targetPlayer; 
        [SerializeField] private GameObject nodeGrid;
        [SerializeField] protected bool abilityToJump = true;
        [SerializeField] protected float waypointDistance = 0.5f;
        [SerializeField] protected float pathUpdateRate = 0.2f;
        private Vector3? _currentTargetPosition;
        protected Grounded groundCheck;
        protected EnemyStateMachine StateMachine { get; private set; }
        private bool _playerInRange = false;
        private BaseNode[] _nodes;
        private float _pathUpdateTimer;
        private Stack<BaseNode> _currentPath;
        private BaseNode _nextNode;
        public abstract void Attack();
        public abstract void Move();
        public abstract void Jump();

        public bool IsGrounded => groundCheck.IsGrounded;
        protected override void Awake()
        {
            base.Awake();
            StateMachine = GetComponent<EnemyStateMachine>();
        }
        protected virtual void Start()
        {
            InitNodes();
            InitStats();
            FindPathToPlayer();
            groundCheck = GetComponentInChildren<Grounded>();
        }

        protected virtual void Update()
        {
            _pathUpdateTimer -= Time.deltaTime;
            if (_pathUpdateTimer > 0f) return;
            if (_currentPath == null || _currentPath.Count == 0 || _playerInRange || (_nextNode is not null && !HasReachedNode(_nextNode)))
            {
                FindPathToPlayer();
            }
            _pathUpdateTimer = pathUpdateRate;
        }
        private void InitNodes()
        {
            if (nodeGrid != null)
            {
                _nodes = nodeGrid.GetComponentsInChildren<BaseNode>();
            }
        }

        protected void FindPathToPlayer()
        {
            float distanceToPlayer= Vector3.Distance(transform.position, targetPlayer.position);
            if (distanceToPlayer < waypointDistance)
            {
                _playerInRange = true;
                _currentPath = null;
                return;
            }
            
            _playerInRange = false;
            
            var closestNodeToPlayer = FindClosestNode(targetPlayer);
            var closestNodeToEnemy = FindClosestNode(transform);
            
            if(closestNodeToEnemy is null || closestNodeToPlayer is null) return;
            
            
            _currentPath = AStar.CalculatePath(closestNodeToEnemy, closestNodeToPlayer, _nodes);

            if (_currentPath == null || _currentPath.Count == 0)
                return;
            _currentPath.Pop();
            if (_currentPath.Count == 0)
                return;
            _nextNode = _currentPath.Peek();
        }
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
        protected void FollowPath()
        {
            if (_currentPath is null || _currentPath.Count == 0 || _playerInRange) 
            {
                ChaseDirectly();
                var closestNode = FindClosestNode(transform);
                if (Vector2.Distance(transform.position, closestNode.transform.position) <
                    Vector2.Distance(transform.position, targetPlayer.transform.position))
                {
                    _playerInRange = false;
                }
                return;
            }

            _nextNode = _currentPath.Peek();
            if (_nextNode is JumpNode && abilityToJump && IsGrounded) 
            {
                float distanceToJumpNode = Vector3.Distance(transform.position, _nextNode.transform.position);
                if (distanceToJumpNode < waypointDistance) 
                {
                    StateMachine?.TransitionToJump();
                    return;
                }
            }

            var targetPosition = _nextNode.transform.position;
            var directionToNode = targetPosition - transform.position;
            ApplySpeed(directionToNode);
            
            float distanceToNode = Vector3.Distance(transform.position, targetPosition);
            
            if (distanceToNode >= waypointDistance) return;
            _currentPath.Pop();
            if (_currentPath.Count > 0)
            {
                _nextNode = _currentPath.Peek();
            }
        }
        protected void ChaseDirectly()
        {
            if (targetPlayer is null) return;
            
            Vector3 direction = targetPlayer.position - transform.position;
            ApplySpeed(direction);
        }

        private void ApplySpeed(Vector3 direction)
        {
            Vector3 moveDir = direction.normalized;
            float targetSpeed = CalculateTargetSpeed(moveDir.x);
            float clampedSpeed = Mathf.Clamp(targetSpeed, -maxStats.speed, maxStats.speed);
            Rigidbody.linearVelocity = new Vector2(clampedSpeed, Rigidbody.linearVelocity.y);
        }
        protected BaseNode FindClosestNode(Transform target)
        {
            if(_nodes == null || _nodes.Length == 0) return null; 
            return _nodes.OrderBy(node => Vector3.Distance(node.transform.position, target.position)).FirstOrDefault();
        }
        void InitStats()
        {
            currentStats.jumpPower = maxStats.jumpPower;
            currentStats.acceleration = maxStats.acceleration;
            currentStats.deceleration = maxStats.deceleration; 
        }
        private bool HasReachedNode(BaseNode node)
        {
            if (node is null) return true;
            float distanceToNode = Vector3.Distance(transform.position, node.transform.position);
            return distanceToNode < waypointDistance;
        }
        
        public Transform TargetPlayer => targetPlayer;
    }
}