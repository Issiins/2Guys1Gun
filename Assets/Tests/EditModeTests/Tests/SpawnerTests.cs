using NUnit.Framework;
using UnityEngine;
using Entity;
using Mirror;
public class SpawnerTests
{
    private Spawner _spawner;

    [SetUp]
    public void Setup()
    {
        var go = new GameObject();
        go.AddComponent<NetworkIdentity>();
        go.AddComponent<Rigidbody2D>();
        go.AddComponent<BoxCollider2D>();
        go.AddComponent<HealthManager>();
        _spawner = go.AddComponent<Spawner>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_spawner.gameObject);
    }
    
    [Test]
    public void SetSpawnrate_ValidValue_SetsCorrectly()
    {
        _spawner.SetSpawnrate(2f);
        Assert.AreEqual(2f, _spawner.GetSpawnRate());
    }

    [Test]
    public void SetSpawnrate_BelowMinimum_ClampsTo01()
    {
        _spawner.SetSpawnrate(-5f);
        Assert.AreEqual(0.1f, _spawner.GetSpawnRate());
    }

    [Test]
    public void SetSpawnrate_Zero_ClampsTo01()
    {
        _spawner.SetSpawnrate(0f);
        Assert.AreEqual(0.1f, _spawner.GetSpawnRate());
    }

    [Test]
    public void SetSpawnrate_MultipleValues_SetsCorrectly(
        [Values(0.1f, 0.5f, 1f, 2f, 5f)] float rate)
    {
        _spawner.SetSpawnrate(rate);
        Assert.AreEqual(rate, _spawner.GetSpawnRate());
    }
    [Test]
    public void SetNumOfEnemies_ValidValue_SetsCorrectly()
    {
        _spawner.SetNumOfEnemies(5);
        Assert.AreEqual(5, _spawner.GetNumOfEnemies());
    }

    [Test]
    public void SetNumOfEnemies_AboveMax_ClampsTo20()
    {
        _spawner.SetNumOfEnemies(100);
        Assert.AreEqual(20, _spawner.GetNumOfEnemies());
    }

    [Test]
    public void SetNumOfEnemies_BelowMin_ClampsTo1()
    {
        _spawner.SetNumOfEnemies(0);
        Assert.AreEqual(1, _spawner.GetNumOfEnemies());
    }

    [Test]
    public void SetNumOfEnemies_Negative_ClampsTo1()
    {
        _spawner.SetNumOfEnemies(-10);
        Assert.AreEqual(1, _spawner.GetNumOfEnemies());
    }

    [Test]
    public void SetNumOfEnemies_MultipleValues_SetsCorrectly(
        [Values(1, 5, 10, 15, 20)] int count)
    {
        _spawner.SetNumOfEnemies(count);
        Assert.AreEqual(count, _spawner.GetNumOfEnemies());
    }
    [Test]
    public void SetInitialDelay_ValidValue_SetsCorrectly()
    {
        _spawner.SetInitialDelay(5f);
        Assert.AreEqual(5f, _spawner.GetInitialDelay());
    }

    [Test]
    public void SetInitialDelay_NegativeValue_ClampsToZero()
    {
        _spawner.SetInitialDelay(-1f);
        Assert.AreEqual(0f, _spawner.GetInitialDelay());
    }

    [Test]
    public void SetInitialDelay_Zero_SetsCorrectly()
    {
        _spawner.SetInitialDelay(0f);
        Assert.AreEqual(0f, _spawner.GetInitialDelay());
    }

    [Test]
    public void SetInitialDelay_MultipleValues_SetsCorrectly(
        [Values(0f, 1f, 3f, 5f, 10f)] float delay)
    {
        _spawner.SetInitialDelay(delay);
        Assert.AreEqual(delay, _spawner.GetInitialDelay());
    }
    
    [Test]
    public void InitializeSpawner_SetsAllValues()
    {
        _spawner.InitializeSpawner(2f, null, 10, 5f);
        Assert.AreEqual(2f, _spawner.GetSpawnRate());
        Assert.AreEqual(10, _spawner.GetNumOfEnemies());
        Assert.AreEqual(5f, _spawner.GetInitialDelay());
    }

    [Test]
    public void InitializeSpawner_NullEnemy_SetsNullPrefab()
    {
        _spawner.InitializeSpawner(1f, null, 5, 3f);
        Assert.IsNull(_spawner.GetEnemyPrefab());
    }

    [Test]
    public void InitializeSpawner_InvalidValues_StillClamps()
    {
        _spawner.InitializeSpawner(-1f, null, 100, -5f);
        Assert.AreEqual(0.1f, _spawner.GetSpawnRate());
        Assert.AreEqual(20, _spawner.GetNumOfEnemies());
        Assert.AreEqual(0f, _spawner.GetInitialDelay());
    }
}