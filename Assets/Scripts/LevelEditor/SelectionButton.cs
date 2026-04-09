using LevelEditor.Tiles;
using UnityEngine;
using UnityEngine.UI;

namespace LevelEditor
{
    public class SelectionButton : MonoBehaviour
    {
        private Button _button;
        private EditorController _controller;

        public void Setup(int index, SelectionType type, EditorController controller)
        {
            _controller = controller;
            _button = GetComponent<Button>();
            _button.onClick.AddListener(() =>
            {
                if (type == SelectionType.Tile) _controller.SelectTile(index);
                else _controller.SelectPrefab(index);
            });
        }
    }
}

