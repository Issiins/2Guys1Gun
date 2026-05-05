using UnityEngine;
namespace LevelEditor.IO.UI
{
    public abstract class ObjectUI : MonoBehaviour
    {
        [SerializeField] protected GameObject panel;

        protected virtual void Awake()
        {
            panel.SetActive(false);
        }
        public virtual void Show() => panel.SetActive(true);
        public virtual void Hide() => panel.SetActive(false);
        public bool IsVisible => panel.activeSelf;
    }
}