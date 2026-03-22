using Entity;
using Mirror;
using UnityEngine;
namespace Network
{
    public class NetworkDamageCalculator : NetworkBehaviour
    {
        private DamageCalculator _damageCalculator;
        
        public void InitDamageCalculator(HealthManager healthManager)
        {
            _damageCalculator = new DamageCalculator(healthManager);
        }

        public void ProcessHit(NetworkIdentity sourceId, NetworkIdentity statsId)
        {
            CmdProcessHit(sourceId, statsId);
        }
        [Command]
        private void CmdProcessHit(NetworkIdentity sourceId, NetworkIdentity statsId)
        {
            var source = sourceId.GetComponent<IDamageSource>();
            var stats = statsId.GetComponent<RuntimeStats>();
            _damageCalculator.ProcessHit(source, stats);
        }
        
    }
}