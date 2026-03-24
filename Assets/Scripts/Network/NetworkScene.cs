using UnityEngine;
using Mirror;
namespace Network
{
    public class NetworkScene : MonoBehaviour
    {
        // Setters
        [SerializeField] private Transform leftSideStartPosition;
        [SerializeField] private Transform rightSideStartPosition;
        [SerializeField] private CamaraFollower leftCamaraFollower;
        [SerializeField] private CamaraFollower rightCamaraFollower;
        // Getters
        public Transform LeftSpawn => leftSideStartPosition;
        public Transform RightSpawn => rightSideStartPosition;
        public CamaraFollower LeftCamera => leftCamaraFollower;
        public CamaraFollower RightCamera => rightCamaraFollower;
        
        public void OnSceneChanged()
        {
            leftSideStartPosition = GameObject.Find("LeftStartPosition").transform;
            rightSideStartPosition = GameObject.Find("RightStartPosition").transform;
            leftCamaraFollower = GameObject.Find("LeftCamera").GetComponent<CamaraFollower>();
            rightCamaraFollower = GameObject.Find("RightCamera").GetComponent<CamaraFollower>();
        }
    }
}