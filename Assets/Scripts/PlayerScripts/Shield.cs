using System.Collections;
using Entity;
using Mirror;
using UnityEngine;
namespace PlayerScripts
{
    public class Shield : NetworkBehaviour
    {
        private static readonly int Break = Animator.StringToHash("Break");
        private static readonly int Activate = Animator.StringToHash("Active");
        [SerializeField] private float shieldHealth = 50f;
        [SerializeField] private float shieldDuration = 5f;
        [SerializeField] private float shieldCooldown = 3f;
        [SerializeField] private GameObject shieldObject;
        private SpriteRenderer _spriteRenderer;
        private HealthManager _healthManager;
        private WeaponTransfer _weaponTransfer;
        private InputHandler _input;
        private Animator _animator;
        private float _cooldownTimer;
        [SyncVar(hook = nameof(OnShieldActiveChanged))] private bool _shieldActive;
        private void Awake()
        {
            _healthManager = GetComponent<HealthManager>();
            _weaponTransfer = GetComponentInChildren<WeaponTransfer>();
            _input = GetComponentInChildren<InputHandler>();
            _animator = shieldObject.GetComponent<Animator>();
            _spriteRenderer = shieldObject.GetComponent<SpriteRenderer>();
            _spriteRenderer.enabled = false; // For safaty if object is active in the scene 
        }
        private void Update()
        {
            if (_cooldownTimer > 0)
                _cooldownTimer -= Time.deltaTime;
            if (!isLocalPlayer) return;
            if (_input == null) return;
            bool canShield = !_weaponTransfer.Handling && _cooldownTimer <= 0 && !_shieldActive;
            if (_input.AttackPressed && canShield)
                CmdActivateShield();
        }
        [Command]
        private void CmdActivateShield()
        {
            if (_shieldActive || _cooldownTimer > 0) return;
            _shieldActive = true;
            _healthManager.SetShield(shieldHealth);
            Invoke(nameof(DeactivateShield), shieldDuration);
        }
        [Server]
        private void DeactivateShield()
        {
            _healthManager.SetShield(0);
            _shieldActive = false;
            _cooldownTimer = shieldCooldown;
            RpcStartCooldown();
        }
        [ClientRpc]
        private void RpcStartCooldown()
        {
            _cooldownTimer = shieldCooldown;
        }
        [Server]
        public void OnShieldBroken()
        {
            CancelInvoke(nameof(DeactivateShield));
            _healthManager.SetShield(0);
            _shieldActive = false;
            RpcStartCooldown();
        }
        private void OnShieldActiveChanged(bool oldValue, bool newValue)
        {
            if (newValue)
            {
                _animator.ResetTrigger(Break);
                _spriteRenderer.enabled = true;
                _animator.SetTrigger(Activate);
            }
            else
            {
                _animator.ResetTrigger(Activate);
                _animator.SetTrigger(Break);
                StartCoroutine(DisableAfterAnimation());
            }
        }
        private IEnumerator DisableAfterAnimation()
        {
            yield return null;
            yield return null;
            float length = _animator.GetCurrentAnimatorStateInfo(0).length;
            yield return new WaitForSeconds(length);
            _spriteRenderer.enabled = false;
        }
        public bool IsShieldActive => _shieldActive;
    }
}