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
            if (TryReload())
            {
                return;
            }
            BulletCount -= 3;
            RpcShowBulletEffect();
            Vector3 offset = new Vector3(0F, -bulletGap, 0F);
            for (var i = 0; i < 3; i++)
            {
                var shootingDirection = Direction.x * shootingPosition.right;
                var hit = Physics2D.Raycast(shootingPosition.position, shootingDirection + offset, bulletRange,
                    LayerMask.GetMask("Enemy"));
                offset.y += bulletGap; 
                if (!hit) continue;
                _shotObject?.TakeDamageFromSource(Owner.GetComponent<NetworkIdentity>());
            }
            
        }
        [Client]
        protected override void LinePrediction()
        {
            Vector3 start = shootingPosition.position;
            Vector3 dir = Direction.x * shootingPosition.right;
            
            for (int i = 0; i < 3; i++)
            {
                Vector3 pelletDir = dir + new Vector3(0, -bulletGap + i * bulletGap, 0);
                Vector2 end = (Vector2)start + (Vector2)pelletDir * bulletRange;

                PlayBulletEffect(start, end);
            }
        }
        private void Awake()
        {
            _render = GetComponent<GameObject>();
        }
    }
}