using System.Collections.Generic;
using UnityEngine;
using Mirror;
namespace Network
{
    public class NetworkCamera : MonoBehaviour
    {
        private NetworkScene _sceneHandler;
        public bool TryAssignCamerasToPlayers()
        {
            _sceneHandler = GetComponent<NetworkScene>();
            var players = GameObject.FindGameObjectsWithTag("Player");
            if(players.Length < 2) return false;
            players = TrySwap(players);
            _sceneHandler.LeftCamera?.SetTarget(players[0].transform);
            _sceneHandler.RightCamera?.SetTarget(players[1].transform);
            return true;
        }
        private static GameObject[] TrySwap(GameObject[] players)
        {
            if (players[0].transform.position.x > players[1].transform.position.x)
                (players[0], players[1]) = (players[1], players[0]);
            return players;
        }
    }
}