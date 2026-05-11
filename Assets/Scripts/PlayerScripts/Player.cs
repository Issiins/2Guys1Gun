using BaseScripts;
using Entity;
using Game;
using UnityEngine;
using Mirror;
using PlayerScripts.HUD;

namespace PlayerScripts
{
    public class Player : BaseEntity
    {
        [Header("Player stats")] [SyncVar(hook = nameof(OnScaleChanged))]
        private Vector3 _networkScale;
        [SyncVar(hook = nameof(OnSideChanged))]
        private int _playerSide = -1;
        [SerializeField] private PlayerConstants constants;
        [SerializeField] private Grounded groundCheck;
        [SerializeField] private RuntimeAnimatorController leftAnimator;
        [SerializeField] private RuntimeAnimatorController rightAnimator;
        [Header("Interaction Settings")]
        [SerializeField] private float interactRadius = 1.5f;
        [SerializeField] private LayerMask interactionLayer;
        private Animator _animator;
        public PlayerHUD assignedHUD;
        public RuntimeStats CurrentStats => currentStats;
        public MaxStats MaxStats => maxStats;
        public PlayerConstants Constants => constants;
        public Grounded GroundCheck => groundCheck;
        private InputHandler _inputHandler;
        protected override void Awake()
        {
            base.Awake();
            InitStats();
            _inputHandler = GetComponentInChildren<InputHandler>();
            _networkScale = transform.localScale;
        }
        private void Update()
        {
            if (transform.localScale != _networkScale)
            {
                CmdSyncScale(transform.localScale);
            }
            if (isLocalPlayer && _inputHandler.Interact)
            {
                CmdInteract();
            }
        }
        [Command]
        private void CmdSyncScale(Vector3 newScale)
        {
            _networkScale = newScale;
        }
        private void OnSideChanged(int oldSide, int newSide)
        {
            ApplyAnimator(newSide);
        }
        private void ApplyAnimator(int side)
        {
            if (_animator == null) _animator = GetComponent<Animator>();
            _animator.runtimeAnimatorController = (side == 0) ? leftAnimator : rightAnimator;
        }
        [Server]
        public void SetPlayerSide(int side)
        {
            _playerSide = side;
        }
        [Command]
        private void CmdInteract()
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, interactRadius, interactionLayer);
            var waepon = GetComponentInChildren<BaseWeapon>();
            if (hit != null && hit.TryGetComponent(out Chest chest) && waepon != null)
            {
                chest.Open(netIdentity);
            }
        }
        private void OnScaleChanged(Vector3 oldScale, Vector3 newScale)
        {
            if (isLocalPlayer) return;
            transform.localScale = newScale;
        }
        void InitStats()
        {
            currentStats.jumpPower = maxStats.jumpPower;
            currentStats.acceleration = maxStats.acceleration;
            currentStats.deceleration = maxStats.deceleration; 
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            _healthManager.OnDeath -= OnDeath;
            _healthManager.OnDeath += OnDeath;
        }
        [Server]
        protected override void OnDeath()
        {
            DeathScreenManager.Instance?.OnPlayerDied();
            RpcDisablePlayer();
        }
        [ClientRpc]
        private void RpcDisablePlayer()
        {
            SpriteRenderer.enabled = false;
            GetComponent<Collider2D>().enabled = false;
            DisableInputs();
            GetComponentInChildren<BaseWeapon>()?.gameObject.SetActive(false);
            
        }
        public void DisableInputs() => _inputHandler.DisableInput();

        public void EnableInputs() => _inputHandler.EnableInput();

        [ClientRpc]
        public void RpcRevive()
        {
            SpriteRenderer.enabled = true;
            Rigidbody.linearVelocity = Vector2.zero;
            GetComponent<Collider2D>().enabled = true;
            GetComponentInChildren<BaseWeapon>(true)?.gameObject.SetActive(true);
            EnableInputs();
        }
        public override void OnStartClient()
        {
            base.OnStartClient();
            if(HUDManager.Instance is null) return;
            if (_playerSide != -1) ApplyAnimator(_playerSide);
            assignedHUD = HUDManager.Instance.GetHUDByPosition(transform.position.x);
            RefreshHUDLinks();
        }
        public void RefreshHUDLinks()
        {
            if (assignedHUD == null) return;
            assignedHUD.SetAmmoVisible(false);
            foreach (var hudElement in GetComponentsInChildren<IHUD>(true))
            {
                hudElement.SetHUD(assignedHUD);
            }
        }
    }
}