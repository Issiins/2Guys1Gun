using Mirror;
using Network;
using PlayerScripts.HUD;
using UnityEngine;

namespace Game
{
    public class VictoryScreenManager : NetworkBehaviour
    {
        public static VictoryScreenManager Instance;
        private void Awake() => Instance = this;
        [Server]
        public void ShowVictory() => RpcShowVictory();
        [ClientRpc]
        private void RpcShowVictory()
        {
            VictoryScreen.Instance?.Show();
            HUDManager.Instance.HideHUD();
            Time.timeScale = 0.00001f;
        }

        [ClientRpc]
        public void RpcHideVictory()
        {
            VictoryScreen.Instance?.Hide();
            HUDManager.Instance.HideHUD();
            Time.timeScale = 1f;
        }

        public void OnBackToLobbyClicked()=>CmdBackToLobby();
        
        [Command(requiresAuthority = false)]
        private void CmdBackToLobby() => RpcGoToLobby();
        [ClientRpc]
        private void RpcGoToLobby()
        {
            Time.timeScale = 1f;
            UIManager.ShowLoading("Back to lobby...");
            VictoryScreen.Instance?.Hide();
            FindFirstObjectByType<NetworkStartGame>()?.ReturnToLobby();
        }
    }
}