using UnityEngine;
using System.Collections.Generic;
using System;
using BaseScripts;
using Mirror;

namespace BaseScripts
{
    public abstract class BaseStateMachine : NetworkBehaviour
    {
        protected BaseState currentState;
        private BaseState _queuedState;
        private void Start()
        {
            currentState?.EnterState();
        }
        private void Update()
        {
            currentState?.UpdateState();
        }
        private void FixedUpdate()
        {
            currentState?.FixedUpdateState();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            currentState.OnTriggerEnter(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            currentState.OnTriggerStay(other);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            currentState.OnTriggerExit(other);
        }
        public void QueueNextState(BaseState state)
        {
            if (state == null) return;
            if (currentState != null && currentState.GetType() == state.GetType())
                return;
            currentState?.ExitState();
            currentState = state;
            currentState.EnterState();
        }
    }
}