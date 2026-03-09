using System;
using BaseScripts;
using UnityEngine;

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

        protected override void Shoot()
        {
            if (TryReload())
            {
                return;
            }
            float randomOffset = UnityEngine.Random.Range(-shootingRandomness, shootingRandomness);
            var shootingDirection = direction.x * shootingPosition.right;
            shootingDirection.y = randomOffset;
            Debug.DrawRay(shootingPosition.position, shootingDirection * bulletRange, Color.red, 2f); // TODO Delete this
            var hit = Physics2D.Raycast(shootingPosition.position, shootingDirection, bulletRange, LayerMask.GetMask("Enemy"));
            if (!hit) return;
            _shotObject = hit.collider.GetComponent<BaseEntity>();
            Debug.Log("Enemy object was hit");
            // Tell the entity it was hit by this weapon
            _shotObject?.TakeDamageFromSource(this);
        }
    }
}