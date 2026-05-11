using BaseScripts;
using Mirror;
using UnityEngine;

namespace Weapons
{
    public class SMG : BaseWeapon
    {
        [SerializeField] private float shootingRandomness = 0.1f; 
        public override WeaponType Type => WeaponType.SMG;
        [Server]
        protected override void Shoot()
        {
            if (TryReload()) return;
            BulletCount--;
            var baseDir = Direction.x * shootingPosition.right;
            float randomAngle = Random.Range(-shootingRandomness * 90f, shootingRandomness * 90f);
            var dir = Quaternion.Euler(0, 0, randomAngle * Direction.x) * baseDir;
            Vector3 start = shootingPosition.position;
            Vector3 end = start + (Vector3)((Vector2)dir * bulletRange);
            var hit = Physics2D.Raycast(start, dir, bulletRange, LayerMask.GetMask("Enemy", "Ground"));
            if (hit) end = hit.point;
            RpcShowBulletEffect(new[] { start }, new[] { end });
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