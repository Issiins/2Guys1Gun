using UnityEngine;
using Mirror;
namespace Network
{
    public class NetworkScene : MonoBehaviour
    {
        // Setters
        private Transform _leftSideStartPosition;
        private Transform _rightSideStartPosition;
        private CamaraFollower _leftCamaraFollower;
        private CamaraFollower _rightCamaraFollower;
        // Getters
        public Transform LeftSpawn => _leftSideStartPosition;
        public Transform RightSpawn => _rightSideStartPosition;
        public CamaraFollower LeftCamera => _leftCamaraFollower;
        public CamaraFollower RightCamera => _rightCamaraFollower;
        
        public void OnSceneChanged()
        {
            var spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
            System.Array.Sort(spawnPoints, (a, b) => 
                a.transform.position.x.CompareTo(b.transform.position.x));
            _leftSideStartPosition  = spawnPoints[0].transform;
            _rightSideStartPosition = spawnPoints[1].transform;
            HideSpawnPointsSprites();
            var leftCamObj  = GameObject.Find("LeftCamera");
            var rightCamObj = GameObject.Find("RightCamera");
            _leftCamaraFollower  = leftCamObj.GetComponent<CamaraFollower>();
            _rightCamaraFollower = rightCamObj.GetComponent<CamaraFollower>();
            Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
            GetComponent<NetworkStartGame>()?.OnGameplaySceneLoaded();
        }
        private void HideSpawnPointsSprites()
        {
            _leftSideStartPosition.GetComponent<SpriteRenderer>().enabled = false;
            _rightSideStartPosition.GetComponent<SpriteRenderer>().enabled = false;
        }
    }
}