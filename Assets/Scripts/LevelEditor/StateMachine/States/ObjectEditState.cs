using BaseScripts;
using LevelEditor.IO.UI;
using UnityEngine.InputSystem;

namespace LevelEditor.StateMachine.States
{
    public class ObjectEditState : BaseState
    {
        private readonly EditorStateMachine _machine;
        private readonly EditorController _controller;
        private ObjectUI _currentUI;

        public ObjectEditState(EditorStateMachine machine, EditorController controller)
        {
            _machine = machine;
            _controller = controller;
        }

        public void SetUI(ObjectUI ui)
        {
            _currentUI?.Hide(); 
            _currentUI = ui;
            _currentUI?.Show();
        }

        public override void EnterState()
        {
            _controller.DisableInputs();
        }

        public override void ExitState()
        {
            _currentUI?.Hide();
            _controller.EnableInputs();
        }

        public override void UpdateState()
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
                _machine.QueueNextState(_machine.IdleState);
        }
    }
}