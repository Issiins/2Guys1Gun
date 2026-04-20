using Mirror;
using PlayerScripts;
using UnityEngine;

namespace Entity.Enemy.Attacks
{
    public class Projectile : NetworkBehaviour, IDamageSource
    {
        [SerializeField] private bool destroyOnHit = true;
        [SerializeField] private float impactForceMultiplier = 1f;
        public float DamageAmount => _damage;
        public GameObject Owner => _ownerGameObject;
        private Rigidbody2D _rb;
        private float _damage;
        private GameObject _ownerGameObject;
        private NetworkIdentity _ownerNetIdentity;
        private float _knockback;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }
        
        public void Initialize(Vector2 velocity, float dmg, float kb, NetworkIdentity ownerNetId, float lifetime = 4f)
        {
            _damage = dmg;
            _knockback = kb;
            _ownerNetIdentity = ownerNetId;
            _ownerGameObject = ownerNetId != null ? ownerNetId.gameObject : null;
            if (_rb != null)
                _rb.linearVelocity = velocity;

            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<Player>(out var player))
            {
                player.TakeDamageFromSource(_ownerNetIdentity);
                TakeKnockback(player.Rigidbody);
                if (destroyOnHit)
                    Destroy(gameObject);
            }
            else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
            {
                Destroy(gameObject);
            }
        }

        private void TakeKnockback(Rigidbody2D playerRb)
        {
            if (playerRb == null) return;

            Vector2 direction = (playerRb.transform.position - transform.position).normalized;
            playerRb.AddForce(direction * _knockback * impactForceMultiplier, ForceMode2D.Impulse);
        }
    }
}