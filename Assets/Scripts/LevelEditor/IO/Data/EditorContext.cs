using BaseScripts;
using Entity.Enemy;
using LevelEditor.IO.UI;

namespace LevelEditor.IO.Data
{
    public class EditorContext
    {
        public BaseEnemy[] Enemies { get; set; }
        public BaseWeapon[] Weapons { get; set; }
        public SpawnerEditorUI SpawnerEditorUI { get; set; }
        public ChestEditorUI ChestEditorUI { get; set; }
    }
}