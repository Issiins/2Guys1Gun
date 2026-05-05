using System.Collections;
using BaseScripts;
using Game;
using LevelEditor.StateMachine.States;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LevelEditor.StateMachine.States
{
    public class IdleState : BaseState
    {
        private readonly EditorStateMachine _machine;
        private readonly EditorController _controller;
        private readonly UIController _ui;

        public IdleState(EditorStateMachine machine, EditorController controller, UIController ui)
        {
            _machine = machine;
            _controller = controller;
            _ui = ui;
        }

        public override void EnterState()
        {
            UIManager.HideLoading();
            _ui.gameObject.SetActive(true);
            _ui.SetActivePanel(true);
            Physics2D.simulationMode = SimulationMode2D.Script;
        }

        public override void ExitState()
        {
            _ui.SetActivePanel(false);
        }

        public override void UpdateState()
        {
            if (_controller.TryGetClickedEditorObject(out IEditorObject clickedObject))
            {
                Debug.Log($"[IdleState] Clicked object:{clickedObject.GetType().Name}");
                _machine.ObjectUIEditState.SetUI(clickedObject.GetUI());
                clickedObject.OnSelected(_controller.GetContext());
                _machine.QueueNextState(_machine.ObjectUIEditState);
                return;
            }
            if (_controller.HasSelection)
                _machine.QueueNextState(_machine.BuildState);

            if (Keyboard.current[Key.F5].wasPressedThisFrame)
            {
                if (!_controller.CanTest()) return;
                _machine.QueueNextState(_machine.TestState);
            }
            if (Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                UIManager.ShowLoading("Exiting level editor...");
                _machine.StartCoroutine(LoadScene());
            }
        }
        private IEnumerator LoadScene()
        {
            yield return new WaitForSeconds(0.5f);
            NetworkManagerUtils.StopAndLoadScene("MainMenu");
        }
    }
}