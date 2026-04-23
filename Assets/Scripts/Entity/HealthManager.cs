using System;
using UnityEngine;
using Mirror;

namespace Entity
{
    public class HealthManager : NetworkBehaviour, IHealthManager, IShield, IInvicibility
    {
        [SerializeField] [SyncVar(hook = nameof(OnHealthChanged))] private float health = 100f;
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float shieldAmount = 0f;
        [SerializeField] private bool isInvincible = false;
        public event Action OnDeath;
        public override void OnStartServer()
        {
            base.OnStartServer();
            health = maxHealth;
        }
        [Server]
        public void TakeDamage(float damage) 
        { 
            if (isInvincible) return; 
            if (shieldAmount > 0)
            {
                float shieldDamage = Mathf.Min(shieldAmount, damage);
                shieldAmount -= shieldDamage;
                damage -= shieldDamage;
            }
            health -= damage;
        }
        public void Heal(float amount) 
        { 
            health = Mathf.Min(maxHealth, health + amount); 
        }
        private void OnHealthChanged(float oldValue, float newValue)
        {
            if (!isServer) return;
            if (newValue <= 0)
                Kill();
        }
        [Server]
        public void Kill() 
        {
            if (health > 0) 
                health = 0;
            OnDeath?.Invoke();
        }
        public void UpdateMaxHealth(float health) 
        { 
            maxHealth = health; 
        }
        public float SetDuration(float amount) => amount;
        public float GetShieldAmount() => shieldAmount;
        public void RemoveShield(float amount) => shieldAmount = Mathf.Max(0, shieldAmount - amount);
        public bool IsInvincible() => isInvincible;
        public void SetInvincible(float duration) 
        { 
            isInvincible = true;
            Invoke(nameof(ResetInvincibility), duration);
        }
        private void ResetInvincibility() => isInvincible = false;

        public float GetMaxHealth() => maxHealth;
    }
}