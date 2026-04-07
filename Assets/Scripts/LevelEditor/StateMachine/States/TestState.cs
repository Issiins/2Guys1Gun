using BaseScripts;
using LevelEditor;
using LevelEditor.IO;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LevelEditor.StateMachine.States
{
    public class TestState : BaseState
    {
        private readonly EditorStateMachine _machine;
        private readonly EditorController _controller;

        public TestState(EditorStateMachine machine, EditorController controller)
        {
            _machine = machine;
            _controller = controller;
        }
        public override void EnterState()
        {
            LevelSaveLoad saveLoad = Object.FindFirstObjectByType<LevelSaveLoad>();
            saveLoad.SaveOriginalState();
            Physics2D.simulationMode = SimulationMode2D.Update;
            NetworkManager.singleton.StartHost();
        }
        public override void UpdateState()
        {
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
                _machine.QueueNextState(_machine.IdleState);
        }
        public override void ExitState()
        {
            NetworkManager.singleton.StopHost();
            LevelSaveLoad saveLoad = Object.FindFirstObjectByType<LevelSaveLoad>();
            saveLoad.RestoreOriginalState();
        }
    }
}