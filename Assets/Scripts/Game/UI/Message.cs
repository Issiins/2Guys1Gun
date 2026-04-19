using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Game
{
    public class Message : MonoBehaviour, IUIWindow
    {
        [SerializeField] private Sprite[] frames;
        [SerializeField] private float frameRate = 8f;
        [SerializeField] private float displayTime = 3f;
        private Image _image;
        private Coroutine _animationCoroutine;
        private TMP_Text _messageText;
        private void Awake()
        {
            _image = GetComponent<Image>();
            _messageText = GetComponentInChildren<TMP_Text>();
            gameObject.SetActive(false);
        }
        public void Show() => Show("");
        public void Show(string message)
        {
            if (_messageText != null)
                _messageText.text = message;
            gameObject.SetActive(true);
            StartAnimation();
            CancelInvoke(nameof(Hide));
            Invoke(nameof(Hide), displayTime);
        }
        private void StartAnimation()
        {
            if (_animationCoroutine != null)
                StopCoroutine(_animationCoroutine);

            _animationCoroutine = StartCoroutine(AnimateFrames());
        }
        private IEnumerator AnimateFrames()
        {
            if (frames == null || frames.Length == 0 || _image == null)
                yield break;

            int index = 0;
            while (gameObject.activeSelf)
            {
                _image.sprite = frames[index];
                index = (index + 1) % frames.Length;
                yield return new WaitForSeconds(1f / frameRate);
            }
        }
        public void Hide()
        {
            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
                _animationCoroutine = null;
            }
            gameObject.SetActive(false);
        }
        public bool IsVisible => gameObject.activeSelf;
    }
}