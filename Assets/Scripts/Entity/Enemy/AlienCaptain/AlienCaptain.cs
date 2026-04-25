using BaseScripts;
using Entity.Enemy.States;
using UnityEngine;

namespace Entity.Enemy
{
    public class AlienCaptain : BaseEnemy
    {
        private static readonly int Attacking = Animator.StringToHash("Attacking");
        private static readonly int Teleport = Animator.StringToHash("Teleport");
        [Header("Captain Settings")]
        [SerializeField] private float teleportCooldown = 15f;
        [SerializeField] private int stepsAway = 8;
        [SerializeField] private float teleportWarningTime = 3f;
        private float _teleportTimer;
        protected override void Start()
        {
            base.Start();
            _teleportTimer = teleportCooldown;
            StateMachine?.QueueNextState(new ChaseState(this, StateMachine));
        }
        public override void Move() { }
        public override void Jump() { }
        protected override void Update()
        {
            base.Update();
            if (!isServer || targetPlayer == null) return;
            _teleportTimer -= Time.deltaTime;
            Animator.SetBool(Teleport, _teleportTimer <= teleportWarningTime);
            if (_teleportTimer <= 0)
            {
                Animator.SetBool(Teleport, false);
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
            Animator.SetBool(Attacking, false);
        }
        public override void Attack()
        {
            if (StateMachine == null || CurrentAttack == null) return;
            Animator.SetBool(Attacking, true);
            StateMachine.QueueNextState(new AttackState(this, StateMachine, CurrentAttack));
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