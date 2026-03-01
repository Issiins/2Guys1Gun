using BaseScripts;
using UnityEngine;

namespace Weapons
{
    public class Shotgun : BaseWeapon
    {
        [SerializeField] private float bulletGap = 0.10f;
        public override WeaponType Type  => WeaponType.Shotgun;
        protected override void Shoot()
        {
            if (BulletCount == 0)
            {
                Reload(); return;
            }
            BulletCount -= 3;
            Vector3 offset = new Vector3(0F, -bulletGap, 0F);
            for (var i = 0; i < 3; i++)
            {
                var hit = Physics2D.Raycast(shootingPosition.position, direction.x*shootingPosition.right + offset, bulletRange,
                    LayerMask.GetMask("Enemy"));
                offset.y += bulletGap; 
                if (!hit) continue;
                _shotObject = hit.collider.GetComponent<BaseEntity>();
                _shotObject?.TakeDamageFromSource(this);
            }
            
        }
        private void Awake()
        {
            _render = GetComponent<GameObject>();
        }
    }
}