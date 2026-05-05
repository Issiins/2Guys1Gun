using System;
using System.Collections.Generic;
using LevelEditor.IO.Data;

namespace LevelEditor.IO
{
    [Serializable]
    public class LevelData
    {
        public List<TileData> tiles = new();
        public List<PrefabData> prefabs = new();
        public List<SpawnerData> spawners = new();
        public List<GoalData> goals = new();
        public WorldBorderData worldBounds = new();
        public List<ChestData> chests = new();
    }
}