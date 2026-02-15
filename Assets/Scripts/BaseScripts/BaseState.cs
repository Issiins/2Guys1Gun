using UnityEngine;

namespace BaseScripts
{
    public abstract class BaseState
    {
        public abstract void EnterState();
        public abstract void ExitState();
        public abstract void UpdateState();
        public virtual void FixedUpdateState(){}
        public virtual void OnTriggerEnter(Collider2D other){}
        public virtual void OnTriggerStay(Collider2D other){}
        public virtual void OnTriggerExit(Collider2D other){}
    }
}