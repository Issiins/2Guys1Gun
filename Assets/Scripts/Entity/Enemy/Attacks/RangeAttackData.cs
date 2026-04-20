using BaseScripts;
using Mirror;
using UnityEngine;

namespace Entity.Enemy.Attacks
{
   [CreateAssetMenu(fileName = "RangedAttack", menuName = "Enemy/Attacks/Ranged")]
    public class RangedAttackData : BaseEnemyAttackData
    {
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private float projectileSpeed = 20f;
        [SerializeField] private Vector2 spawnOffset = new Vector2(0.6f, 0.3f);
        [SerializeField] private float projectileLifetime = 4f;
        public override void PerformAttack(Transform attacker, LayerMask targetLayerMask)
        {
            if (projectilePrefab == null)
                return;
            var enemy = attacker.GetComponent<BaseEnemy>();
            if (enemy?.TargetPlayer == null) return;
            Vector3 direction = (enemy.TargetPlayer.position - attacker.position).normalized;
            Vector3 spawnPos = attacker.position + new Vector3(
                spawnOffset.x * Mathf.Sign(direction.x),
                spawnOffset.y,
                0f
            );
            GameObject projObj = Instantiate(projectilePrefab.gameObject, spawnPos, Quaternion.identity);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            projObj.transform.rotation = Quaternion.Euler(0, 0, angle);
            var projectile = projObj.GetComponent<Projectile>();
            if (projectile == null) return;
            var adapter = attacker.GetComponent<EnemyDamageSourceAdapter>();
            NetworkIdentity ownerNetId = adapter != null ? adapter.netIdentity : null;
            projectile.Initialize(
                direction * projectileSpeed,
                DamageAmount, 
                KnockbackForce,
                ownerNetId,
                projectileLifetime
            );
            if (!NetworkServer.active) return;
            NetworkServer.Spawn(projObj);
        }
        public override bool CanAttack(Transform attackerPos, Transform targetPos)
        {
            float distance = Vector2.Distance(attackerPos.position, targetPos.position);
            return distance <= AttackRange;
        }
    }
}