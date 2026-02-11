using UnityEngine;

namespace BaseScripts
{
    public abstract class BaseState
    {
        public abstract void EnterState();
        public abstract void ExitState();
        public abstract void UpdateState();
        public abstract void FixedUpdateState();
        public abstract void OnTriggerEnter(Collider2D other);
        public abstract void OnTriggerStay(Collider2D other);
        public abstract void OnTriggerExit(Collider2D other);
    }
}