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
            _leftSideStartPosition = GameObject.Find("LeftStartPosition").transform;
            _rightSideStartPosition = GameObject.Find("RightStartPosition").transform;
            _leftCamaraFollower = GameObject.Find("LeftCamera").GetComponent<CamaraFollower>();
            _rightCamaraFollower = GameObject.Find("RightCamera").GetComponent<CamaraFollower>();
        }
    }
}