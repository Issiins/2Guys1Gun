using System;
using BaseScripts;
using UnityEngine;

namespace Weapons
{
    public class Pistol : BaseWeapon
    {
        public override WeaponType Type => WeaponType.Pistol;
        private void Awake()
        {
            _render = GetComponent<GameObject>();
        }
        
        protected override void Shoot()
        {
            if (BulletCount == 0)
            {
                Reload(); return;
            }
            var shootingDirection = direction.x * shootingPosition.right;
            var hit = Physics2D.Raycast(shootingPosition.position, shootingDirection, bulletRange, LayerMask.GetMask("Enemy"));
            BulletCount--;
            /* TODO Delete this */ 
            Debug.DrawRay(shootingPosition.position, shootingDirection * bulletRange, Color.red, 2f); 
            if (!hit) return;
            _shotObject = hit.collider.GetComponent<BaseEntity>();
            Debug.Log("Enemy object was hit");
            // Tell the entity it was hit by this weapon
            _shotObject?.TakeDamageFromSource(this);
        }
    }
}