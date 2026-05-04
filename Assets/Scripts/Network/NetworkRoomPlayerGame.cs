using Mirror;
using UnityEngine;

namespace Network
{
    public class NetworkRoomPlayerGame : NetworkRoomPlayer
    {
        public override void OnStartLocalPlayer()
        {
            Setup();
        }
        
        public override void OnClientEnterRoom()
        {
            base.OnClientEnterRoom();
            if (!isLocalPlayer) return;
            Setup();
        }
        
        private void Setup()
        {
            var ui = FindFirstObjectByType<UIController>();
            ui?.Setup(this);
        }
    }
}