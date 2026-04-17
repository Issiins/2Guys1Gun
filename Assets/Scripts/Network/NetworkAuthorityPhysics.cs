using Mirror;
using UnityEngine;
namespace Network
{
    [RequireComponent(typeof(NetworkIdentity))/*, typeof(NetworkRigidbodyReliable2D))*/]
    public class NetworkAuthorityPhysics : NetworkBehaviour
    {
        [SerializeField] private float delayBeforeAssign = 0.4f; // important

        public override void OnStartServer()
        {
            base.OnStartServer();

            // Delay the assignment so players are fully ready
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
                Debug.Log($"[Server] ✓ Gave authority → {gameObject.name} (X={x:F1})");
            }
            else
            {
                Debug.LogWarning($"[Server] ✗ Still no client for {gameObject.name} at X={x:F1}");
            }
        }

        public override void OnStartAuthority()
        {
            base.OnStartAuthority();
            Debug.Log($"[CLIENT] I HAVE AUTHORITY on {gameObject.name} | X={transform.position.x:F1}");
        }
    }
}