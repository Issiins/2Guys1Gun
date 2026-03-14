using System;
using Entity;
using JetBrains.Annotations;
using PlayerScripts;
using UnityEngine;

namespace BaseScripts
{
    [RequireComponent(typeof(Rigidbody2D),typeof(Collider2D), typeof(HealthManager))]
    public class BaseEntity : MonoBehaviour
    {
        [Header("Current Stats")] [SerializeField]
        protected RuntimeStats currentStats;
        [SerializeField] private float gravityMultiplier = 2f;
        [Header("Max stats")]
        [SerializeField] protected MaxStats maxStats;
        private DamageCalculator _damageCalculator;
        private HealthManager _healthManager;
        public Rigidbody2D Rigidbody { get; private set; }
        public SpriteRenderer SpriteRenderer {get; private set;}
        [CanBeNull] public Animator Animator { get; private set; }
        protected virtual void Awake()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            _healthManager = GetComponent<HealthManager>();
            SpriteRenderer = GetComponent<SpriteRenderer>();
            Animator = GetComponent<Animator>();
        }
        public void TakeDamageFromSource(IDamageSource source)
        {
            DamageCalculator calculator = new DamageCalculator(_healthManager);
            calculator.ProcessHit(source, currentStats);
            
            if (!_healthManager.IsAlive())
            {
                _healthManager.Kill();
            }
        }

        protected virtual void FixedUpdate()
        {
            Rigidbody.AddForce(Physics2D.gravity*gravityMultiplier, ForceMode2D.Force);
        }
    }
}