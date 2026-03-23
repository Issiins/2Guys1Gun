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
        private void Awake()
        {
            _render = GetComponent<GameObject>();
        }
    }
}