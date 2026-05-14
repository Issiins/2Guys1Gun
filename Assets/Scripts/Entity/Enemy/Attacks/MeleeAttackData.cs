using BaseScripts;
using Mirror;
using PlayerScripts;
using Unity.VisualScripting;
using UnityEngine;

namespace Entity.Enemy.Attacks
{
    [CreateAssetMenu(fileName = "MeleeAttack", menuName = "Enemy/Attacks/Melee")]
    public class MeleeAttackData : BaseEnemyAttackData
    {
        public override void PerformAttack(Transform attacker, LayerMask targetLayerMask)
        {
            if (!NetworkServer.active) return;
            Collider2D hit = Physics2D.OverlapCircle(attacker.position, AttackRange, targetLayerMask);
            if(!hit) return;
            var player = hit.GetComponent<Player>();
            var adapter = attacker.GetComponent<EnemyDamageSourceAdapter>();
            player.TakeDamageFromSource(adapter.netIdentity); // Take player damage
            TakeKnockback(player.Rigidbody, attacker);
        }

        private void TakeKnockback(Rigidbody2D rb, Transform attacker)
        {
            var direction = (rb.transform.position - attacker.position).normalized;
            rb.AddForce(direction * KnockbackForce, ForceMode2D.Impulse);
        }

        public override bool CanAttack(Transform attackerPos, Transform targetPos)
        {
            float distance = Vector2.Distance(attackerPos.position, targetPos.position);
            return distance <= AttackRange;
        }
    }
}