using UnityEngine;
using Mirror;
namespace Network
{
    public class NetworkCamera : MonoBehaviour
    {
        private NetworkScene _sceneHandler;

        private void Awake()
        {
            _sceneHandler = GetComponent<NetworkScene>();
        }
        public void AssignCamerasToPlayers()
        {
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            if (players.Length < 2)
            {
                Invoke(nameof(AssignCamerasToPlayers), 0.5f);
                return;
            }
            players = TrySwap(players);
            _sceneHandler.LeftCamera?.SetTarget(players[0].transform);
            _sceneHandler.RightCamera?.SetTarget(players[1].transform);
        }
        private static GameObject[] TrySwap(GameObject[] players)
        {
            if (players[0].transform.position.x > players[1].transform.position.x)
                (players[0], players[1]) = (players[1], players[0]);
            return players;
        }
    }
}