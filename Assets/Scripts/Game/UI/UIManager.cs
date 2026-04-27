using UnityEngine;

namespace Game
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;
        private IUIWindow _loadingWindow;

        private void Awake()
        {
            if (Instance == null)
            {
                DontDestroyOnLoad(gameObject);
                Instance = this;
            }
            else { Destroy(gameObject); }

            _loadingWindow = GetComponentInChildren<IUIWindow>(true);
        }

        public static void ShowLoading(string msg = "Loading...")
        {
            Debug.Log($"[UIManager] ShowLoading called: '{msg}'\n{System.Environment.StackTrace}");
            Instance?._loadingWindow.Show(msg);
        }

        public static void HideLoading()
        {
            Debug.Log($"[UIManager] Instance={Instance}, _loadingWindow={Instance?._loadingWindow}");
            if (Instance == null) return;

            // Search again if reference was lost during scene transition
            if (Instance._loadingWindow == null)
                Instance._loadingWindow = Instance.GetComponentInChildren<IUIWindow>(true);

            if (Instance._loadingWindow != null)
            {
                Instance._loadingWindow.Hide();
            }
            else
            {
                Debug.LogWarning("UIManager: Still can't find LoadingWindow to hide it!");
            }
        }
    }
}