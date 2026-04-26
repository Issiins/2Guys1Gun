using System;
using Entity;
using Entity.Enemy;
using JetBrains.Annotations;
using Mirror;
using Network;
using PlayerScripts;
using UnityEngine;

namespace BaseScripts
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(HealthManager))]
    public class BaseEntity : NetworkBehaviour
    {
        [Header("Current Stats")] [SerializeField]
        protected RuntimeStats currentStats;
        [SerializeField] private float gravityMultiplier = 2f;
        [Header("Max stats")]
        [SerializeField] protected MaxStats maxStats;
        private DamageCalculator _damageCalculator;
        protected HealthManager _healthManager;
        public Rigidbody2D Rigidbody { get; private set; }
        public SpriteRenderer SpriteRenderer { get; private set; }
        [CanBeNull] public Animator Animator { get; private set; }
        protected virtual void Awake()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            _healthManager = GetComponent<HealthManager>();
            SpriteRenderer = GetComponent<SpriteRenderer>();
            Animator = GetComponent<Animator>();
            _damageCalculator = new DamageCalculator(_healthManager); 
        }
        public override void OnStartServer()
        {
            base.OnStartServer();
            _healthManager.OnDeath += OnDeath;
        }
        public override void OnStopServer()
        {
            if (_healthManager != null)
            {
                _healthManager.OnDeath -= OnDeath;
            }
            base.OnStopServer();
        }
        [Server]
        protected virtual void OnDeath()
        {
            NetworkServer.Destroy(gameObject);
        }

        public void TakeDamageFromSource(NetworkIdentity attackerID)
        {
            CmdTakeDamageFromSource(attackerID);
        }
        [Command(requiresAuthority = false)]
        private void CmdTakeDamageFromSource(NetworkIdentity attackerID)
        {
            if (attackerID == null) return;
            var source = attackerID.GetComponent<IDamageSource>();
            _damageCalculator.ProcessHit(source, currentStats);
        }

        protected virtual void FixedUpdate()
        {
            Rigidbody.AddForce(Physics2D.gravity * gravityMultiplier, ForceMode2D.Force);
        }
        public HealthManager GetHealthManager() => _healthManager;
    }
}