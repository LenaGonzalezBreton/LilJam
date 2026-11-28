using UnityEngine;

namespace GridSystem
{
    public abstract class GridObject : MonoBehaviour
    {
        [SerializeField] private Vector2Int gridPosition;
        [SerializeField] private bool blocksMovement = true;

        public Vector2Int GridPosition => gridPosition;
        public bool BlocksMovement => blocksMovement;

        public virtual void Initialize(GridManager grid)
        {
            GridCell cell = grid.GetCell(gridPosition);

            if (cell == null)
            {
                Debug.LogError($"{name} est en dehors de la grille.", this);
                return;
            }

            if (cell.Occupant != null)
            {
                Debug.LogError($"La case {gridPosition} est déjà occupée.", this);
                return;
            }

            cell.Occupant = this;

            if (blocksMovement)
                cell.IsWalkable = false;

            transform.position = grid.GridToWorld(gridPosition);
        }

        public abstract void Interact(PlayerController player);
    }
}