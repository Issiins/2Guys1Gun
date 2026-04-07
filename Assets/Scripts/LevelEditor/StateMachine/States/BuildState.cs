using BaseScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LevelEditor.StateMachine.States
{
    public class BuildState : BaseState
    {
        private readonly EditorStateMachine _machine;
        private readonly EditorController _controller;
        private readonly GameObject _ui;

        public BuildState(EditorStateMachine machine, EditorController controller, GameObject ui)
        {
            _machine = machine;
            _controller = controller;
            _ui = ui;
        }

        public override void EnterState()
        {
            _ui.SetActive(false);
        }

        public override void UpdateState()
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                _controller.ClearSelection();
                _machine.QueueNextState(_machine.IdleState);
                return;
            }
            _controller.HandleHotkeys();
            _controller.HandlePlacement();
        }

        public override void ExitState()
        {
            _ui.SetActive(true);
        }
    }
}