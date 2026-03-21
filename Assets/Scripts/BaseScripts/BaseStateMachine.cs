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
            if (!isLocalPlayer) return;
            currentState?.EnterState();
        }
        private void Update()
        {
            if (!isLocalPlayer) return;
            if (_queuedState != null)
            {
                currentState.ExitState();
                currentState = _queuedState;
                currentState.EnterState();
                _queuedState = null;
            }
            currentState?.UpdateState();
        }
        private void FixedUpdate()
        {
            if (!isLocalPlayer) return;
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
            if (!isLocalPlayer) return;
            if (state.GetType() != currentState.GetType())
            {
                _queuedState = state;
            }
        }
    }
}