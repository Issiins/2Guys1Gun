using Unity.VisualScripting;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Game
{
    public class ConfirmMessage : Message
    {
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;

        private Action _onConfirm;
        private Action _onCancel;

        public override void Awake()
        {
            base.Awake();
            gameObject.SetActive(false);

            if (yesButton != null) yesButton.onClick.AddListener(OnYes);
            if (noButton != null) noButton.onClick.AddListener(OnNo);
        }

        public void Show(string message, Action confirmAction, Action cancelAction = null)
        {
            base.Show(message);

            _onConfirm = confirmAction;
            _onCancel = cancelAction ?? (() => { });
        }

        private void OnYes()
        {
            _onConfirm?.Invoke();
            Hide();
        }

        private void OnNo()
        {
            _onCancel?.Invoke();
            Hide();
        }
    }
}