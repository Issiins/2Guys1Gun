using BaseScripts;
using LevelEditor.IO.Data;
using LevelEditor.IO.UI;
using LevelEditor.StateMachine.States;
using Mirror;
using PlayerScripts;
using UnityEngine;

namespace Entity
{
    public class Chest : NetworkBehaviour, IEditorObject
    {
        [SerializeField] private ChestEditorUI chestEditorUI;
        [SerializeField] private float interactRange = 1.5f;
        [SyncVar] private bool _isOpened;
        [SerializeField ]private BaseWeapon _weaponPrefab;
        [SerializeField] private AudioClip _openSound;
        private AudioSource _audioSource;
        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }
        public void SetWeaponPrefab(BaseWeapon weapon) => _weaponPrefab = weapon;
        public BaseWeapon GetWeaponPrefab() => _weaponPrefab;
        public ObjectUI GetUI() => chestEditorUI;
        public void Init(EditorContext context) => chestEditorUI = context.ChestEditorUI;
        public void OnSelected(EditorContext context)
        {
            chestEditorUI.ShowForChest(this, context.Weapons);
        }
        [Server]
        public void Open(NetworkIdentity playerIdentity)
        {
            if (_weaponPrefab is null) return;
            if (_isOpened || _weaponPrefab == null) return;
            if (Vector2.Distance(transform.position, playerIdentity.transform.position) > interactRange) return;
            _isOpened = true;
            RpcPlayOpenAnimation();
            GiveWeaponToPlayer(playerIdentity);
        }
        
        [Server]
        private void GiveWeaponToPlayer(NetworkIdentity playerIdentity)
        {
            WeaponTransfer slot = playerIdentity.GetComponentInChildren<WeaponTransfer>();
            if (slot == null) return;
            var oldWeapon = slot.GetComponentInChildren<BaseWeapon>();
            if (oldWeapon != null)
                NetworkServer.Destroy(oldWeapon.gameObject);
            var weapon = Instantiate(_weaponPrefab, slot.transform.position, Quaternion.identity);
            NetworkServer.Spawn(weapon.gameObject, playerIdentity.connectionToClient);
            weapon.ServerSetOwner(playerIdentity, playerIdentity.GetComponentInChildren<InputHandler>());
            Invoke(nameof(DestroyPending), 1f);
        }
        [Server]
        private void DestroyPending()=>NetworkServer.Destroy(gameObject);

        [ClientRpc]
        private void RpcPlayOpenAnimation()
        {
            
            _audioSource.PlayOneShot(_openSound, 0.2f);
        }
    }
}