using BaseScripts;
using UnityEngine;
using Mirror;
using PlayerScripts;

namespace Entity.Enemy.Attacks
{
    [CreateAssetMenu(fileName = "ExplosionAttack", menuName = "Attacks/ExplosionAttack")]
    public class ExplosionAttack : BaseEnemyAttackData
    {
        [SerializeField] private GameObject explosionVFX;
        public override void PerformAttack(Transform attacker, LayerMask targetLayerMask)
        {
            // if (explosionVFX)
            // {
            //     var vfx = Instantiate(explosionVFX, attacker.position, Quaternion.identity);
            //     NetworkServer.Spawn(vfx);
            // }
            Collider2D[] hits = Physics2D.OverlapCircleAll(attacker.position, AttackRange, targetLayerMask);
            foreach (var hit in hits) {
                var entity = hit.GetComponent<Player>();
                if (!entity) 
                    continue;
                var adapter = attacker.GetComponent<EnemyDamageSourceAdapter>();
                var enemy = attacker.GetComponent<BaseEnemy>();
                enemy.Die(); // Destroys the robot on explosion
                entity.TakeDamageFromSource(adapter.netIdentity);
                ApplyKnockback(entity, attacker.position);
            }
        }
        public override bool CanAttack(Transform attackerPos, Transform targetPos)
        {
            return true;
        }
        private void ApplyKnockback(BaseEntity entity, Vector3 blastOrigin)
        {
            var rb = entity.GetComponent<Rigidbody2D>();
            if (!rb) return;
            Vector2 direction = ((Vector3)rb.position - blastOrigin).normalized;
            rb.AddForce(direction * KnockbackForce, ForceMode2D.Impulse);
        }

    }
}