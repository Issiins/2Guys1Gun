using BaseScripts;
using LevelEditor.IO.UI;
using LevelEditor.StateMachine.States;
using UnityEngine;

namespace LevelEditor.StateMachine
{
    public class EditorStateMachine : MonoBehaviour
    {
        [SerializeField] private EditorController controller;
        [SerializeField] private UIController ui;

        public IdleState IdleState { get; private set; }
        public BuildState BuildState { get; private set; }
        public TestState TestState { get; private set; }
        public ObjectEditState ObjectUIEditState { get; private set; }
        protected BaseState currentState;
        private BaseState _queuedState;

        private void Awake()
        {
            IdleState = new IdleState(this, controller, ui);
            BuildState = new BuildState(this, controller, ui);
            TestState = new TestState(this, controller);
            ObjectUIEditState = new ObjectEditState(this, controller);
            currentState = IdleState;
        }
        private void Start() => currentState?.EnterState();
        private void Update()
        {
            if (_queuedState != null)
            {
                currentState.ExitState();
                currentState = _queuedState;
                currentState.EnterState();
                _queuedState = null;
            }
            currentState?.UpdateState();
        }
        private void FixedUpdate() => currentState?.FixedUpdateState();
        public void QueueNextState(BaseState state)
        {
            if (state.GetType() != currentState.GetType())
                _queuedState = state;
        }
    }
}