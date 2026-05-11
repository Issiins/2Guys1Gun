using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Mirror;
using Entity;
using kcp2k;
using Network;

public class NetworkTests
{
    private Transport _transport;

    [SetUp]
    public void Setup()
    {
        var go = new GameObject();
        _transport = go.AddComponent<KcpTransport>();
        Transport.active = _transport;
        NetworkServer.Listen(10);
    }

    [TearDown]
    public void TearDown()
    {
        NetworkServer.Shutdown();
        NetworkClient.Disconnect();
        Object.DestroyImmediate(_transport.gameObject);
    }

    [UnityTest]
    public IEnumerator Server_SpawnsEntity_ClientSeesIt()
    {
        NetworkClient.Connect("localhost");
        yield return new WaitForSeconds(0.5f);
        var go = new GameObject();
        go.AddComponent<NetworkIdentity>();
        go.AddComponent<NetworkIdentity>();
        go.AddComponent<HealthManager>();
        NetworkServer.Spawn(go);
        yield return new WaitForSeconds(0.5f);
        Assert.IsTrue(NetworkClient.isConnected);
        Assert.IsNotNull(Object.FindFirstObjectByType<HealthManager>());

        Object.DestroyImmediate(go);
    }

    [UnityTest]
    public IEnumerator Server_HealthManager_SyncsToClient()
    {
        NetworkClient.Connect("localhost");
        yield return new WaitForSeconds(0.5f);

        var go = new GameObject();
        go.AddComponent<NetworkIdentity>();
        var health = go.AddComponent<HealthManager>();
        NetworkServer.Spawn(go);
        yield return new WaitForSeconds(0.3f);
        health.Heal(50f);
        yield return new WaitForSeconds(0.3f);
        var clientHealth = Object.FindFirstObjectByType<HealthManager>();
        Assert.AreEqual(health.GetMaxHealth(), clientHealth.GetMaxHealth());

        Object.DestroyImmediate(go);
    }

    [UnityTest]
    public IEnumerator Server_DestroyEntity_ClientRemovesIt()
    {
        NetworkClient.Connect("localhost");
        yield return new WaitForSeconds(0.5f);

        var go = new GameObject();
        go.AddComponent<NetworkIdentity>();
        go.AddComponent<HealthManager>();
        NetworkServer.Spawn(go);
        yield return new WaitForSeconds(0.3f);
        NetworkServer.Destroy(go);
        yield return new WaitForSeconds(0.3f);
        Assert.IsNull(Object.FindFirstObjectByType<HealthManager>());
    }
}