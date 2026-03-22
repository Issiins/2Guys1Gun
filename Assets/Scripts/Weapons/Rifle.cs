using BaseScripts;
using Mirror;
using UnityEngine;

namespace Weapons
{
    public class Rifle : BaseWeapon
    {
        public override WeaponType Type => WeaponType.Rifle;
        [Server]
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
            _shotObject?.TakeDamageFromSource(Owner.GetComponent<NetworkIdentity>());
        }

        private void Awake()
        {
            _render = GetComponent<GameObject>();
        }
    }
}