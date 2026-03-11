using System.Collections.Generic;
using System.Linq;
using System.Net;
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
        [SerializeField] protected float pathUpdateRate = 1f;
        [SerializeField] protected float directChaseDistance = 3f;
        [SerializeField] protected float pathAbandonDistance = 5f;
        protected Grounded groundCheck;
        protected EnemyStateMachine StateMachine { get; private set; }
        private bool _playerInRange = false;
        private Node[] _nodes;
        private float _pathUpdateTimer;
        private Stack<Node> _currentPath;
        private Node _nextNode;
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
            if (_pathUpdateTimer > 0f) {;return;}
            if (!_playerInRange && (_currentPath == null || _currentPath.Count == 0 || HasReachedNode(_nextNode)))
            {
                FindPathToPlayer();
            }
            _pathUpdateTimer = pathUpdateRate;
        }
        private void InitNodes()
        {
            if (nodeGrid != null)
            {
                _nodes = nodeGrid.GetComponentsInChildren<Node>();
            }
        }

        protected void FindPathToPlayer()
        {
            float distanceToPlayer= Vector3.Distance(transform.position, targetPlayer.position);
            if (distanceToPlayer < directChaseDistance)
            {
                _playerInRange = true;
                _currentPath = null;
                return;
            }
            
            _playerInRange = false;
            var closestNodeToPlayer = FindClosestNode(targetPlayer);
            var closestNodeToEnemy = FindClosestNode(transform);
            
            var newPath = AStar.CalculatePath(closestNodeToEnemy, closestNodeToPlayer, _nodes);

            if (newPath is null || newPath.Count == 0) return;
            _currentPath = newPath;
            _nextNode = _currentPath.Peek();
            _playerInRange = false;
            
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
            var closestNode = FindClosestNode(transform);
            if (_currentPath is null || _currentPath.Count == 0 || _playerInRange) 
            {
                ChaseDirectly();
                var distanceToTheNode = Vector2.Distance(transform.position, closestNode.transform.position);
                var distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.position);
                if (!(distanceToTheNode < distanceToPlayer)) return;
                _playerInRange = false;
                FindPathToPlayer();
                return;
            }

            _nextNode = _currentPath.Peek();
            if (_nextNode is JumpNode && abilityToJump && IsGrounded) 
            {
                float distanceToJumpNode = Vector3.Distance(transform.position, _nextNode.transform.position);
                if (distanceToJumpNode <= waypointDistance) 
                {
                    StateMachine?.TransitionToJump();
                    TryPopTheNode();
                    return;
                }
            }
            var targetPosition = _nextNode.transform.position;
            var directionToNode = targetPosition - transform.position;
            ApplySpeed(directionToNode);
            
            float distanceToNode = Vector3.Distance(transform.position, targetPosition);
            
            if (distanceToNode >= waypointDistance) return;
            TryPopTheNode();
        }
        private void TryPopTheNode()
        {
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
        protected Node FindClosestNode(Transform target)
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
        private bool HasReachedNode(Node node)
        {
            if (node is null) return true;
            float distanceToNode = Vector3.Distance(transform.position, node.transform.position);
            return distanceToNode < waypointDistance;
        }
        
        public Transform TargetPlayer => targetPlayer;
    }
}