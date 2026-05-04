using System.Collections;
using System.Collections.Generic;
using BaseScripts;
using Edgegap;
using Game;
using LevelEditor.GameLoading;
using Mirror;
using PlayerScripts;
using TMPro;
using UnityEngine;
namespace Network
{
    
    public class NetworkManagerGame : NetworkRoomManager
    {
        private struct ShowLoadingMessage : NetworkMessage { }
        [SerializeField] private BaseWeapon gunPrefab;
        [SerializeField] private float gameStartDelay = 1.0f;
        [SerializeField] private List<string> campaignLevelOrder = new();
        [SerializeField] private string _relayProfileToken = "d58d8df2-a8a4-4c86-a500-276c495459fb";
        private string _sessionId;
        private List<WeaponTransfer> _playersWeaponTransfer = new();
        private List<GameObject> _players = new();
        private string _pendingLevelName;
        private int _currentCampaignIndex = 0;
        public BaseWeapon GunPrefab => gunPrefab;
        public string CurrentLevelName { get; private set; } = "Level1";
        public async void StartEdgegapHost()
        {
            EdgegapRelayService.Initialize(_relayProfileToken);
            ApiResponse data = await EdgegapRelayService.CreateSessionAsync(2);
            if (data == null || !data.ready) return;
            if (transport is not EdgegapKcpTransport edgegapTransport) return;
            edgegapTransport.relayAddress = data.relay.ip;
            edgegapTransport.relayGameServerPort = data.relay.ports.server.port;
            edgegapTransport.relayGameClientPort = data.relay.ports.client.port;
            edgegapTransport.sessionId = data.authorization_token ?? 0;
            edgegapTransport.userId = data.session_users?[0].authorization_token ?? 0;
            _sessionId = data.session_id;
            StartHost();
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            NetworkClient.RegisterHandler<ShowLoadingMessage>(msg => 
                UIManager.ShowLoading("Loading level..."));
        }
        public async void StartEdgegapClient(string roomCode)
        {
            var messagePopup = FindFirstObjectByType<Message>(FindObjectsInactive.Include);
            try 
            {
                EdgegapRelayService.Initialize(_relayProfileToken);
                ApiResponse data = await EdgegapRelayService.JoinSessionAsync(roomCode);
                if (data == null || data.relay == null)
                {
                    UIManager.HideLoading();
                    messagePopup?.Show("Session ID doesn't exist");
                    return;
                }
                if (transport is not EdgegapKcpTransport edgegapTransport)
                {
                    UIManager.HideLoading();
                    return;
                }
                if (data.session_users == null || data.session_users.Count < 2)
                {
                    UIManager.HideLoading();
                    messagePopup?.Show("Session ID doesn't exist");
                    return;
                }
                edgegapTransport.relayAddress = data.relay.ip;
                edgegapTransport.relayGameServerPort = data.relay.ports.server.port;
                edgegapTransport.relayGameClientPort = data.relay.ports.client.port;
                edgegapTransport.sessionId = data.authorization_token ?? 0;
                edgegapTransport.userId = data.session_users[1].authorization_token ?? 0;
                if (edgegapTransport.sessionId == 0)
                {
                    UIManager.HideLoading();
                    return;
                }
                StartClient();
            }
            catch (System.Exception e)
            {
                UIManager.HideLoading();
                messagePopup?.Show("Not Found");
            }
        }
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
        public string GetSessionID() => _sessionId;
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
            if (numPlayers >= maxConnections)
            {
                conn.Disconnect();
                return;
            }
            base.OnServerConnect(conn);
        }
        public override void OnStopHost()
        {
            base.OnStopHost();
            _players.Clear();
            _playersWeaponTransfer.Clear();
            if (!string.IsNullOrEmpty(_sessionId))
            {
                _ = EdgegapRelayService.DeleteSessionAsync(_sessionId);
            }
        }
        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            _players.Clear();
            _playersWeaponTransfer.Clear();
            UIManager.HideLoading();
        }
        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            if (conn.identity is not null)
                _players.Remove(conn.identity.gameObject);
            base.OnServerDisconnect(conn);
            
            if (numPlayers < 2 && networkSceneName == GameplayScene)
            {
                UIManager.ShowLoading("Player disconnected. Returning to lobby...");
                ServerChangeScene(RoomScene);
            }
        }
        private void StartGame()
        {
            Invoke(nameof(LoadSceneOnServer), gameStartDelay);
        }
        public void NotifyClientsLoading()
        {
            NetworkServer.SendToAll(new ShowLoadingMessage());
        }
        private void LoadSceneOnServer()
        {
            NetworkServer.SendToAll(new ShowLoadingMessage());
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