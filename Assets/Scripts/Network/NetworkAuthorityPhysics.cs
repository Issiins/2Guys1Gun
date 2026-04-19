using Mirror;
using UnityEngine;
namespace Network
{
    [RequireComponent(typeof(NetworkIdentity), typeof(NetworkTransformUnreliable))]
    public class NetworkAuthorityPhysics : NetworkBehaviour
    {
        [SerializeField] private float delayBeforeAssign = 0.4f;

        public override void OnStartServer()
        {
            base.OnStartServer();
            
            Invoke(nameof(AssignAuthority), delayBeforeAssign);
        }

        private void AssignAuthority()
        {
            if (!isServer) return;

            float x = transform.position.x;
            NetworkConnectionToClient target = null;

            foreach (var conn in NetworkServer.connections.Values)
            {
                if (conn == null || !conn.isReady || conn.identity == null)
                    continue;

                float playerX = conn.identity.transform.position.x;

                if ((x < 0 && playerX < 0) || (x > 0 && playerX > 0))
                {
                    target = conn;
                    break;
                }
            }

            if (target != null)
            {
                GetComponent<NetworkIdentity>().AssignClientAuthority(target);
            }
        }
    }
}