using System;
using BaseScripts;
using Mirror;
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
        [Server]
        protected override void Shoot()
        {
            if (TryReload())
            {
                return;
            }
            var shootingDirection = Direction.x * shootingPosition.right;
            var hit = Physics2D.Raycast(shootingPosition.position, shootingDirection, bulletRange, LayerMask.GetMask("Enemy"));
            RpcShowBulletEffect();
            BulletCount--;
            if (!hit) return;
            _shotObject = hit.collider.GetComponent<BaseEntity>();
            // Tell the entity it was hit by this weapon
            _shotObject?.TakeDamageFromSource(Owner.GetComponent<NetworkIdentity>());
        }
        protected override void LinePrediction()
        {
            Vector3 start = shootingPosition.position;
            Vector3 dir = Direction.x * shootingPosition.right;
            Vector2 end = (Vector2)start + (Vector2)dir * bulletRange;
            PlayBulletEffect(start, end);
        }
    }
}