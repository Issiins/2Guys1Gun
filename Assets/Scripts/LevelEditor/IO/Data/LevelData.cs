using System;
using System.Collections.Generic;

namespace LevelEditor.IO
{
    [Serializable]
    public class LevelData
    {
        public List<TileData> tiles = new();
    }
}