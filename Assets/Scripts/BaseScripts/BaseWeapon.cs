using System;
using Entity;
using JetBrains.Annotations;
using PlayerScripts;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Weapons;

namespace BaseScripts
{
    public abstract class BaseWeapon : MonoBehaviour, IDamageSource
    {
        [SerializeField, CanBeNull] protected GameObject _render;
        protected BaseEntity _shotObject;
        [SerializeField] protected InputHandler input;
        [Header("Weapon stats")]
        [SerializeField] protected WeaponStats stats;
        public abstract WeaponType Type { get; }
        protected int BulletCount;
        [SerializeField] protected Transform shootingPosition;
        [SerializeField] protected int magazineSize;
        [SerializeField] protected float damage;
        [SerializeField] protected float weight;
        [SerializeField] protected float bulletRange;
        [SerializeField] protected float damageReductionDistance;
        private Transform _playerObjectTransform;
        protected Vector3 direction;
        public float DamageAmount => damage;
        public GameObject Owner => gameObject;

        private void Update()
        {
            if (input.AttackPressed)
            {
                Shoot();
            }
            UpdateDirection();
        }
        protected abstract void Shoot();
        protected void Reload()
        {
            BulletCount = magazineSize;
        }
        private void Start()
        {
            stats = new WeaponStats(Type);
            damage = stats.Damage;
            magazineSize = stats.MagazineSize;
            weight = stats.Weight;
            bulletRange = stats.BulletRange;
            damageReductionDistance = stats.DamageReductionDistance;
            BulletCount = magazineSize;
            _playerObjectTransform = transform.parent.parent;
        }
        void UpdateDirection()
        {
            direction = _playerObjectTransform.localScale;
        }
    }
}