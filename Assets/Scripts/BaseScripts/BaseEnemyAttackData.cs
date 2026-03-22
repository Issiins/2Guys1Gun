using Entity;
using Mirror;
using Unity.VisualScripting;
using UnityEngine;

namespace BaseScripts
{
    public abstract class BaseEnemyAttackData : ScriptableObject, IDamageSource
    {
        [SerializeField] protected string attackName;
        [SerializeField] private float attackCooldown  = 2f;
        [SerializeField] private float windupTime = 0.3f;
        [SerializeField] private float recoverTime = 0.3f;
        [SerializeField] private float damageAmount = 10f;
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private float knockbackForce = 5f;
        public float DamageAmount => damageAmount;
        public float AttackCooldown => attackCooldown;
        public float RecoverTime => recoverTime;
        public float KnockbackForce => knockbackForce;
        public float AttackRange => attackRange;
        public float WindupTime => windupTime;
        public string AttackName => attackName;
        public GameObject Owner { get; set; }
        protected NetworkIdentity GetOwnerIdentity()
        {
            if (Owner == null) return null;
            return Owner.GetComponent<NetworkIdentity>();
        }
        public abstract void PerformAttack(Transform attacker, LayerMask targetLayerMask);
        public abstract bool CanAttack(Transform attackerPos, Transform targetPos);
        
    }
}