using BaseScripts;
using UnityEngine;

namespace Weapons
{
    public class Rifle : BaseWeapon
    {
        public override WeaponType Type => WeaponType.Rifle;
        protected override void Shoot()
        {
            if (TryReload())
            {
                return;
            }
            var shootingDirection = direction.x * shootingPosition.right;
            var hit = Physics2D.Raycast(shootingPosition.position, shootingDirection, bulletRange, LayerMask.GetMask("Enemy"));
            BulletCount--;
            if (!hit) return;
            _shotObject = hit.collider.GetComponent<BaseEntity>();
            // Tell the entity it was hit by this weapon
            _shotObject?.TakeDamageFromSource(this);
        }

        private void Awake()
        {
            _render = GetComponent<GameObject>();
        }
    }
}