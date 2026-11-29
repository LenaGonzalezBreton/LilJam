using UnityEngine;
using UnityEngine.Tilemaps;

namespace GridSystem
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField] private int width = 19;
        [SerializeField] private int height = 18;
        [SerializeField] private float cellSize = 1f;
        
        [SerializeField] private Vector2 origin = Vector2.zero;
        [SerializeField] private Tilemap floorTilemap;
        [SerializeField] private Vector3Int firstCell =  new Vector3Int(-9, -10, 0);

        public Vector2 CellDimensions => floorTilemap != null
            ? (Vector2)floorTilemap.cellSize
            : Vector2.one * cellSize;

        public float CellSize => CellDimensions.x;
        
        private GridCell[,] cells;
        
        private void Start()
        {
            cells = new GridCell[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    cells[x, y] = new GridCell();
                }
            }
        }
        
        public bool IsInsideGrid(Vector2Int position)
        {
            bool isInsideWidth = position.x >= 0 && position.x < width;
            bool isInsideHeight = position.y >= 0 && position.y < height;
            return isInsideWidth && isInsideHeight;
        }

        public GridCell GetCell(Vector2Int position)
        {
            if (!IsInsideGrid(position))
                return null;

            return cells[position.x, position.y];
        }

        public bool CanMoveTo(Vector2Int position)
        {
            GridCell cell = GetCell(position);

            return cell != null && cell.IsWalkable;
        }

        public Vector3 GridToWorld(Vector2Int position)
        {
            if (floorTilemap != null)
            {
                Vector3Int tileCell = firstCell + new Vector3Int(position.x, position.y, 0);
                return floorTilemap.GetCellCenterWorld(tileCell);
            }

            return new Vector3(
                origin.x + (position.x + 0.5f) * cellSize,
                origin.y + (position.y + 0.5f) * cellSize,
                0f
            );
        }

        public Vector2Int WorldToGridPosition(Vector3 worldPosition)
        {
            if (floorTilemap != null)
            {
                Vector3Int tileCell = floorTilemap.WorldToCell(worldPosition) - firstCell;
                return new Vector2Int(tileCell.x, tileCell.y);
            }

            int x = Mathf.FloorToInt((worldPosition.x - origin.x) / cellSize);
            int y = Mathf.FloorToInt((worldPosition.y - origin.y) / cellSize);

            return new Vector2Int(x, y);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Vector3 size = CellDimensions;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3 center = GridToWorld(new Vector2Int(x, y));
                    Gizmos.DrawWireCube(center, size);
                }
            }
        }
    }
}
