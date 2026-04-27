using UnityEngine;

namespace Game
{
    public class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        private IUIWindow _loadingWindow;
        private void Awake()
        {
            if (_instance == null)
            {
                DontDestroyOnLoad(gameObject);
                _instance = this;
            }
            else
                Destroy(gameObject);
            _loadingWindow = GetComponentInChildren<IUIWindow>(true);
        }
        public static void ShowLoading(string msg = "Loading...") => _instance?._loadingWindow.Show(msg);
        public static void HideLoading()
        {
            if (_instance == null) return;
            _instance._loadingWindow ??= _instance.GetComponentInChildren<IUIWindow>(true);
            _instance._loadingWindow?.Hide();
        }
    }
}