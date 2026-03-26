using Mirror;

namespace Network
{
    public class NetworkRoomPlayerGame : NetworkRoomPlayer
    {
        public void SetReady()
        {
            CmdChangeReadyState(true);
        }

        public void SetNotReady()
        {
            CmdChangeReadyState(false);
        }
    }
}