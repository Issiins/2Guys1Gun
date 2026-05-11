using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using LevelEditor;
using LevelEditor.IO;
using LevelEditor.IO.Data;
using LevelEditor.Tiles;

public class LevelBuildingTests
{
    private List<GameObject> _created = new();

    [TearDown]
    public void TearDown()
    {
        foreach (var go in _created)
            if (go != null) Object.DestroyImmediate(go);
        _created.Clear();
    }

    private LevelData CreateTestLevelData()
    {
        return new LevelData
        {
            tiles = new List<TileData>
            {
                new TileData { x = 0, y = 0, tileID = "tile_001", tileType = TileType.Wall },
                new TileData { x = 1, y = 0, tileID = "tile_001", tileType = TileType.Wall },
                new TileData { x = 2, y = 0, tileID = "tile_002", tileType = TileType.Wall }
            },
            prefabs = new List<PrefabData>
            {
                new() { prefabName = "SpawnPoint", x = 1f, y = 2f, z = 0f }
            },
            spawners = new List<SpawnerData>
            {
                new() { prefabName = "Spawner", spawnRate = 2f, numOfEnemies = 5, health = 100f }
            },
            goals = new List<GoalData>
            {
                new() { goalType = GoalType.KillAllEnemies }
            },
            chests = new List<ChestData>
            {
                new() { prefabName = "Chest", weaponPrefabName = "Pistol", x = 3f, y = 1f, z = 0f }
            },
            worldBounds = new WorldBorderData { x = 20, y = 10 }
        };
    }

    [Test]
    public void LevelData_SerializeDeserialize_PreservesTiles()
    {
        var original = CreateTestLevelData();
        string json = JsonUtility.ToJson(original);
        var loaded = JsonUtility.FromJson<LevelData>(json);

        Assert.AreEqual(original.tiles.Count, loaded.tiles.Count);
        Assert.AreEqual(original.tiles[0].tileID, loaded.tiles[0].tileID);
        Assert.AreEqual(original.tiles[0].x, loaded.tiles[0].x);
        Assert.AreEqual(original.tiles[0].y, loaded.tiles[0].y);
    }

    [Test]
    public void LevelData_SerializeDeserialize_PreservesPrefabs()
    {
        var original = CreateTestLevelData();
        string json = JsonUtility.ToJson(original);
        var loaded = JsonUtility.FromJson<LevelData>(json);

        Assert.AreEqual(original.prefabs.Count, loaded.prefabs.Count);
        Assert.AreEqual(original.prefabs[0].prefabName, loaded.prefabs[0].prefabName);
        Assert.AreEqual(original.prefabs[0].x, loaded.prefabs[0].x);
    }

    [Test]
    public void LevelData_SerializeDeserialize_PreservesSpawners()
    {
        var original = CreateTestLevelData();
        string json = JsonUtility.ToJson(original);
        var loaded = JsonUtility.FromJson<LevelData>(json);

        Assert.AreEqual(original.spawners.Count, loaded.spawners.Count);
        Assert.AreEqual(original.spawners[0].spawnRate, loaded.spawners[0].spawnRate);
        Assert.AreEqual(original.spawners[0].numOfEnemies, loaded.spawners[0].numOfEnemies);
        Assert.AreEqual(original.spawners[0].health, loaded.spawners[0].health);
    }

    [Test]
    public void LevelData_SerializeDeserialize_PreservesGoals()
    {
        var original = CreateTestLevelData();
        string json = JsonUtility.ToJson(original);
        var loaded = JsonUtility.FromJson<LevelData>(json);

        Assert.AreEqual(original.goals.Count, loaded.goals.Count);
        Assert.AreEqual(original.goals[0].goalType, loaded.goals[0].goalType);
    }

    [Test]
    public void LevelData_SerializeDeserialize_PreservesChests()
    {
        var original = CreateTestLevelData();
        string json = JsonUtility.ToJson(original);
        var loaded = JsonUtility.FromJson<LevelData>(json);

        Assert.AreEqual(original.chests.Count, loaded.chests.Count);
        Assert.AreEqual(original.chests[0].weaponPrefabName, loaded.chests[0].weaponPrefabName);
        Assert.AreEqual(original.chests[0].prefabName, loaded.chests[0].prefabName);
    }

    [Test]
    public void LevelData_SerializeDeserialize_PreservesWorldBounds()
    {
        var original = CreateTestLevelData();
        string json = JsonUtility.ToJson(original);
        var loaded = JsonUtility.FromJson<LevelData>(json);

        Assert.AreEqual(original.worldBounds.x, loaded.worldBounds.x);
        Assert.AreEqual(original.worldBounds.y, loaded.worldBounds.y);
    }

    [Test]
    public void LevelData_CorruptedJson_ReturnsNull()
    {
        string corruptJson = "{ this is not valid json !!!";
        LevelData result;
        try { result = JsonUtility.FromJson<LevelData>(corruptJson); }
        catch { result = null; }
        Assert.IsNull(result);
    }

    [Test]
    public void LevelData_EmptyJson_ReturnsEmptyLevelData()
    {
        var empty = new LevelData();
        string json = JsonUtility.ToJson(empty);
        var loaded = JsonUtility.FromJson<LevelData>(json);

        Assert.AreEqual(0, loaded.tiles.Count);
        Assert.AreEqual(0, loaded.prefabs.Count);
        Assert.AreEqual(0, loaded.spawners.Count);
    }

    [Test]
    public void LevelBuilder_UnknownPrefab_ReturnsEmptyList()
    {
        var builder = new LevelBuilder(null, new GroundTile[0], new GameObject[0], null, null);
        var prefabs = new List<PrefabData>
        {
            new() { prefabName = "NonExistent", x = 0, y = 0, z = 0 }
        };
        var result = builder.BuildPrefabs(prefabs);
        Assert.AreEqual(0, result.Count);
    }
}