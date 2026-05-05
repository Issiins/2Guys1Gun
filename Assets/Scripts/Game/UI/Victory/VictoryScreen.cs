using UnityEngine;

namespace Game
{
    public class VictoryScreen : MonoBehaviour, IUIWindow
    {
        public static VictoryScreen Instance;
        private void Awake()
        {
            Instance = this;
            gameObject.SetActive(false);
        }
        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);
        public void Show(string message) { }
        public bool IsVisible => gameObject.activeSelf;
        public void OnBackToLobbyClicked() => VictoryScreenManager.Instance?.OnBackToLobbyClicked();
    }
}