using System.Collections;
using BaseScripts;
using UnityEngine;

namespace PlayerScripts
{
    public class WeaponTransfer : MonoBehaviour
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
            if (input is not null && input.Transfer && _target is not null && !InTransfer)
            {
                SendWeapon();
            }
        }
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

            StartCoroutine(TransferWeapon());
        }

        private IEnumerator TransferWeapon()
        {
            _transferProgress = 0f;
            GameObject weaponObj = _weaponInTransfer.gameObject;

            while (_transferProgress < 1f)
            {
                _transferProgress += Time.deltaTime * transferSpeed;
                weaponObj.transform.position = Vector3.Lerp(_startPosition, _endPosition, _transferProgress);
                yield return null;
            }

            PickupWeapon(_weaponInTransfer, _receiver);
        }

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