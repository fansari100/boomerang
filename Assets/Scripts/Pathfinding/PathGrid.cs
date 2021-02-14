using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PathGrid : MonoBehaviour
{
    [SerializeField] private Tilemap ColliderMap;
    [SerializeField] private int Width;
    [SerializeField] private int Height;
    [SerializeField] public float Size;
    private PathNode[,] Cells {get; set;}

    private void Awake()
    {
        InitializeNodes();
        PathFinder.Nodes = this;
    }

    private void InitializeNodes()
    {
        Cells = new PathNode[Width, Height];
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                bool isValid = ColliderMap.GetColliderType(new Vector3Int(x, y, 0)) == Tile.ColliderType.None ? true : false;
                Cells[x, y] = new PathNode(x, y, isValid, Size);
            }
        }
    }

    public void Reset()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                PathNode node = Cells[x, y];
                node.g = int.MaxValue;
                node.Previous = null;
            }
        }
    }

    public List<PathNode> GetNeighbors(PathNode node)
    {
        List<PathNode> neighbors = new List<PathNode>();
        for (int xOffset = -1; xOffset <= 1; xOffset++)
        {
            for (int yOffset = -1; yOffset <= 1; yOffset++)
            {
                if (Mathf.Abs(xOffset + yOffset) == 1)
                {
                    int x = node.Index.x + xOffset;
                    int y = node.Index.y + yOffset;
                    if (IsValidIndex(x, y))
                    {
                        neighbors.Add(Cells[x, y]);
                    }
                }
            }
        }
        return neighbors;
    }

    public PathNode this[int x, int y]
    {
        get
        {
            return IsValidIndex(x, y) ? Cells[x, y] : null;
        }
        set
        {
            if (IsValidIndex(x, y))
            {
                Cells[x, y] = value;
            }
        }
    }

    public PathNode this[Vector3 position]
    {
        get
        {
            (int x, int y) = GetIndex(position);
            return IsValidIndex(x, y) ? Cells[x, y] : null;
        }
        set
        {
            (int x, int y) = GetIndex(position);
            if (IsValidIndex(x, y))
            {
                Cells[x, y] = value;
            }
        }
    }

    private (int x, int y) GetIndex(Vector3 position)
    {
        int x = Mathf.FloorToInt(position.x / Size);
        int y = Mathf.FloorToInt(position.y / Size);
        return (x, y);
    }

    private bool IsValidIndex(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }
}
