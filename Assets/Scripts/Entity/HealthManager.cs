using System;
using UnityEngine;
using Mirror;
using PlayerScripts;
using PlayerScripts.HUD;

namespace Entity
{
    public class HealthManager : NetworkBehaviour, IHealthManager, IShield, IInvicibility, IHUD
    {
        [SerializeField] [SyncVar(hook = nameof(OnHealthChanged))] private float health = 100f;
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float shieldAmount;
        [SyncVar, SerializeField] private bool isInvincible;
        [SerializeField] private float iFrameDuration = 0.5f;
        [SerializeField] private AudioClip damagedSound; 
        private AudioSource _audioSource;
        private PlayerHUD _playerHUD;
        public event Action OnDeath;
        private void Awake()
        {
            health = maxHealth;
            _audioSource = GetComponent<AudioSource>();
        }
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
                if (shieldAmount <= 0)
                    GetComponent<Shield>()?.OnShieldBroken();
            }
            if (damage > 0)
            {
                RpcPlaySound();
                health -= damage;
            }
            if (health <= 0)
            {
                Kill();
            }
            else
            {
                SetInvincible(iFrameDuration);
            }
        }

        [ClientRpc]
        private void RpcPlaySound()
        {
            if(damagedSound == null) return;
            _audioSource.PlayOneShot(damagedSound, 0.2f);
        }
        [Server]
        public void Heal(float amount) 
        { 
            health = Mathf.Min(maxHealth, health + amount); 
        }
        private void OnHealthChanged(float oldValue, float newValue)
        {
            _playerHUD?.UpdateHealth(newValue, maxHealth);
        }
        [Server]
        public void Kill() 
        {
            if (health > 0) 
                health = 0;
            OnDeath?.Invoke();
        }
        public void UpdateMaxHealth(float amount) => maxHealth = amount; 
        public float SetDuration(float amount) => amount;
        public void SetShield(float amount) => shieldAmount = amount;
        public float GetShieldAmount() => shieldAmount;
        public void RemoveShield(float amount) => shieldAmount = Mathf.Max(0, shieldAmount - amount);
        public bool IsInvincible() => isInvincible;
        public void SetInvincible(float duration) 
        { 
            if (!isServer) return;
            isInvincible = true;
            CancelInvoke(nameof(ResetInvincibility)); 
            Invoke(nameof(ResetInvincibility), duration);
        }
        private void ResetInvincibility() => isInvincible = false;
        public float GetMaxHealth() => maxHealth;
        public void SetHUD(PlayerHUD hud)
        {
            _playerHUD = hud;
            _playerHUD?.UpdateHealth(health, maxHealth);
        }
    }
}