using System.Collections.Generic;
using BaseScripts;
using PathFinding.Nodes;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace LevelEditor
{
    // Generated using AI, made own adjustments
    // Used Prompt: "Generate node generator for my game project, it uses tilemap. It will need to generate 2 grid maps
    // , to determine which grid is which there will be 2 parent object, they are divided by Y axis
    // (a.k.a negative X axis left grid, positive Y axis right grid)"
    public class NodeGenerator : MonoBehaviour
    {
        [SerializeField] private Tilemap tilemap;
        [SerializeField] private GameObject nodePrefab;
        [Header("Grid objects")] 
        [SerializeField] private Transform leftGrid;
        [SerializeField] private Transform rightGrid;
        [Header("Settings")] 
        [SerializeField] private float nodeHeightOffset = 0.55f;
        [SerializeField] private float walkConnectDistance = 1.5f;
        [SerializeField] private float jumpConnectDistance = 5f;
        private const float CenterX = 0f;
        private readonly List<Node> _leftNodes = new();
        private readonly List<Node> _rightNodes = new();
        
        public List<Node> GetNodes(Side side) => side == Side.Left ? _leftNodes : _rightNodes;
        
        public void GenerateNodes()
        {
            ClearExistingNodes();
            ScanAndCreateNodes();
            ConnectNeighboursByProximity();
        }

        private void ClearExistingNodes()
        {
            ClearList(_leftNodes, leftGrid);
            ClearList(_rightNodes, rightGrid);
        }
        private void ClearList(List<Node> nodes, Transform parent)
        {
            foreach (var n in nodes) 
                if (n != null) 
                    Destroy(n.gameObject);
            nodes.Clear();
        }
        private void ScanAndCreateNodes()
        {
            BoundsInt bounds = tilemap.cellBounds;
            for (int x = bounds.xMin; x < bounds.xMax; x++)
            {
                for (int y = bounds.yMin; y < bounds.yMax; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    if (!tilemap.HasTile(pos)) continue;
                    Vector3Int above = new Vector3Int(x, y + 1, 0);
                    if (tilemap.HasTile(above)) continue;
                    if (IsColumnTop(x, y)) continue;
                    Vector3 worldPos = tilemap.GetCellCenterWorld(pos);
                    worldPos.y += nodeHeightOffset;
                    bool isLeftSide = worldPos.x < CenterX;
                    bool isJumpNode = IsRealPlatformEdge(x, y);
                    var parent = isLeftSide ? leftGrid : rightGrid;
                    var list = isLeftSide ? _leftNodes : _rightNodes;
                    GameObject obj = Instantiate(nodePrefab, worldPos, Quaternion.identity, parent);
                    Node node = obj.GetComponent<Node>();
                    node.NodeType = isJumpNode ? NodeType.Jump : NodeType.Walk;
                    list.Add(node);
                }
            }
        }
        private bool IsRealPlatformEdge(int x, int y)
        {
            return IsGapWithDrop(x - 1, y) || IsGapWithDrop(x + 1, y);
        }
        private bool IsGapWithDrop(int checkX, int checkY)
        {
            bool noTileBeside = !tilemap.HasTile(new Vector3Int(checkX, checkY, 0));
            bool noTileBelow  = !tilemap.HasTile(new Vector3Int(checkX, checkY - 1, 0));
            bool neighbourHasWallAbove = tilemap.HasTile(new Vector3Int(checkX, checkY + 1, 0));
            return noTileBeside && noTileBelow && !neighbourHasWallAbove;
        }
        private void ConnectNeighboursByProximity()
        {
            ConnectList(_leftNodes);
            ConnectList(_rightNodes);
        }

        private void ConnectList(List<Node> nodes)
        {
            foreach (Node a in nodes)
            {
                a.Neighbours.Clear();
                foreach (Node b in nodes)
                {
                    if (a == b) continue;
                    float dist = Vector2.Distance(a.transform.position, b.transform.position);
                    float threshold = (a.NodeType == NodeType.Jump || b.NodeType == NodeType.Jump)
                        ? jumpConnectDistance
                        : walkConnectDistance;

                    if (dist <= threshold)
                        a.Neighbours.Add(b);
                }
            }
        }
        private bool IsColumnTop(int x, int y)
        {
            bool noLeft  = !tilemap.HasTile(new Vector3Int(x - 1, y, 0));
            bool noRight = !tilemap.HasTile(new Vector3Int(x + 1, y, 0));
            bool hasBelow = tilemap.HasTile(new Vector3Int(x, y - 1, 0));
            return noLeft && noRight && hasBelow;
        }
        public void Regenerate() => GenerateNodes();
    }
}