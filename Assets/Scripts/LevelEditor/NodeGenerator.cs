using System.Collections;
using System.Collections.Generic;
using BaseScripts;
using PathFinding.Nodes;
using UnityEngine;
using UnityEngine.Rendering;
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
        // Default values
        [SerializeField] private float nodeHeightOffset = 0.6f;
        [SerializeField] private float walkConnectDistance = 1.8f;
        [SerializeField] private float jumpConnectDistance = 5f;
        [SerializeField] private int maxWalkGapHeight = 4;
        private const float CenterX = 0f;
        private readonly List<Node> _leftNodes = new();
        private readonly List<Node> _rightNodes = new();
        public void GenerateNodes()
        {
            ClearExistingNodes();
            StartCoroutine(StartCreatingNodes());
        }

        private void ClearExistingNodes()
        {
            ClearList(_leftNodes, leftGrid);
            ClearList(_rightNodes, rightGrid);
        }

        private void ClearList(List<Node> nodes, Transform parent)
        {
            foreach (var node in nodes)
                if (node)
                    Destroy(node.gameObject);
            nodes.Clear();
        }
        private void CreateNodes()
        {
            BoundsInt bounds = tilemap.cellBounds;
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                for (int x = bounds.xMin; x < bounds.xMax; x++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    Vector3Int above = new Vector3Int(x, y + 1, 0);
                    if (!tilemap.HasTile(pos)) continue; // No tile here
                    if (tilemap.HasTile(above)) continue; // Not a surface 
                    Vector3 worldPos = tilemap.GetCellCenterWorld(pos);
                    worldPos.y += nodeHeightOffset;
                    bool isLeftSide = worldPos.x < CenterX;
                    bool isJumpNode = IsJumpNodeAt(x, y);
                    var parent = isLeftSide ? leftGrid : rightGrid;
                    var list = isLeftSide ? _leftNodes : _rightNodes;
                    GameObject obj = Instantiate(nodePrefab, worldPos, Quaternion.identity, parent);
                    Node node = obj.GetComponent<Node>();
                    node.NodeType = isJumpNode ? NodeType.Jump : NodeType.Walk;
                    list.Add(node);
                }
            }
        }
        private bool IsJumpNodeAt(int x, int y)
        {
            if(IsAWall(x, y + 1, -1) || IsAWall(x, y + 1, 1))
                return true;
            return IsFloatingTile(x, y + 1, -1) || IsFloatingTile(x, y + 1, 1);
        }
        private bool IsAWall(int checkX, int checkY, int offset)
        {
            int gap = GetGapHeight(checkX+offset, checkY);
            return tilemap.HasTile(new Vector3Int(checkX, checkY,0)) && gap > maxWalkGapHeight;
        }
        private bool IsFloatingTile(int checkX, int checkY, int offset)
        {
            int offsetgap = GetGapHeight(checkX+offset, checkY);
            int aboveGap = GetGapHeight(checkX, checkY);
            return offsetgap <= maxWalkGapHeight &&  aboveGap > maxWalkGapHeight;
        }
        private int GetGapHeight(int x, int startY)
        {
            int depth = 0;
            for (int i = 1; i < 10; i++)
            {
                if (tilemap.HasTile(new Vector3Int(x, startY + i, 0)))
                    return depth;
                depth++;
            }
            return 10;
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
                    bool isJumpConnection = IsNodeTypeNode(a, NodeType.Jump) || IsNodeTypeNode(b, NodeType.Jump);
                    float maxDist = isJumpConnection 
                        ? jumpConnectDistance : walkConnectDistance;
                    if (dist > maxDist) continue;
                    if (HasLineOfSight(a.transform.position, b.transform.position,isJumpConnection))
                    {
                        a.Neighbours.Add(b);
                    }
                }
            }
        }

        /// <summary>
        /// Checks if node has line of sight
        /// </summary>
        /// <param name="start">staring node position</param>
        /// <param name="end">node to check postion</param>
        /// <param name="isJumpConnection"></param>
        /// <returns>if node has line of sight</returns>
        private bool HasLineOfSight(Vector3 start, Vector3 end, bool isJumpConnection)
        {
            if (isJumpConnection)
                return HasJumpLineOfSight(start, end);
            Vector2 direction = end - start;
            float distance = direction.magnitude;
            var dirNormalized = direction.normalized;
            RaycastHit2D hit = Physics2D.Raycast(start,  dirNormalized, distance, LayerMask.GetMask("Ground"));
            return !hit;
        }
        private bool HasJumpLineOfSight(Vector3 start, Vector3 end)
        {
            Vector3 midPoint = new Vector3(start.x, end.y, 0);
            Vector2 upDir = midPoint - start;
            RaycastHit2D hitUp = Physics2D.Raycast(start, upDir.normalized, upDir.magnitude, LayerMask.GetMask("Ground"));
            if (hitUp) return false;
            Vector2 acrossDir = (end - midPoint);
            RaycastHit2D hitAcross = Physics2D.Raycast(midPoint, acrossDir.normalized, acrossDir.magnitude, LayerMask.GetMask("Ground"));
            return !hitAcross;
        }
        private bool IsNodeTypeNode(Node node, NodeType type)
        {
            return node.NodeType == type;
        }
        private IEnumerator StartCreatingNodes()
        {
            yield return new WaitForFixedUpdate();
            CreateNodes();
            ConnectNeighboursByProximity();
        }
    }
}