using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    public abstract class Message : MonoBehaviour, IUIWindow
    {
        [Header("Animation Settings")]
        [SerializeField] protected Sprite[] frames;
        [SerializeField] protected float frameRate = 8f;
        [Header("General Settings")]
        [SerializeField] protected bool isAlwaysOpen = false;
        [SerializeField] protected float displayTime = 3f;
        protected Image image;
        protected TMP_Text messageText;
        protected Coroutine animationCoroutine;
        public virtual void Awake()
        {
            image = GetComponent<Image>();
            messageText = GetComponentInChildren<TMP_Text>();
            gameObject.SetActive(false);
            if(isAlwaysOpen)
                Show("This message will show up at the start of the level,\nit will display the level's goals");
        }
        public virtual void Show() => Show("");
        public virtual void Show(string message)
        {
            if (messageText != null)
                messageText.text = message;
            gameObject.SetActive(true);
            StartAnimation();
            AutoHide();
        }
        protected virtual void StartAnimation()
        {
            if (animationCoroutine != null)
                StopCoroutine(animationCoroutine);

            animationCoroutine = StartCoroutine(AnimateFrames());
        }
        protected virtual IEnumerator AnimateFrames()
        {
            if (frames == null || frames.Length == 0 || image == null)
                yield break;
            int index = 0;
            while (gameObject.activeSelf)
            {
                image.sprite = frames[index];
                index = (index + 1) % frames.Length;
                yield return new WaitForSeconds(1f / frameRate);
            }
        }
        protected virtual void AutoHide()
        {
            CancelInvoke(nameof(Hide));
            if (displayTime > 0f && !isAlwaysOpen)
                Invoke(nameof(Hide), displayTime);
        }
        public virtual void Hide()
        {
            if (animationCoroutine != null)
            {
                StopCoroutine(animationCoroutine);
                animationCoroutine = null;
            }
            gameObject.SetActive(false);
        }
        public virtual bool IsVisible => gameObject.activeSelf;
    }
}