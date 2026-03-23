using System;
using System.Collections;
using Entity;
using JetBrains.Annotations;
using Mirror;
using PlayerScripts;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Weapons;

namespace BaseScripts
{
    public abstract class BaseWeapon : NetworkBehaviour, IDamageSource
    {
        [SerializeField, CanBeNull] protected GameObject _render;
        protected BaseEntity _shotObject;
        protected InputHandler input;
        [Header("Weapon stats")]
        [SerializeField] protected WeaponStats stats;
        public abstract WeaponType Type { get; }
        [SyncVar]
        protected int BulletCount;
        [SerializeField] protected Transform shootingPosition;
        [SerializeField] protected int magazineSize;
        [SerializeField] protected float damage;
        [SerializeField] protected float weight;
        [SerializeField] protected float bulletRange;
        [SerializeField] protected float damageReductionDistance;
        [SerializeField] protected int fireRate;
        protected ShootingEffect BulletLineEffect;
        private float _nextFireTime;
        private Transform _playerObjectTransform;
        [SyncVar] protected Vector3 Direction;
        [SyncVar] private bool _isInTranfer;
        public float DamageAmount => damage;
        public GameObject Owner => gameObject;
        [SyncVar(hook = nameof(OnOwnerChanged))]
        private NetworkIdentity _ownerIdentity;
        
        private void Update()
        {
            if(!input) return;
            HandleShootingInput(input.AttackPressed, input.AttackHeld);
            UpdateDirection();
        }
        protected abstract void Shoot();
        private void Reload()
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
            fireRate = stats.FireRate;
            BulletCount = magazineSize;
            BulletLineEffect = GetComponent<ShootingEffect>();
        }
        private void UpdateDirection()
        {
            CmdUpdateDirection(_playerObjectTransform.localScale);
        }
        
        [Command]
        private void CmdUpdateDirection(Vector3 direction)
        {
            Direction = direction;
        }
        private bool IsAutomatic()
        {
            return fireRate > 0;
        }

        private void HandleShootingInput(bool inputPressed, bool inputHeld)
        {
            CmdHandleShootingInput(inputPressed, inputHeld);
        }
        [Command]
        private void CmdHandleShootingInput(bool inputPressed, bool inputHeld)
        {
            if (_isInTranfer || input is null)
            {
                return; 
            }
            if (!IsAutomatic() && inputPressed) 
            {
                Shoot();
            }
            else if (IsAutomatic() && inputHeld && Time.time >= _nextFireTime)
            {
                Shoot();
                _nextFireTime = Time.time + 1f / fireRate;
            }
        }
        protected bool TryReload()
        {
            if (BulletCount != 0) return false;
            CmdTryReload();
            return true;
        }
        [Command]
        private void CmdTryReload()
        {
            Reload();
        }
        public void ChangeTransferStatus(bool currentStatus, InputHandler inputHandler)
        {
            _isInTranfer = currentStatus;
            ChangeInputHandler(inputHandler);
        }

        public void ChangeInputHandler(InputHandler inputHandler)
        {
            input = inputHandler;
            _playerObjectTransform ??= inputHandler.transform.parent;
        }
        [Server]
        public void ServerSetOwner(NetworkIdentity playerIdentity, InputHandler inputHandler)
        {
            _ownerIdentity = playerIdentity;
            ChangeInputHandler(inputHandler);
        }
        private void OnOwnerChanged(NetworkIdentity oldOwner, NetworkIdentity newOwner)
        {
            WeaponTransfer slot = newOwner?.GetComponentInChildren<WeaponTransfer>();
            if (slot is null) return;
            transform.SetParent(slot.transform);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
    }
}