using System;
using System.Collections.Generic;
using System.IO;
using LevelEditor.Tiles;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace LevelEditor.IO
{
    public class LevelSaveLoad : MonoBehaviour
    {
        private Tilemap _tilemap;
        private GroundTile[] _tiles;
        
        private string SavePath => Application.persistentDataPath + "/level.json";

        public void SaveLevel()
        {
            LevelData levelData = new();

            BoundsInt bounds = _tilemap.cellBounds;
            foreach (Vector3Int pos in bounds.allPositionsWithin)
            {
                GroundTile tile = _tilemap.GetTile<GroundTile>(pos);
                if (tile is null) continue;

                levelData.tiles.Add(new TileData
                {
                    tileID = tile.tileID,
                    x = pos.x,
                    y = pos.y,
                    tileType = tile.tileType
                });
            }

            string json = JsonUtility.ToJson(levelData, true);
            Debug.Log(SavePath);
            File.WriteAllText(SavePath, json);
        }

        public void LoadLevel()
        {
            if (!File.Exists(SavePath))
            {
                return;
            }
            string json = File.ReadAllText(SavePath);
            LevelData levelData = JsonUtility.FromJson<LevelData>(json);
            _tilemap.ClearAllTiles();
            var catchedTiles = CatcheTiles();
            foreach (TileData tileData in levelData.tiles)
            {
                GroundTile tile = catchedTiles[tileData.tileID];
                if (tile is null) continue;
                _tilemap.SetTile(new Vector3Int(tileData.x, tileData.y, 0), tile);
            }
        }
        public void InitSaveLoad(Tilemap tilemap, GroundTile[] tiles)
        {
            this._tilemap = tilemap;
            this._tiles = tiles;
        }
        private Dictionary<string, GroundTile> CatcheTiles()
        {
            var tileCache = new Dictionary<string, GroundTile>();
            foreach (GroundTile tile in _tiles) 
                tileCache.TryAdd(tile.tileID, tile);
            return tileCache;
        }
    }
}