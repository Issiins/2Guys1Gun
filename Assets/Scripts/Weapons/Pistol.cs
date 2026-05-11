using BaseScripts;
using Mirror;
using UnityEngine;

namespace Weapons
{
    public class Pistol : BaseWeapon
    {
        public override WeaponType Type => WeaponType.Pistol;
        [Server]
        protected override void Shoot()
        {
            if (TryReload()) return;
            var dir = Direction.x * shootingPosition.right;
            Vector3 start = shootingPosition.position;
            var hit = Physics2D.Raycast(start, dir, bulletRange, LayerMask.GetMask("Enemy", "Ground"));
            Vector3 end = hit ? (Vector3)hit.point : start + (Vector3)((Vector2)dir * bulletRange);
            RpcShowBulletEffect(new[] { start }, new[] { end });
            BulletCount--;
            if (!hit) return;
            ShotObject = hit.collider.GetComponent<BaseEntity>();
            ShotObject?.TakeDamageFromSource(Owner.GetComponent<NetworkIdentity>());
        }
        protected override void LinePrediction(Vector3[] starts, Vector3[] ends)
        {
            PlayBulletEffect(starts[0], ends[0]);
        }
    }
}