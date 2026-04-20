using BaseScripts;
using Entity;
using Entity.Enemy;
using LevelEditor.IO.UI;
using UnityEngine.InputSystem;

namespace LevelEditor.StateMachine.States
{
    public class SpawnerEditState : BaseState
    {
        private readonly EditorStateMachine _machine;
        private readonly EditorController _controller;
        private readonly UIController _ui;
        private readonly SpawnerEditorUI _spawnerUI;
        private Spawner _currentSpawner;
        private readonly BaseEnemy[] _allEnemies;
        public SpawnerEditState(EditorStateMachine machine, EditorController controller, UIController ui,
            SpawnerEditorUI spawnerUI)
        {
            _machine = machine;
            _controller = controller;
            _ui = ui;
            _spawnerUI = spawnerUI;
            _allEnemies = _controller.GetEnemies();
        }
        public override void EnterState()
        {
            _ui.SetActivePanel(false);
        }
        public override void UpdateState()
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                _machine.QueueNextState(_machine.IdleState);
            }
        }
        public override void ExitState()
        {
            _spawnerUI.ClosePanel();
            _ui.SetActivePanel(true);
        }
        public void StartEditingSpawner(Spawner spawner)
        {
            _currentSpawner = spawner;
            _spawnerUI.ShowForSpawner(spawner, _allEnemies);
        }
    }
}