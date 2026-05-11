using System;
using System.Collections;
using Entity;
using JetBrains.Annotations;
using Mirror;
using PlayerScripts;
using PlayerScripts.HUD;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Weapons;

namespace BaseScripts
{
    public abstract class BaseWeapon : NetworkBehaviour, IDamageSource, IHUD
    {
        protected BaseEntity ShotObject;
        private InputHandler _input;
        [Header("Weapon stats")]
        [SerializeField] protected WeaponStats stats;
        public abstract WeaponType Type { get; }
        [SyncVar(hook = nameof(OnBulletCountChanged))]
        protected int BulletCount;
        [SerializeField] protected Transform shootingPosition;
        [SerializeField] protected int magazineSize;
        [SerializeField] protected float damage;
        [SerializeField] protected float weight;
        [SerializeField] protected float bulletRange;
        [SerializeField] protected float damageReductionDistance;
        [SerializeField] protected int fireRate;
        [SerializeField] protected GameObject bulletEffectPrefab;
        [SerializeField] private AudioClip reloadSound;
        [SerializeField] private AudioClip shootingSound;
        private AudioSource _audioSource;
        protected PlayerHUD _playerHUD;
        private float _nextFireTime;
        private Transform _playerObjectTransform;
        [SyncVar] protected Vector3 Direction = Vector3.right;
        [SyncVar] private bool _isInTranfer;
        [SyncVar] private bool _isReloading;
        public float DamageAmount => damage;
        public GameObject Owner => gameObject;
        [SyncVar(hook = nameof(OnOwnerChanged))]
        private NetworkIdentity _ownerIdentity;
        
        private void Update()
        { 
            if (!_input || !_input.isLocalPlayer || _isInTranfer) return;
            HandleShootingInput(_input.AttackPressed, _input.AttackHeld);
        }
        protected abstract void Shoot();
        protected abstract void LinePrediction(Vector3[] start, Vector3[] end);
        private IEnumerator Reload()
        {
            _isReloading = true;
            RpcPlayReloadSound();
            yield return new WaitForSeconds(2.0f); 
            BulletCount = magazineSize;
            _isReloading = false;
        }
        public override void OnStartClient()
        {
            base.OnStartClient();
            PlayerHUD targetHUD = HUDManager.Instance.GetHUDByPosition(transform.position.x);
            SetHUD(targetHUD);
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
            _audioSource = GetComponent<AudioSource>();
        }
        private void OnEnable()
        {
            if (HUDManager.Instance == null) return;
            PlayerHUD targetHUD = HUDManager.Instance.GetHUDByPosition(transform.position.x);
            SetHUD(targetHUD);
        }
        private void OnDisable()
        {
            if(_playerHUD is null) return;
            _playerHUD.SetAmmoVisible(false);
            _playerHUD = null;
        }
        private void OnDestroy() => _playerHUD?.SetAmmoVisible(false);
        private bool IsAutomatic()
        {
            return fireRate > 0;
        }
        private void HandleShootingInput(bool inputPressed, bool inputHeld)
        {
            if (inputPressed || inputHeld) // safety so command would not be sent every frame 
            {
                CmdHandleShootingInput(inputPressed, inputHeld);
            } 
        }
        [Command]
        private void CmdHandleShootingInput(bool inputPressed, bool inputHeld)
        {
            if (_isReloading) return;
            bool canFire = IsAutomatic() ? inputHeld : inputPressed;
            if (!canFire || Time.time < _nextFireTime) return;
            var scaleX = transform.parent.parent.localScale.x;
            Direction = new Vector3(scaleX, 0f, 0f);
            Shoot();
            RpcPlayShootingSound();
            if (IsAutomatic())
                _nextFireTime = Time.time + 1f / fireRate;
        }
        [ClientRpc]
        private void RpcPlayShootingSound() => _audioSource.PlayOneShot(shootingSound, 0.6f);
        [ClientRpc]
        private void RpcPlayReloadSound() => _audioSource.PlayOneShot(reloadSound, 0.5f);
        protected bool TryReload()
        {
            if (BulletCount != 0) return false;
            StartCoroutine(Reload());
            return true;
        }
        public void FlipWeapon()
        {
            var receiverTransform = transform.parent.parent;
            float receiverSignX = Mathf.Sign(receiverTransform.localScale.x);
            float weaponWorldSignX = Mathf.Sign(transform.lossyScale.x);
            if (receiverSignX == weaponWorldSignX) return;
            Flip();
        }
        private void Flip()
        {
            var scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
        public void ChangeTransferStatus(bool currentStatus, InputHandler inputHandler)
        {
            _isInTranfer = currentStatus;
            ChangeInputHandler(inputHandler);
        }
        public void ChangeInputHandler(InputHandler inputHandler)
        {
            SetInput(inputHandler);
        }
        [ClientRpc]
        private void RpcSetInput(InputHandler inputHandler)
        {
            if (!isOwned) return;
            SetInput(inputHandler);
        }
        private void SetInput(InputHandler inputHandler){
            _input = inputHandler;
            _playerObjectTransform = inputHandler.transform.parent;
        }
        [Server]
        public void ServerSetOwner(NetworkIdentity playerIdentity, InputHandler inputHandler)
        {
            _ownerIdentity = playerIdentity;
            NetworkIdentity weaponIdentity = GetComponent<NetworkIdentity>();
            if (weaponIdentity.connectionToClient != playerIdentity.connectionToClient)
            {
                weaponIdentity.RemoveClientAuthority();
                if (playerIdentity.connectionToClient != null)
                    weaponIdentity.AssignClientAuthority(playerIdentity.connectionToClient);
            }
            RpcSetInput(inputHandler);
            WeaponTransfer slot = playerIdentity.GetComponentInChildren<WeaponTransfer>();
            if (slot is not null)
                slot.SetTarget(GetComponent<NetworkIdentity>());
        }
        private void OnOwnerChanged(NetworkIdentity oldOwner, NetworkIdentity newOwner)
        {
            WeaponTransfer slot = newOwner?.GetComponentInChildren<WeaponTransfer>();
            if (slot is null) return;
            transform.SetParent(slot.transform);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            FlipWeapon();
        }
        [ClientRpc]
        protected void RpcShowBulletEffect(Vector3[] start, Vector3[] end)
        {
            LinePrediction(start, end);
        }
        protected void PlayBulletEffect(Vector3 start, Vector3 end)
        {
            GameObject effectGo = Instantiate(bulletEffectPrefab);
            ShootingEffect effect = effectGo.GetComponent<ShootingEffect>();
            effect.Shoot(start, end);
        }

        private void OnBulletCountChanged(int oldVal, int newVal)
        {
            if(_playerHUD is null) return;
            RefreshAmmoUI(newVal);
        }
        [Server]
        public void ResetAmmo() => BulletCount = magazineSize;
        public void RefreshAmmoUI(int currentAmmo) => _playerHUD?.UpdateAmmo(currentAmmo, magazineSize);
        public void SetHUD(PlayerHUD hud)
        { 
            _playerHUD?.SetAmmoVisible(false);
            _playerHUD = hud;
            _playerHUD.SetAmmoVisible(true);
            RefreshAmmoUI(BulletCount);
        }
    }
}