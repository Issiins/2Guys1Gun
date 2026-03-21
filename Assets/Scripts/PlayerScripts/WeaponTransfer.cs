using System.Collections;
using BaseScripts;
using Mirror;
using UnityEngine;

namespace PlayerScripts
{
    public class WeaponTransfer : NetworkBehaviour
    {
        public bool Handling { get; private set; }
        private bool InTransfer { get; set; }
        private BaseWeapon _target;
        private BaseWeapon _weaponInTransfer;
        private WeaponTransfer _receiver;
        [SerializeField] private InputHandler input;
        [SerializeField] private float transferSpeed = 5f; // Speed of weapon flying
        private Vector3 _startPosition;
        private Vector3 _endPosition;
        private float _transferProgress;

        private void Start()
        {
            var weapon = GetComponentInChildren<BaseWeapon>();
            _target = weapon;
        }

        private void Update()
        {
            if (isLocalPlayer && input is not null && input.Transfer && _target is not null && !InTransfer)
            {
                SendWeapon();
            }
        }
        [Command]
        private void SendWeapon()
        {
            Handling = false;
            InTransfer = true;
            _weaponInTransfer = _target;
            _weaponInTransfer.ChangeTransferStatus(true, input);
            _weaponInTransfer.transform.SetParent(null);
            _target = null;
            _startPosition = _weaponInTransfer.transform.position;
            _endPosition = _receiver.transform.position;

            RpcStartTransfer(_weaponInTransfer.gameObject, _startPosition, _endPosition);
        }
        [ClientRpc]
        private void RpcStartTransfer(GameObject weaponObj, Vector3 start, Vector3 end)
        {
            StartCoroutine(TransferWeapon(weaponObj, start, end));
        }
        private IEnumerator TransferWeapon(GameObject weaponObj, Vector3 start, Vector3 end)
        {
            float progress = 0f;
            while (progress < 1f)
            {
                progress += Time.deltaTime * transferSpeed;
                weaponObj.transform.position = Vector3.Lerp(start, end, progress);
                yield return null;
            }
            if (isServer)
                PickupWeapon(_weaponInTransfer, _receiver);
        }
        [ClientRpc]
        private void PickupWeapon(BaseWeapon weapon, WeaponTransfer slot)
        {
            InTransfer = false;
            weapon.transform.SetParent(slot.transform);
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localRotation = Quaternion.identity;
            weapon.ChangeTransferStatus(false, slot.input);
            slot._target = weapon;
            slot.Handling = true;
        }
        public void SetWeaponSlot(WeaponTransfer slot) => _receiver = slot;
    }
}