using System;
using LevelEditor.Tiles;

namespace LevelEditor.IO.Data
{
    [Serializable]
    public class TileData
    {
        public int x;
        public int y;
        public TileType tileType;
        public string tileID;
    }
}