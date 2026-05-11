using NUnit.Framework;
using LevelEditor.IO;
using UnityEngine;

public class PathBuilderTests
{
    private LevelSaveLoad _levelSaveLoad;

    [SetUp]
    public void Setup()
    {
        var go = new GameObject();
        _levelSaveLoad = go.AddComponent<LevelSaveLoad>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_levelSaveLoad.gameObject);
    }

    private string PathBuilder(string path)
    {
        var method = typeof(LevelSaveLoad).GetMethod("PathBuilder",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        return (string)method.Invoke(_levelSaveLoad, new object[] { path });
    }

    [Test]
    public void PathBuilder_AddsJsonExtension()
    {
        string result = PathBuilder("TestLevel");
        Assert.IsTrue(result.EndsWith(".json"));
    }

    [Test]
    public void PathBuilder_WithJsonExtension_DoesNotDoubleAdd()
    {
        string result = PathBuilder("TestLevel.json");
        Assert.IsFalse(result.EndsWith(".json.json"));
    }

    [Test]
    public void PathBuilder_TrimsWhitespace()
    {
        string result1 = PathBuilder("TestLevel");
        string result2 = PathBuilder("  TestLevel  ");
        Assert.AreEqual(result1, result2);
    }

    [Test]
    public void PathBuilder_CaseInsensitiveJsonExtension()
    {
        string result1 = PathBuilder("TestLevel.json");
        string result2 = PathBuilder("TestLevel.JSON");
        Assert.AreEqual(result1, result2);
    }

    [Test]
    public void PathBuilder_ContainsLevelsFolder()
    {
        string result = PathBuilder("TestLevel");
        Assert.IsTrue(result.Contains("Levels"));
    }

    [Test]
    public void PathBuilder_DifferentNames_ProduceDifferentPaths(
        [Values("Level1", "Level2", "TutorialLevel")] string levelName)
    {
        string result = PathBuilder(levelName);
        Assert.IsTrue(result.Contains(levelName));
    }
}