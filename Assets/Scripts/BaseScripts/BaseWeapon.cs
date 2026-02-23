using Entity;
using UnityEngine;
using Weapons;

namespace BaseScripts
{
    public abstract class BaseWeapon : MonoBehaviour, IDamageSource
    {
        protected GameObject _weapon;
        protected BaseEntity _baseEntity;
        public abstract WeaponType Type { get; }
        protected int BulletCount;
        [SerializeField] protected int magazineSize;
        [SerializeField] protected float damage = 10f;
        [SerializeField] protected float weight;
        [SerializeField] protected float bulletRange;
        [SerializeField] protected float damageReductionDistance;
        public float DamageAmount => damage;
        public GameObject Owner => gameObject;
        public abstract void Shoot();

        public void Reload()
        {
            // TODO Create a Coroutine to freeze script.
            BulletCount = magazineSize;
        }
    }
}