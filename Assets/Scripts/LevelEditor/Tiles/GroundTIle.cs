using UnityEngine;
using UnityEngine.Tilemaps;
namespace LevelEditor.Tiles
{
    [CreateAssetMenu(menuName = "Tiles/GroundTile")]
    public class GroundTile : Tile
    {
        public TileType tileType;
        public string tileID;
    }
}
