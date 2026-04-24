using BaseScripts;
using Entity.Enemy.States;
using UnityEngine;

namespace Entity.Enemy
{
    public class SpaceshipCaptain : BaseEnemy
    {
        [Header("Captain Settings")] [SerializeField]
        private float teleportCooldown = 15f;

        [SerializeField] private int stepsAway = 8;
        private float _teleportTimer;

        protected override void Start()
        {
            base.Start();
            _teleportTimer = teleportCooldown;
            if (StateMachine != null)
            {
                StateMachine.QueueNextState(new ChaseState(this, StateMachine));
            }
        }

        public override void Move()
        {
        }

        public override void Jump()
        {
        }

        protected override void Update()
        {
            base.Update();
            if (!isServer || targetPlayer == null) return;
            _teleportTimer -= Time.deltaTime;
            if (_teleportTimer <= 0)
            {
                TeleportRelatively();
                _teleportTimer = teleportCooldown;
                StateMachine?.QueueNextState(new ChaseState(this, StateMachine));
            }
            if (CurrentAttack == null) return;
            float distSqr = (targetPlayer.position - transform.position).sqrMagnitude;
            float rangeSqr = CurrentAttack.AttackRange * CurrentAttack.AttackRange;
            if (distSqr <= rangeSqr)
            {
                Attack();
            }
        }
        public override void Attack()
        {
            if (StateMachine != null && CurrentAttack != null)
            {
                StateMachine.QueueNextState(new AttackState(this, StateMachine, CurrentAttack));
            }
        }
        private void TeleportRelatively()
        {
            Node playerNode = FindClosestNode(targetPlayer);
            if (playerNode == null) return;

            Node destination = GetRandomNodeAtDistance(playerNode, stepsAway);
            if (destination != null)
            {
                transform.position = destination.transform.position;
            }
        }

        private Node GetRandomNodeAtDistance(Node start, int depth)
        {
            Node current = start;
            for (int i = 0; i < depth; i++)
            {
                if (current.Neighbours == null || current.Neighbours.Count == 0) break;
                current = current.Neighbours[Random.Range(0, current.Neighbours.Count)];
            }

            return current;
        }
    }
}