using NUnit.Framework;
using UnityEngine;
using LevelEditor;
using LevelEditor.Tiles;
using LevelEditor.IO.Data;
using System.Collections.Generic;
using System.Reflection;

public class LevelBuilderTests
{
    private LevelBuilder _builder;
    private List<GameObject> _createdObjects = new();

    private GroundTile CreateTile(string id)
    {
        var tile = ScriptableObject.CreateInstance<GroundTile>();
        tile.tileID = id;
        return tile;
    }

    private GameObject CreatePrefab(string name)
    {
        var go = new GameObject(name);
        _createdObjects.Add(go);
        return go;
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var go in _createdObjects)
            Object.DestroyImmediate(go);
        _createdObjects.Clear();
    }
    
    [Test]
    public void FindEnemyByName_NullName_ReturnsNull()
    {
        _builder = new LevelBuilder(null, new GroundTile[0], new GameObject[0]);
        var method = typeof(LevelBuilder).GetMethod("FindEnemyByName",
            BindingFlags.NonPublic | BindingFlags.Instance);
        var result = method.Invoke(_builder, new object[] { null });
        Assert.IsNull(result);
    }

    [Test]
    public void FindEnemyByName_EmptyName_ReturnsNull()
    {
        _builder = new LevelBuilder(null, new GroundTile[0], new GameObject[0]);
        var method = typeof(LevelBuilder).GetMethod("FindEnemyByName",
            BindingFlags.NonPublic | BindingFlags.Instance);
        var result = method.Invoke(_builder, new object[] { "" });
        Assert.IsNull(result);
    }

    [Test]
    public void FindEnemyByName_NotInCache_ReturnsNull()
    {
        _builder = new LevelBuilder(null, new GroundTile[0], new GameObject[0]);
        var method = typeof(LevelBuilder).GetMethod("FindEnemyByName",
            BindingFlags.NonPublic | BindingFlags.Instance);
        var result = method.Invoke(_builder, new object[] { "NonExistentEnemy" });
        Assert.IsNull(result);
    }

    [Test]
    public void TileCache_DuplicateTileIDs_OnlyKeepsFirst()
    {
        var tile1 = CreateTile("tile_001");
        var tile2 = CreateTile("tile_001"); // same ID

        _builder = new LevelBuilder(null, new[] { tile1, tile2 }, new GameObject[0]);

        var cacheField = typeof(LevelBuilder).GetField("_tileCache",
            BindingFlags.NonPublic | BindingFlags.Instance);
        var cache = (Dictionary<string, GroundTile>)cacheField.GetValue(_builder);

        Assert.AreEqual(1, cache.Count);
        Assert.AreEqual(tile1, cache["tile_001"]);
    }

    [Test]
    public void TileCache_MultipleTiles_CachesAll()
    {
        var tiles = new[]
        {
            CreateTile("tile_001"),
            CreateTile("tile_002"),
            CreateTile("tile_003")
        };

        _builder = new LevelBuilder(null, tiles, new GameObject[0]);

        var cacheField = typeof(LevelBuilder).GetField("_tileCache",
            BindingFlags.NonPublic | BindingFlags.Instance);
        var cache = (Dictionary<string, GroundTile>)cacheField.GetValue(_builder);

        Assert.AreEqual(3, cache.Count);
    }

    [Test]
    public void PrefabCache_MultiplePrefabs_CachesAll()
    {
        var prefabs = new[]
        {
            CreatePrefab("Prefab1"),
            CreatePrefab("Prefab2"),
            CreatePrefab("Prefab3")
        };

        _builder = new LevelBuilder(null, new GroundTile[0], prefabs);

        var cacheField = typeof(LevelBuilder).GetField("_prefabCache",
            BindingFlags.NonPublic | BindingFlags.Instance);
        var cache = (Dictionary<string, GameObject>)cacheField.GetValue(_builder);

        Assert.AreEqual(3, cache.Count);
    }

    [Test]
    public void PrefabCache_DuplicateNames_OnlyKeepsFirst()
    {
        var prefab1 = CreatePrefab("Prefab1");
        var prefab2 = CreatePrefab("Prefab1"); // same name

        _builder = new LevelBuilder(null, new GroundTile[0], new[] { prefab1, prefab2 });

        var cacheField = typeof(LevelBuilder).GetField("_prefabCache",
            BindingFlags.NonPublic | BindingFlags.Instance);
        var cache = (Dictionary<string, GameObject>)cacheField.GetValue(_builder);

        Assert.AreEqual(1, cache.Count);
    }

    [Test]
    public void BuildPrefabs_UnknownPrefabName_ReturnsEmptyList()
    {
        _builder = new LevelBuilder(null, new GroundTile[0], new GameObject[0]);
        var prefabData = new List<PrefabData>
        {
            new PrefabData { prefabName = "NonExistent", x = 0, y = 0, z = 0 }
        };

        var result = _builder.BuildPrefabs(prefabData);
        Assert.AreEqual(0, result.Count);
    }

    [Test]
    public void BuildPrefabs_EmptyList_ReturnsEmptyList()
    {
        _builder = new LevelBuilder(null, new GroundTile[0], new GameObject[0]);
        var result = _builder.BuildPrefabs(new List<PrefabData>());
        Assert.AreEqual(0, result.Count);
    }
}