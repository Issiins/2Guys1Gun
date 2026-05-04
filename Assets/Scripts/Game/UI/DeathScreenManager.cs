using Mirror;
using Network;
using PlayerScripts;
using UnityEngine;
using UnityEngine.UI;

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
        if (!isServer || !_countingDown) return;
        _countdownTimer -= Time.unscaledDeltaTime;
        if (_countdownTimer > 0f) return;
        _countdownValue--;
        _countdownTimer = 1f;
        if (_countdownValue > 0) return;
        _countingDown = false;
        RpcRestartGame();
    }
    [Server]
    public void OnPlayerDied()
    {
        _voteCount = 0;
        _countdownValue = 3;
        _countingDown = false;
        RpcShowDeathScreen();
    }
    public void OnVoteRestartClicked()
    {
        if (_hasVoted) return;
        _hasVoted = true;
        CmdVoteRestart();
    }
    public void OnBackToLobbyClicked()
    {
        CmdBackToLobby();
    }
    [Command(requiresAuthority = false)]
    private void CmdVoteRestart()
    {
        _voteCount++;
        if (_voteCount >= 2)
            StartCountdown();
    }
    [Server]
    private void StartCountdown()
    {
        _countdownValue = 3;
        _countdownTimer = 1f;
        _countingDown = true;
        RpcShowCountdown();
    }
    [Command(requiresAuthority = false)]
    private void CmdBackToLobby()
    {
        RpcGoToLobby();
    }
    [ClientRpc]
    private void RpcShowDeathScreen()
    {
        Time.timeScale = 0.00001f;
        DeathScreen.Instance?.Show();
    }
    [ClientRpc]
    private void RpcShowCountdown()
    {
        DeathScreen.Instance?.ShowCountdown(_countdownValue);
    }
    [ClientRpc]
    public void RpcHideDeathScreen()
    {
       ResetValues();
    }

    [ClientRpc]
    private void RpcGoToLobby()
    {
        ResetValues();
        FindFirstObjectByType<NetworkStartGame>()?.ReturnToLobby();
    }

    private void ResetValues()
    {
        Time.timeScale = 1f;
        _hasVoted = false;
        _voteCount = 0;
        _countdownValue = 3;
        _countingDown = false;
        DeathScreen.Instance?.Hide();
    }
    [ClientRpc]
    private void RpcRestartGame()
    {
        FindFirstObjectByType<NetworkStartGame>()?.RestartGame();
    }

    private void OnVoteCountChanged(int oldVal, int newVal)
    {
        DeathScreen.Instance?.UpdateVoteCount(newVal);
    }

    private void OnCountdownChanged(int oldVal, int newVal)
    {
        DeathScreen.Instance?.UpdateCountdown(newVal);
    }
}
}
