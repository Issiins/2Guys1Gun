using System;
using BaseScripts;
using Mirror;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace Weapons
{
    public class SMG : BaseWeapon
    {
        [SerializeField] private float shootingRandomness = 0.1f; 
        public override WeaponType Type => WeaponType.SMG;
        private void Awake()
        {
            _render = GetComponent<GameObject>();
        }
        [Server]
        protected override void Shoot()
        {
            if (TryReload())
            {
                return;
            }
            BulletCount--;
            float randomOffset = UnityEngine.Random.Range(-shootingRandomness, shootingRandomness);
            var shootingDirection = direction.x * shootingPosition.right;
            shootingDirection.y = randomOffset;
            var hit = Physics2D.Raycast(shootingPosition.position, shootingDirection, bulletRange, LayerMask.GetMask("Enemy"));
            if (!hit) return;
            _shotObject = hit.collider.GetComponent<BaseEntity>();
            // Tell the entity it was hit by this weapon
            _shotObject?.TakeDamageFromSource(Owner.GetComponent<NetworkIdentity>());
        }
    }
}