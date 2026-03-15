using Entity;
using Unity.VisualScripting;
using UnityEngine;

namespace BaseScripts
{
    public abstract class BaseEnemyAttackData : ScriptableObject, IDamageSource
    {
        public float attackCooldown = 2f;
        public float windupTime = 0.3f;
        public float recoverTime = 0.3f;
        public float DamageAmount { get; } = 10f;

        public GameObject Owner { get; }
        protected abstract void PerformAttack(Transform attacker, LayerMask targetLayerMask);
        protected abstract bool CanAttack(Transform attackerPos, Transform targetPos);
        
    }
}