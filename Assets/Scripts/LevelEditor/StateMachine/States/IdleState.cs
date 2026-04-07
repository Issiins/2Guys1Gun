using BaseScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LevelEditor.StateMachine.States
{
    public class IdleState : BaseState
    {
        private readonly EditorStateMachine _machine;
        private readonly EditorController _controller;
        private readonly GameObject _ui;

        public IdleState(EditorStateMachine machine, EditorController controller, GameObject ui)
        {
            _machine = machine;
            _controller = controller;
            _ui = ui;
        }

        public override void EnterState()
        {
            _ui.SetActive(true);
            Physics2D.simulationMode = SimulationMode2D.Script;
        }

        public override void ExitState()
        {
            _ui.SetActive(false);
        }

        public override void UpdateState()
        {
            _controller.HandleHotkeys();
            if (_controller.HasSelection)
                _machine.QueueNextState(_machine.BuildState);
            
            if (Keyboard.current[Key.F5].wasPressedThisFrame)
            {
                if (!_controller.CanTest())
                {
                    return;
                }
                _machine.QueueNextState(_machine.TestState);
            }
        }
    }
}