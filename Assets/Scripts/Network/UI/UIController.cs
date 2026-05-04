using Game;
using Mirror;
using Network;
using TMPro;
using UnityEngine;

public class UIController : NetworkBehaviour
{
    private NetworkManagerGame _networkManagerGame;
    private bool _readyStatus;
    private NetworkRoomPlayerGame _roomPlayer;
    [SerializeField] private GameObject hostUI;      // host panel (has start button)
    [SerializeField] private GameObject clientUI;    // client panel (waiting text)
    [SerializeField] private TMP_Text sessionIDText;
    private GameObject _readyButtonObj;
    private GameObject _waitingTextObj;
    private TMP_Text _readyText;
    private TMP_Text _waitingText;
    private GameObject _currentLoadedUI;
    private void Start()
    {
        _networkManagerGame = FindFirstObjectByType<NetworkManagerGame>();
        _currentLoadedUI = isServer ? hostUI : clientUI;
        _currentLoadedUI.SetActive(true);
        _readyButtonObj = _currentLoadedUI.transform.Find("Ready").gameObject;
        _waitingTextObj = _currentLoadedUI.transform.Find("Status text").gameObject;
        _readyText = _readyButtonObj.GetComponentInChildren<TMP_Text>();
        _waitingText = _waitingTextObj.GetComponent<TMP_Text>();
        sessionIDText.text = _networkManagerGame.GetSessionID();
        if (!NetworkClient.active) return;
        ResetPlayerStatus();
    }
    private void ResetPlayerStatus()
    {
        foreach (var roomPlayer in FindObjectsByType<NetworkRoomPlayerGame>(FindObjectsSortMode.None))
        {
            if (!roomPlayer.isLocalPlayer) continue;
            Setup(roomPlayer);
            break;
        }
    }
    public void OnReadyClicked()
    {
        _readyStatus = !_readyStatus;
        _roomPlayer?.CmdChangeReadyState(_readyStatus);
        _readyText.text = !_readyStatus ? "Ready" : "Unready";
    }
    public void OnClickCopySessionID() => GUIUtility.systemCopyBuffer = sessionIDText.text;
    public void Setup(NetworkRoomPlayerGame roomPlayer) => _roomPlayer = roomPlayer;
}
