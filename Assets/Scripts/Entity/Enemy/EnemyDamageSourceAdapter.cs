using BaseScripts;
using Mirror;
using UnityEngine;

namespace Entity.Enemy
{
    public class EnemyDamageSourceAdapter : NetworkBehaviour, IDamageSource
    {
        private BaseEnemyAttackData _currentAttack;

        public void SetAttack(BaseEnemyAttackData attack) => _currentAttack = attack;
        public float DamageAmount => _currentAttack != null ? _currentAttack.DamageAmount : 0f;
        public GameObject Owner
        {
            get => gameObject;
        }
    }
}