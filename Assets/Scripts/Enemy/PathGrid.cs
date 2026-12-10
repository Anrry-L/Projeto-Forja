using UnityEngine;

public class PathGrid : MonoBehaviour
{
    [SerializeField] private Vector2Int origin = new Vector2Int(-23, -13);
    [SerializeField] private Vector2Int size = new Vector2Int(43, 29);
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Vector2 checkSize = new Vector2(0.9f, 0.9f);

    private bool[,] walkable;

    private void Awake()
    {
        BuildGrid();
    }

    private void BuildGrid()
    {
        walkable = new bool[size.x, size.y];

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector2 center = CellToWorld(x, y);
                Collider2D wall = Physics2D.OverlapBox(center, checkSize, 0f, wallLayer);
                walkable[x, y] = wall == null;
            }
        }
    }

    private Vector2 CellToWorld(int x, int y)
    {
        return new Vector2(origin.x + x + 0.5f, origin.y + y + 0.5f);
    }

    private void OnDrawGizmos()
    {
        if (walkable == null)
        {
            return;
        }

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Gizmos.color = walkable[x, y] ? Color.green : Color.red;
                Gizmos.DrawWireCube(CellToWorld(x, y), Vector3.one * 0.9f);
            }
        }
    }
}