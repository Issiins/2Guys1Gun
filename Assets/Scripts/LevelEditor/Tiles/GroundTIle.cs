using UnityEngine;
using UnityEngine.Tilemaps;
namespace LevelEditor.Tiles
{
    [CreateAssetMenu(menuName = "Tiles/GroundTile")]
    public class GroundTile : Tile
    {
        private TileType _tileType;
    }
}
