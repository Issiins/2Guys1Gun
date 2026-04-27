using System.Collections;
using System.Collections.Generic;
using BaseScripts;
using Game;
using LevelEditor.GameLoading;
using Mirror;
using PlayerScripts;
using UnityEngine;

namespace Network
{
    public class NetworkManagerGame : NetworkRoomManager
    {
        [SerializeField] private BaseWeapon gunPrefab;
        [SerializeField] private float gameStartDelay = 1.0f;
        [SerializeField] private List<string> campaignLevelOrder = new();

        private List<WeaponTransfer> _playersWeaponTransfer = new();
        private List<GameObject> _players = new();
        private string _pendingLevelName;
        private int _currentCampaignIndex = 0;
        public BaseWeapon GunPrefab => gunPrefab;
        public string CurrentLevelName { get; private set; } = "Level1";
        public override bool OnRoomServerSceneLoadedForPlayer(NetworkConnectionToClient conn, GameObject roomPlayer, GameObject gamePlayer)
        {
            GetComponent<NetworkStartGame>().HandlePlayerSpawn(conn, gamePlayer, _players, _playersWeaponTransfer);
            return true;
        }
        private void OnEnable()
        {
            GameplayLevelLoader.OnLoaderReady += HandleLoaderReady;
        }
        private void OnDisable()
        {
            GameplayLevelLoader.OnLoaderReady -= HandleLoaderReady;
        }
        private void HandleLoaderReady(GameplayLevelLoader loader)
        {
            if (!string.IsNullOrEmpty(_pendingLevelName))
                loader.LoadLevel(CurrentLevelName);
        }
        public override void OnServerSceneChanged(string sceneName)
        {
            base.OnServerSceneChanged(sceneName);
            if (sceneName == RoomScene)
                UIManager.HideLoading();
            if (sceneName != GameplayScene || string.IsNullOrEmpty(CurrentLevelName)) return;
            var loader = FindFirstObjectByType<GameplayLevelLoader>();
            if (loader == null) return;
            loader.LoadLevel(CurrentLevelName);
        }
        public override void OnClientChangeScene(string newSceneName, SceneOperation sceneOperation, bool customHandling)
        {
            base.OnClientChangeScene(newSceneName, sceneOperation, customHandling);
            if (newSceneName == GameplayScene)
                UIManager.ShowLoading("Loading level...");
        }
        public override void OnClientSceneChanged()
        {
            base.OnClientSceneChanged();
            if (networkSceneName == RoomScene)
                UIManager.HideLoading();
        }
        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            base.OnServerConnect(conn);
            if (numPlayers >= maxConnections)
                conn.Disconnect();
        }
        public override void OnStopHost()
        {
            base.OnStopHost();
            _players.Clear();
            _playersWeaponTransfer.Clear();
        }
        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            _players.Clear();
            _playersWeaponTransfer.Clear();
        }
        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            if (conn.identity is not null)
                _players.Remove(conn.identity.gameObject);
            base.OnServerDisconnect(conn);
        }
        private void StartGame()
        {
            Invoke(nameof(LoadSceneOnServer), gameStartDelay);
        }
        private void LoadSceneOnServer()
        {
            ServerChangeScene(GameplayScene);
        }
        private void StartCampaign()
        {
            if (!NetworkServer.active) return;
            _currentCampaignIndex = 0;
            CurrentLevelName = campaignLevelOrder[0];
            StartGame();
        }
        public void GoToNextLevel()
        {
            if (!NetworkServer.active) return;
            _currentCampaignIndex++;

            if (_currentCampaignIndex >= campaignLevelOrder.Count)
            {
                ServerChangeScene(RoomScene);
                return;
            }

            string nextLevel = campaignLevelOrder[_currentCampaignIndex];
            CurrentLevelName = nextLevel;
            UIManager.ShowLoading("Loading next level...");
            FindFirstObjectByType<GameplayLevelLoader>()?.LoadLevel(nextLevel);
        }
        public void SetPendingLevel(string levelName)
        {
            CurrentLevelName = levelName;
        }
        public void TryStartGame(bool isCampaign, string levelName = null)
        {
            StartCoroutine(WaitForReadyThenStart(isCampaign, levelName));
        }

        private IEnumerator WaitForReadyThenStart(bool isCampaign, string levelName)
        {
            float timeout = 3f;
            float elapsed = 0f;
            while (!allPlayersReady && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            if (!allPlayersReady) yield break;

            if (isCampaign)
                StartCampaign();
            else
            {
                SetPendingLevel(levelName);
                StartGame();
            }
        }

        public override void OnRoomServerPlayersReady() { } // prevent Mirror from auto-starting when all players ready
    }
}