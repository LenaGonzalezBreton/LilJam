using Crafting;
using GridSystem;
using UnityEngine;

namespace Player
{
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private Transform holdPoint;
        [SerializeField] private GridManager gridManager;
        [SerializeField] private CounterSlot counterSlot;
        [SerializeField] private Vector2Int deliveryCell;
        public CarryableItem HeldItem { get; private set; }

        public bool IsEmpty => HeldItem == null;


        public void PickUp(CarryableItem item)
        {
            if (!IsEmpty || item == null)
                return;

            HeldItem = item;

            item.SetCarried(true);
            item.transform.SetParent(holdPoint);
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;
        }

        public CarryableItem TakeItem()
        {
            if (IsEmpty)
                return null;

            CarryableItem item = HeldItem;
            HeldItem = null;

            return item;
        }
        
        private GridCell GetPlayerCell()
        {
            Vector2Int position = gridManager.WorldToGridPosition(transform.position);
            return gridManager.GetCell(position);
        }

        private GridCell GetAdjacentCell(out Vector2Int cellPosition)
        {
            cellPosition = default;
            PlayerControler player = GetComponentInParent<PlayerControler>();
            if (player == null || gridManager == null)
                return null;

            Vector2Int direction = player.Orientation switch
            {
                PlayerControler.OrientationType.Top => Vector2Int.up,
                PlayerControler.OrientationType.Bottom => Vector2Int.down,
                PlayerControler.OrientationType.Left => Vector2Int.left,
                PlayerControler.OrientationType.Right => Vector2Int.right,
                _ => Vector2Int.zero
            };

            if (direction == Vector2Int.zero)
                return null;

            Vector2Int playerCell = gridManager.WorldToGridPosition(player.transform.position);
            cellPosition = playerCell + direction;
            return gridManager.GetCell(cellPosition);
        }

        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying)
                return;

            GridCell cell = GetAdjacentCell(out Vector2Int cellPosition);
            if (cell == null)
                return;

            Gizmos.color = cell.Occupant == null ? Color.green : Color.red;
            Gizmos.DrawWireCube(gridManager.GridToWorld(cellPosition), gridManager.CellDimensions);
        }

        public void Drop()
        {
            if (IsEmpty)
                return;
            
            Debug.Log("Is empty");

            GridCell cell = GetAdjacentCell(out Vector2Int cellPosition);
            if (cell == null || cell.Occupant != null) 
                return;

            CarryableItem item = TakeItem();

            item.transform.SetParent(null);
            item.transform.position = gridManager.GridToWorld(cellPosition);
            item.SetCarried(false);
            
            if (counterSlot != null && cellPosition == deliveryCell)
                counterSlot.CheckItem(item);
        }
    }
}
