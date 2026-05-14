using System.Collections;
using System.Runtime.InteropServices.ComTypes;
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
            if (!NetworkServer.active) return;
            var robot = attacker.GetComponent<FlyingRobot.FlyingRobot>();
            if (robot != null)
                robot.StartCoroutine(ExecuteExplosionRoutine(attacker, targetLayerMask));
        }
        private IEnumerator ExecuteExplosionRoutine(Transform attacker, LayerMask targetLayerMask)
        {
            var robot = attacker.GetComponent<FlyingRobot.FlyingRobot>();
            robot?.TriggerExplosion();
            yield return new WaitForSeconds(0.2f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(attacker.position, AttackRange, targetLayerMask);
            foreach (var hit in hits) 
            {
                var entity = hit.GetComponent<Player>();
                if (entity == null) continue;
                var adapter = attacker.GetComponent<EnemyDamageSourceAdapter>();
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