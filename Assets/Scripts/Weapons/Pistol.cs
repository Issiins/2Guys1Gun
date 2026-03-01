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
            stats = new WeaponStats(Type);
            _render = GetComponent<GameObject>();
        }
        private void Start()
        {
            damage = stats.Damage;
            magazineSize = stats.MagazineSize;
            weight = stats.Weight;
            bulletRange = stats.BulletRange;
            damageReductionDistance = stats.DamageReductionDistance;
            BulletCount = magazineSize;
        }
        
        protected override void Shoot()
        {
            if (BulletCount == 0)
            {
                Reload(); return;
            }
            var hit = Physics2D.Raycast(shootingPosition.position, shootingPosition.right, bulletRange, LayerMask.GetMask("Enemy"));
            BulletCount--;
            /* TODO Delete this */ 
            Debug.DrawRay(shootingPosition.position, shootingPosition.right * bulletRange, Color.purple, 0.2f); 
            if (!hit) return;
            _shotObject = hit.collider.GetComponent<BaseEntity>();
            Debug.Log("Enemy object was hit");
            // Tell the entity it was hit by this weapon
            _shotObject?.TakeDamageFromSource(this);
        }
    }
}