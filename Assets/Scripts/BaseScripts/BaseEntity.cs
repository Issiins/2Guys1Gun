using System;
using Entity;
using PlayerScripts;
using UnityEngine;

namespace BaseScripts
{
    public class BaseEntity : MonoBehaviour
    {
        [SerializeField] protected RuntimeStats currentStats;
        [SerializeField] protected MaxStats maxStats;
        private DamageCalculator _damageCalculator;
        private HealthManager _healthManager;
        private Collider2D _col;
        
        void Start()
        {
            _col = GetComponent<Collider2D>();
            _healthManager = GetComponent<HealthManager>();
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
    }
}