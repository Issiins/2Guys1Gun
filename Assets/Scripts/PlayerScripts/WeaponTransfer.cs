using System;
using System.Collections;
using BaseScripts;
using UnityEngine;

namespace PlayerScripts
{
    public class WeaponTransfer : MonoBehaviour
    {
        public bool Handling { get; private set; }
        private bool InTransfer { get; set; }
        // Weapon in the slot
        private BaseWeapon _target;
        private BaseWeapon _weaponInTransfer;
        [SerializeField] [Tooltip("Reference to other weapon slot")] private WeaponTransfer receiver;
        [SerializeField] private InputHandler input;
        [SerializeField] private float transferSpeed = 5f; // Speed of weapon flying
        private Vector2 _direction;
        private Vector3 _startPosition;
        private Vector3 _endPosition;
        private float _transferProgress;

        private void Start()
        {
            var weapon = GetComponentInChildren<BaseWeapon>();
            if (weapon)
            {
                _target = weapon;
            }
        }

        private void Update()
        {
            if (input.Transfer && _target is not null && !InTransfer)
            {
                SendWeapon();
            }
        }
        void SendWeapon()
        {
            Handling = false;
            InTransfer = true;
            _weaponInTransfer = _target;
            _target = null;
            _startPosition = _weaponInTransfer.transform.position;
            _endPosition = receiver.transform.position;
            
            StartCoroutine("TransferWeapon");
        }
        IEnumerator TransferWeapon()
        {
            _transferProgress = 0f;
            GameObject weaponObj = _weaponInTransfer.gameObject; // Weapon object
            while (_transferProgress < 1f)
            {
                _transferProgress += Time.deltaTime * transferSpeed;
                weaponObj.transform.position = Vector3.Lerp(_startPosition, _endPosition, _transferProgress);
                yield return null;
            }
            PickupWeapon(_weaponInTransfer, receiver); 
            InTransfer = false;
            _weaponInTransfer = null;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Weapon") && _target == null)
            {
                BaseWeapon weapon = other.GetComponent<BaseWeapon>();
                if (weapon != null)
                {
                    PickupWeapon(weapon, this);
                }
            }
        }
        void PickupWeapon(BaseWeapon weapon, WeaponTransfer slot)
        {
            Handling = true;
            weapon.transform.SetParent(slot.transform);
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localRotation = Quaternion.identity;
            slot._target = weapon;
        }
    }
}