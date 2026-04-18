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
            Vector3 start = shootingPosition.position;
            float randomOffset = UnityEngine.Random.Range(-shootingRandomness, shootingRandomness);
            var shootingDirection = Direction.x * shootingPosition.right;
            shootingDirection.y = randomOffset;
            
            var hit = Physics2D.Raycast(shootingPosition.position, shootingDirection, bulletRange, LayerMask.GetMask("Enemy"));
            RpcShowBulletEffect(start, hit ? hit.point : start + shootingDirection * bulletRange);
            if (!hit) return;
            _shotObject = hit.collider.GetComponent<BaseEntity>();
            _shotObject?.TakeDamageFromSource(Owner.GetComponent<NetworkIdentity>());
        }
        [ClientRpc]
        protected override void LinePrediction()
        {
            Vector3 start = shootingPosition.position;
            Vector3 dir = Direction.x * shootingPosition.right;
            dir.y += UnityEngine.Random.Range(-shootingRandomness, shootingRandomness);
            Vector2 end = (Vector2)start + (Vector2)dir * bulletRange;
            RaycastHit2D hit = Physics2D.Raycast(start, dir, bulletRange, LayerMask.GetMask("Enemy"));
            if (hit) end = hit.point;
            BulletLineEffect.Shoot(start, end);
        }
    }
}