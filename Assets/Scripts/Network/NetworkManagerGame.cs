using System.Collections.Generic;
using BaseScripts;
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
        private List<WeaponTransfer> _playersWeaponTransfer = new List<WeaponTransfer>();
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
            WeaponTransfer weaponTransfer = player.GetComponentInChildren<WeaponTransfer>();
            if (weaponTransfer is not null)
            {
                _playersWeaponTransfer.Add(weaponTransfer);
                
                cameraFollower.SetTarget(player.transform);
                if (numPlayers == 0) 
                {
                    SetGunToPlayer(weaponTransfer.gameObject.transform); // Sets the gun for the host
                } 
                if (numPlayers == 1)
                {
                    SetWeaponTransfers();
                }
            }

            NetworkServer.AddPlayerForConnection(conn, player);
            
        }

        private void SetGunToPlayer(Transform weaponSlot) => weaponSlot.SetParent(gunPrefab.transform);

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