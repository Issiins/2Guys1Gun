using BaseScripts;
using Mirror;
using UnityEngine;

namespace Entity.Enemy.Attacks
{
    [CreateAssetMenu(fileName = "FistAttack", menuName = "Enemy/Attacks/Fist")]
    public class FistAttackData : BaseEnemyAttackData
    {
        [SerializeField] private Projectile fistPrefab;
        [SerializeField] private float fallSpeed = 25f;
        [SerializeField] private float spawnHeight = 8f;
        public override void PerformAttack(Transform attacker, LayerMask targetLayerMask)
        {
            var captain = attacker.GetComponent<BaseEnemy>();
            if (captain.TargetPlayer == null) return;
            Vector3 spawnPos = captain.TargetPlayer.position + Vector3.up * spawnHeight;
            GameObject fistObj = Instantiate(fistPrefab.gameObject, spawnPos, Quaternion.identity);
            var projectile = fistObj.GetComponent<Projectile>();
            var adapter = attacker.GetComponent<EnemyDamageSourceAdapter>();
            NetworkIdentity ownerNetId = adapter.netIdentity;
            projectile.Initialize(
                Vector2.down * fallSpeed,
                DamageAmount,
                KnockbackForce,
                ownerNetId,
                5f
            );

            if (NetworkServer.active)
                NetworkServer.Spawn(fistObj);
        }

        public override bool CanAttack(Transform attackerPos, Transform targetPos)
        {
            return Vector2.Distance(attackerPos.position, targetPos.position) <= AttackRange;
        }
    }
}