using Mirror;

namespace Network
{
    public class NetworkRoomPlayerGame : NetworkRoomPlayer
    {
        public override void OnStartLocalPlayer()
        {
            var ui = FindFirstObjectByType<UIController>();
            ui?.Setup(this);
        }
    }
}