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
        [Header("Player stats")]
        [SerializeField] private PlayerConstants constants;
        [SerializeField] private Grounded groundCheck;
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
        }

        public void DisableInputs() => _inputHandler.DisableInput();

        public void EnableInputs() => _inputHandler.EnableInput();

        [ClientRpc]
        public void RpcRevive()
        {
            SpriteRenderer.enabled = true;
            GetComponent<Collider2D>().enabled = true;
            EnableInputs();
            GetHealthManager().Heal(_healthManager.GetMaxHealth());
        }
        public override void OnStartClient()
        {
            base.OnStartClient();
            if(HUDManager.Instance is null) return;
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