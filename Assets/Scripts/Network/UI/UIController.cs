using Mirror;
using Network;
using UnityEngine;

public class UIController : NetworkBehaviour
{
    private NetworkManagerGame _networkManagerGame;
    private bool _readyStatus;
    private NetworkRoomPlayerGame _roomPlayer;
    [SerializeField] private GameObject hostUI;      // host panel (has start button)
    [SerializeField] private GameObject clientUI;    // client panel (waiting text)
    [SerializeField] private GameObject readyButton;
    [SerializeField] private GameObject waitingText;

    private void Start()
    {
        _networkManagerGame = FindFirstObjectByType<NetworkManagerGame>();
        hostUI.SetActive(isServer);
        clientUI.SetActive(!isServer);
    }
    
    public void OnReadyClicked()
    {
        _readyStatus = !_readyStatus;
        Debug.Log($"is player null: {_roomPlayer is null}");
        Debug.Log($"Ready status changed to: {_readyStatus}");
        _roomPlayer?.CmdChangeReadyState(_readyStatus);
        readyButton.SetActive(!_readyStatus);
        waitingText.SetActive(_readyStatus);
    }
    public void Setup(NetworkRoomPlayerGame roomPlayer)
    {
        _roomPlayer = roomPlayer;
    }
}
