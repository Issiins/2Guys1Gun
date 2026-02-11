using UnityEngine;
using System.Collections.Generic;
using System;
using BaseScripts;

namespace BaseScripts
{
    public abstract class BaseStateMachine : MonoBehaviour 
    {
        private BaseState currentState;
        private BaseState queuedState;
        private void Start()
        {
            currentState.EnterState();
        }
        private void Update()
        {
            if (queuedState != null)
            {
                currentState.ExitState();
                currentState = queuedState;
                currentState.EnterState();
                queuedState = null;
            }
            currentState.UpdateState();
        }
        private void FixedUpdate()
        {
            currentState.FixedUpdateState();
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
            queuedState = state;
        }
    }
}