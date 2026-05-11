using BaseScripts;
using Mirror;
using UnityEngine;

namespace Weapons
{
    public class Shotgun : BaseWeapon
    {
        [SerializeField] private float bulletGap = 0.10f;
        public override WeaponType Type  => WeaponType.Shotgun;
        [Server]
        protected override void Shoot()
        {
            if (TryReload()) return;
            BulletCount -= 3;
            float[] angles = { -bulletGap*100, 0f, bulletGap*100 };
            var starts = new Vector3[3];
            var ends = new Vector3[3];
            for (int i = 0; i < angles.Length; i++)
            {
                var baseDir = Direction.x * shootingPosition.right;
                var dir = Quaternion.Euler(0, 0, angles[i] * Direction.x) * baseDir;
                Vector3 start = shootingPosition.position;
                starts[i] = start;
                var hit = Physics2D.Raycast(start, dir, bulletRange, LayerMask.GetMask("Enemy"));
                ends[i] = hit ? (Vector3)hit.point : start + (Vector3)((Vector2)dir * bulletRange);
                if (!hit) continue;
                ShotObject = hit.collider.GetComponent<BaseEntity>();
                ShotObject?.TakeDamageFromSource(Owner.GetComponent<NetworkIdentity>());
            }
            RpcShowBulletEffect(starts, ends);
        }
        protected override void LinePrediction(Vector3[] starts, Vector3[] ends)
        {
            for (int i = 0; i < starts.Length; i++)
                PlayBulletEffect(starts[i], ends[i]);
        }
    }
}