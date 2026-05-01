using System;
using System.Collections;
using BaseScripts;
using Mirror;
using PlayerScripts.HUD;
using UnityEngine;

namespace PlayerScripts
{
    public class WeaponTransfer : NetworkBehaviour
    {
        public bool Handling
        {
            get => _handling;
            private set => _handling = value; 
        }
        [SyncVar] private bool _inTransfer;
        [SyncVar] private NetworkIdentity _targetIdentity;
        private BaseWeapon _weaponInTransfer;
        private WeaponTransfer _receiver;
        [SerializeField] private InputHandler input;
        [SerializeField] private float transferSpeed = 5f; // Speed of weapon flying
        private Vector3 _startPosition;
        private Vector3 _endPosition;
        private Shield _shield;
        private float _transferProgress;
        [SyncVar] private bool _handling;
       
        private void Start()
        {
            _shield = GetComponentInParent<Shield>();
        }
        private void Update()
        {
            if (!isLocalPlayer || input is null) return;
            if (!input.Transfer || _targetIdentity is null || _inTransfer) return;
            if (_shield != null && _shield.IsShieldActive) return;
            SendWeapon(_targetIdentity);
        }
        [Command]
        private void SendWeapon(NetworkIdentity weaponIdentity)
        {
            BaseWeapon weapon = weaponIdentity.GetComponent<BaseWeapon>();
            NetworkIdentity receiverNetIdentity = _receiver.GetComponentInParent<NetworkIdentity>();
            _handling = false;
            _inTransfer = true;
            _targetIdentity = null;
            _weaponInTransfer = weapon;
            _weaponInTransfer.ChangeTransferStatus(true, input);
            _weaponInTransfer.transform.SetParent(null);
            _startPosition = _weaponInTransfer.transform.position;
            RpcStartTransfer(_weaponInTransfer.gameObject, _startPosition, receiverNetIdentity, _receiver.transform.localPosition);
        }
        [ClientRpc]
        private void RpcStartTransfer(GameObject weaponObj, Vector3 start, NetworkIdentity receiverIdentity, Vector3 slotLocalOffset)
        {
            if (receiverIdentity == null) return;
            weaponObj.transform.SetParent(null);
            StartCoroutine(TransferWeapon(weaponObj, start, receiverIdentity.transform, slotLocalOffset));
        }
        private IEnumerator TransferWeapon(GameObject weaponObj, Vector3 start, Transform receiverRoot, Vector3 slotLocalOffset)
        {
            float progress = 0f;
            while (progress < 1f)
            {
                progress += Time.deltaTime * transferSpeed;
                Vector3 slotWorldPos = receiverRoot.TransformPoint(slotLocalOffset);
                weaponObj.transform.position = Vector3.Lerp(start, slotWorldPos, progress);
                yield return null;
            }
            if (isLocalPlayer)
                CmdFinishTransfer();
        }
        
        [Command]
        private void CmdFinishTransfer()
        {
            NetworkIdentity weaponIdentity = _weaponInTransfer.GetComponent<NetworkIdentity>();
            weaponIdentity.RemoveClientAuthority();
            if (_receiver.connectionToClient != null)
                weaponIdentity.AssignClientAuthority(_receiver.connectionToClient);
            Handling = false;
            _receiver.Handling = true;
            PickupWeapon(_weaponInTransfer, _receiver);
        }
        [ClientRpc]
        private void PickupWeapon(BaseWeapon weapon, WeaponTransfer slot)
        {
            weapon.transform.SetParent(slot.transform);
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localRotation = Quaternion.identity;
            weapon.ChangeTransferStatus(false, slot.input);
            slot._targetIdentity = weapon.GetComponent<NetworkIdentity>();
            PlayerHUD targetHUD = HUDManager.Instance.GetHUDByPosition(slot.transform.position.x);
            weapon.SetHUD(targetHUD);  
            _inTransfer = false;
            StartCoroutine(DelayedFlip(weapon, slot));
            
        }
        private IEnumerator DelayedFlip(BaseWeapon weapon, WeaponTransfer slot)
        {
            yield return null; // wait one frame
            weapon.SyncDirection(slot.transform.parent);
        }
        public void SetWeaponSlot(WeaponTransfer slot) => _receiver = slot;
        public void SetTarget(NetworkIdentity weaponIdentity)
        {
            _targetIdentity = weaponIdentity;
            _handling = true;
        }
    }
}