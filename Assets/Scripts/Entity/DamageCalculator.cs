using PlayerScripts;
using UnityEngine;

namespace Entity
{
    public class DamageCalculator
    {
        private const float DamageConf = 1.5f; 
        private readonly IHealthManager _health;
        private readonly IShield _shield;
        private readonly IInvicibility _invincibility;
    
        public DamageCalculator(HealthManager manager)
        {
            _health = manager;
            _shield = manager;
            _invincibility = manager;
        }
    
        private float CalculateDamage(IDamageSource source, RuntimeStats objectStats)
        {
            if (_invincibility.IsInvincible())
            {
                return 0f;
            }
            float damage = DamageConf*source.DamageAmount;
            damage = ApplyDefense(damage, objectStats.defence); // Reduce damage 
            
            return damage;
        }
        private float ApplyDefense(float damage, float defense)
        {
            return damage - defense/2;
        }

        private float ShieldAbsoption(float damage)
        {
            float shieldAmount = _shield.GetShieldAmount();
            if (shieldAmount > 0)
            {
                float absorbed = Mathf.Min(shieldAmount, damage);
                _shield.RemoveShield(absorbed);
                return damage - absorbed;
            }
            return damage;
        }

        public void ProcessHit(IDamageSource source, RuntimeStats stats)
        {
            float damageOutput = CalculateDamage(source, stats);
            damageOutput = ShieldAbsoption(damageOutput);
            if (damageOutput > 0)
            {
                _health.TakeDamage(damageOutput);
            }
        }
    }
}