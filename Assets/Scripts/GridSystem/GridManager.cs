using UnityEngine;

namespace GridSystem
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField] private int width = 15;
        [SerializeField] private int height = 7;
        [SerializeField] private float cellSize = 1f;
        
        [SerializeField] private Vector2 origin = Vector2.zero;
        public float CellSize => cellSize;
        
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
            return new Vector3(
                origin.x + (position.x + 0.5f) * cellSize,
                origin.y + (position.y + 0.5f) * cellSize,
                0f
            );
        }

        public Vector2Int WorldToGridPosition(Vector3 worldPosition)
        {
            int x = Mathf.FloorToInt((worldPosition.x - origin.x) / cellSize);
            int y = Mathf.FloorToInt((worldPosition.y - origin.y) / cellSize);

            return new Vector2Int(x, y);
        }
    }
}