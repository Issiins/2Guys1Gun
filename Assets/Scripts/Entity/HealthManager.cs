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
            if (newValue <= 0)
                Kill();
        }
        public void Kill() 
        { 
            Destroy(gameObject); 
        }
        public void UpdateMaxHealth(float health) 
        { 
            maxHealth = health; 
        }
        public float SetDuration(float amount) 
        { 
            return amount; 
        }
        public float GetShieldAmount() 
        { 
            return shieldAmount; 
        }
        public void RemoveShield(float amount) 
        { 
            shieldAmount = Mathf.Max(0, shieldAmount - amount); 
        }
        public bool IsInvincible() 
        { 
            return isInvincible; 
        }
    
        public void SetInvincible(float duration) 
        { 
            isInvincible = true;
            Invoke(nameof(ResetInvincibility), duration);
        }
    
        private void ResetInvincibility() 
        { 
            isInvincible = false; 
        }
        public float GetMaxHealth()
        {
            return maxHealth;
        }
    }
}