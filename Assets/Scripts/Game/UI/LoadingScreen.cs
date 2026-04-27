using UnityEngine;
using TMPro;
using System.Collections;

namespace Game
{
    public class LoadingScreen : MonoBehaviour, IUIWindow
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private float fadeDuration = 2f;
        private Coroutine _fadeCoroutine;
        public bool IsVisible => canvasGroup.alpha > 0;
        private void Awake()
        {
            canvasGroup.alpha = 0;
            canvasGroup.blocksRaycasts = false;
        }
        public void Show() => Show("Loading...");
        public void Show(string message)
        {
            if (statusText != null) statusText.text = message;
            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = StartCoroutine(Fade(1f));
        }
        public void Hide()
        {
            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = StartCoroutine(Fade(0f));
        }
        private IEnumerator Fade(float targetAlpha)
        {
            canvasGroup.blocksRaycasts = (targetAlpha > 0);
            canvasGroup.interactable = (targetAlpha > 0);
            float startAlpha = canvasGroup.alpha;
            float time = 0;
            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
                yield return null;
            }
            canvasGroup.alpha = targetAlpha;
            _fadeCoroutine = null;
        }
    }
    
}