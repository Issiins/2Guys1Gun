using Mirror;
using Network;
using PlayerScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
    public class DeathScreenManager : NetworkBehaviour
    {
        [SyncVar(hook = nameof(OnVoteCountChanged))]
        private int _voteCount = 0;
        [SyncVar(hook = nameof(OnCountdownChanged))]
        private int _countdownValue = 3;
        private bool _hasVoted = false;
        private bool _countingDown = false;
        private float _countdownTimer = 0f;
        public static DeathScreenManager Instance;
        private void Awake()
        {
            Instance = this;
        }
        private void Update()
        {
            HandlePauseInput();
            HandleCountdown();
        }
        private void HandlePauseInput()
        {
            if (DeathScreen.Instance?.IsVisible == true) return; // don't allow pause on death screen
            if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;
            if (PauseScreen.Instance?.IsVisible == true)
                OnUnpauseClicked();
            else
                Pause();
        }
        private void HandleCountdown()
        {
            if (!isServer || !_countingDown) return;
            _countdownTimer -= Time.unscaledDeltaTime;
            if (_countdownTimer > 0f) return;
            _countdownValue--;
            _countdownTimer = 1f;
            if (_countdownValue > 0) return;
            _countingDown = false;
            RpcRestartGame();
        }
        private IVoteScreen GetActiveScreen()
        {
            if (DeathScreen.Instance?.IsVisible == true)
                return DeathScreen.Instance;
            return PauseScreen.Instance?.IsVisible == true ? PauseScreen.Instance : null;
        }
        [Server]
        public void OnPlayerDied()
        {
            _voteCount = 0;
            _countdownValue = 3;
            _countingDown = false;
            RpcShowDeathScreen();
        }
        public void Pause() => CmdPause();
        public void OnVoteRestartClicked()
        {
            if (_hasVoted) return;
            _hasVoted = true;
            CmdVoteRestart();
        }
        public void OnBackToLobbyClicked()=>CmdBackToLobby();
        public void OnUnpauseClicked()=>CmdUnpause();
        [Command(requiresAuthority = false)]
        private void CmdPause()=>RpcShowPauseScreen();
        [Command(requiresAuthority = false)]
        private void CmdVoteRestart()
        {
            _voteCount++;
            if (_voteCount >= 2)
                StartCountdown();
        }
        [Command(requiresAuthority = false)]
        private void CmdUnpause()=> RpcUnpause();
        [Command(requiresAuthority = false)]
        private void CmdBackToLobby()=>RpcGoToLobby();
        [Server]
        private void StartCountdown()
        {
            _countdownValue = 3;
            _countdownTimer = 1f;
            _countingDown = true;
            RpcShowCountdown();
        }
        [ClientRpc]
        private void RpcShowDeathScreen()
        {
            Time.timeScale = 0.00001f;
            DeathScreen.Instance?.Show();
        }
        [ClientRpc]
        private void RpcShowPauseScreen()
        {
            Time.timeScale = 0.00001f;
            PauseScreen.Instance?.Show();
        }
        [ClientRpc]
        private void RpcShowCountdown()=>GetActiveScreen()?.ShowCountdown(_countdownValue);
        [ClientRpc]
        public void RpcHideDeathScreen()=>ResetValues();
        [ClientRpc]
        private void RpcGoToLobby()
        {
            ResetValues();
            FindFirstObjectByType<NetworkStartGame>()?.ReturnToLobby();
        }
        [ClientRpc]
        private void RpcUnpause()
        {
            Time.timeScale = 1f;
            PauseScreen.Instance?.Hide();
        }

        [ClientRpc]
        private void RpcRestartGame()
        {
            FindFirstObjectByType<NetworkStartGame>()?.RestartGame();
        }
        private void ResetValues()
        {
            Time.timeScale = 1f;
            _hasVoted = false;
            _voteCount = 0;
            _countdownValue = 3;
            _countingDown = false;
            GetActiveScreen()?.Hide();
        }
        private void OnVoteCountChanged(int oldVal, int newVal) => GetActiveScreen()?.UpdateVoteCount(newVal);
        private void OnCountdownChanged(int oldVal, int newVal) => GetActiveScreen()?.UpdateCountdown(newVal);
    }
}