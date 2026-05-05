using LevelEditor.IO.Data;
using LevelEditor.IO.UI;

namespace LevelEditor.StateMachine.States
{
    public interface IEditorObject
    {
        ObjectUI GetUI();
        void Init(EditorContext context);
        void OnSelected(EditorContext context);
    }
}