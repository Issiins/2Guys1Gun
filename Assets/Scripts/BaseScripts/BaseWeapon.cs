using System;
using Entity;
using JetBrains.Annotations;
using PlayerScripts;
using UnityEngine;
using UnityEngine.InputSystem;
using Weapons;

namespace BaseScripts
{
    public abstract class BaseWeapon : MonoBehaviour, IDamageSource
    {
        [SerializeField, CanBeNull] protected GameObject _render;
        protected BaseEntity _shotObject;
        [SerializeField] private InputHandler _input;
        [Header("Weapon stats")]
        [SerializeField] protected WeaponStats stats;
        public abstract WeaponType Type { get; }
        protected int BulletCount;
        [SerializeField] protected int magazineSize;
        [SerializeField] protected float damage = 10f;
        [SerializeField] protected float weight;
        [SerializeField] protected float bulletRange;
        [SerializeField] protected float damageReductionDistance;
        public float DamageAmount => damage;
        public GameObject Owner => gameObject;

        private void Update()
        {
            if (_input.AttackPressed)
            {
                Shoot();
            }
        }
        protected abstract void Shoot();
        public void Reload()
        {
            // TODO Create a Coroutine to freeze script.
            BulletCount = magazineSize;
        }
    }
}