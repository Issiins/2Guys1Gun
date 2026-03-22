using System.Collections.Generic;
using BaseScripts;
using Entity.Enemy;
using Mirror;
using PlayerScripts;
using UnityEngine;

namespace Network
{
    public class NetworkManagerGame : NetworkManager
    {
        [SerializeField] private Transform leftSideStartPosition;
        [SerializeField] private Transform rightSideStartPosition;
        [SerializeField ]private CamaraFollower leftCamaraFollower;
        [SerializeField] private CamaraFollower rightCamaraFollower;
        [SerializeField] private BaseWeapon gunPrefab;
        [SerializeField] private BaseEnemy alien;
        private List<WeaponTransfer> _playersWeaponTransfer = new List<WeaponTransfer>();
        private List<GameObject> _players = new List<GameObject>();
        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            Transform transformStart;
            CamaraFollower cameraFollower;
            if (numPlayers == 0)
            {
                transformStart = leftSideStartPosition;
                cameraFollower = leftCamaraFollower;
            }
            else
            {
                transformStart = rightSideStartPosition;
                cameraFollower = rightCamaraFollower;
            }

            GameObject player = Instantiate(playerPrefab, transformStart.position, transformStart.rotation);
            _players.Add(player);
            cameraFollower.SetTarget(player.transform);
            
            NetworkServer.AddPlayerForConnection(conn, player);
            
            WeaponTransfer weaponTransfer = player.GetComponentInChildren<WeaponTransfer>();
            if (weaponTransfer is not null)
            {
                _playersWeaponTransfer.Add(weaponTransfer);
                if (_players.Count == 1)
                {
                    var hostInputHandler = player.GetComponentInChildren<InputHandler>();
                    SetGunToPlayer(weaponTransfer.transform, hostInputHandler, 0);
                }
                if (_players.Count == 2)
                {
                    SetWeaponTransfers();
                    BaseEnemy alienobj = Instantiate(alien, alien.transform.position, alien.transform.rotation);
                    NetworkServer.Spawn(alienobj.gameObject);
                }
            }
        }
        public override void OnStartClient()
        {
            base.OnStartClient();
            Invoke(nameof(AssignCamerasToPlayers), 0.5f);
        }
        private void AssignCamerasToPlayers()
        {
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            
            if (players.Length < 2) 
                Invoke(nameof(AssignCamerasToPlayers), 0.5f);
            else
            {
                players = TrySwap(players);
                leftCamaraFollower?.SetTarget(players[0].transform);
                rightCamaraFollower?.SetTarget(players[1].transform);
            }
        }
        private static GameObject[] TrySwap(GameObject[] players)
        {
            if (players[0].transform.position.x > players[1].transform.position.x)
            {
                (players[0], players[1]) = (players[1], players[0]);
            }
            return players;
        }

        private void SetGunToPlayer(Transform weaponSlot, InputHandler inputHandler, int playerIndex)
        {
            BaseWeapon gun = Instantiate(gunPrefab, weaponSlot.position, weaponSlot.rotation);
            NetworkServer.Spawn(gun.gameObject);
            NetworkIdentity playerIdentity = _players[playerIndex].GetComponent<NetworkIdentity>();
            gun.ServerSetOwner(playerIdentity, inputHandler);
        }

        private void SetWeaponTransfers()
        {
            if (_playersWeaponTransfer.Count != 2) return;
  
            WeaponTransfer player1 = _playersWeaponTransfer[0];
            WeaponTransfer player2 = _playersWeaponTransfer[1];
            player1.SetWeaponSlot(player2);
            player2.SetWeaponSlot(player1);
        }
        
    }
}