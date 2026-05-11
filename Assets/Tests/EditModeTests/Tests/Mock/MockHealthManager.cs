using Entity;
using UnityEngine;

namespace Tests.EditModeTests.Tests.Mock
{
    public class MockHealthManager : IHealthManager, IShield, IInvicibility
    {
        public float Health = 100f;
        public float MaxHealth = 100f;
        public float Shield = 0f;
        public bool Invincible = false;
        public float LastDamageTaken = 0f;

        public void TakeDamage(float damage) { LastDamageTaken = damage; Health -= damage; }
        public void Heal(float amount) => Health = Mathf.Min(MaxHealth, Health + amount);
        public void Kill() { Health = 0f; }
        public void UpdateMaxHealth(float amount) => MaxHealth = amount;
        public float SetDuration(float amount) => amount;
        public float GetShieldAmount() => Shield;
        public void RemoveShield(float amount) => Shield = Mathf.Max(0, Shield - amount);
        public bool IsInvincible() => Invincible;
        public void SetInvincible(float duration) => Invincible = true;
    }
}