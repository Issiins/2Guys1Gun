using System;
using UnityEngine;

namespace Entity
{
    public class HealthManager : MonoBehaviour, IHealthManager, IShield, IInvicibility
    {
        [SerializeField] private float health = 100f;
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float shieldAmount = 0f;
        [SerializeField] private bool isInvincible = false;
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

        public bool IsAlive()
        {
            return health > 0;
        }
        public void Heal(float amount) 
        { 
            health = Mathf.Min(maxHealth, health + amount); 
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
    }
}