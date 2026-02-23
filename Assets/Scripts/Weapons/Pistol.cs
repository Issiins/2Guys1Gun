using System;
using BaseScripts;
using UnityEngine;

namespace Weapons
{
    public class Pistol : BaseWeapon
    {
        public override WeaponType Type => WeaponType.Pistol;
        [SerializeField] private WeaponStats stats;
        private void Awake()
        {
            stats = new WeaponStats(Type);
            _weapon = GetComponent<GameObject>();
        }
        private void Start()
        {
            damage = stats.Damage;
            magazineSize = stats.MagazineSize;
            weight = stats.Weight;
            bulletRange = stats.BulletRange;
            damageReductionDistance = stats.DamageReductionDistance;
        }
        
        public override void Shoot()
        {
            var hit = Physics2D.Raycast(transform.position, transform.right, bulletRange, LayerMask.GetMask("Enemy"));
            if (hit)
            {
                _baseEntity = hit.collider.GetComponent<BaseEntity>();
                if (_baseEntity != null)
                {
                    // Tell the entity it was hit by this weapon
                    _baseEntity.TakeDamageFromSource(this);
                }

            }
        }
    }
}