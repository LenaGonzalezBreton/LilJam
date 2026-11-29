using System;
using Crafting;
using GridSystem;

namespace Player
{
    using UnityEngine;
    
    using UnityEngine;

    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private Transform holdPoint;
        [SerializeField] private GridManager gridManager;
        
        // Layers des murs, stations et objets qui empêchent un dépôt.
        [SerializeField] private LayerMask dropBlockingLayers;
        [SerializeField] private Transform cellHighlight;
        // Légèrement inférieur à 1 pour éviter de détecter un objet
        // qui touche uniquement le bord d'une case voisine.
        [SerializeField, Range(0.1f, 1f)]
        private float dropCheckSize = 0.9f;

        public CarryableItem HeldItem { get; private set; }

        public bool IsEmpty => HeldItem == null;

        private void LateUpdate()
        {
            UpdateCellHighlight();
        }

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
        
        public void Drop()
        {
            if (IsEmpty)
                return;

            if (gridManager == null)
            {
                Debug.LogWarning("Aucun GridManager configuré.", this);
                return;
            }

            PlayerControler pc = GetComponentInParent<PlayerControler>();

            if (pc == null)
            {
                Debug.LogWarning("PlayerControler introuvable.", this);
                return;
            }

            Vector2Int direction = pc.Orientation switch
            {
                PlayerControler.OrientationType.Top => Vector2Int.up,
                PlayerControler.OrientationType.Bottom => Vector2Int.down,
                PlayerControler.OrientationType.Left => Vector2Int.left,
                PlayerControler.OrientationType.Right => Vector2Int.right,
                _ => Vector2Int.zero
            };

            if (direction == Vector2Int.zero)
                return;

            Vector3 playerPosition = pc.transform.position + Vector3.up;

            Vector2Int playerCell =
                gridManager.WorldToGridPosition(playerPosition);
            
            Vector2Int targetCell = playerCell + direction;
            
            Vector3 cellCenter = gridManager.GridToWorld(targetCell);

            if (!IsDropCellFree(cellCenter))
                return;
            
            CarryableItem item = TakeItem();

            item.transform.SetParent(null);
            item.transform.position = gridManager.GridToWorld(targetCell);
            item.SetCarried(false);
        }

        private bool IsDropCellFree(Vector3 cellCenter)
        {
            float size = gridManager.CellSize * dropCheckSize;
            Vector2 boxSize = new Vector2(size, size);

            Collider2D obstacle = Physics2D.OverlapBox(
                cellCenter,
                boxSize,
                0f,
                dropBlockingLayers
            );

            return obstacle == null;
        }
        
        private void UpdateCellHighlight()
        {
            if (gridManager == null || cellHighlight == null)
                return;

            PlayerControler pc = GetComponentInParent<PlayerControler>();

            if (pc == null)
                return;

            Vector2Int direction = pc.Orientation switch
            {
                PlayerControler.OrientationType.Top => Vector2Int.up,
                PlayerControler.OrientationType.Bottom => Vector2Int.down,
                PlayerControler.OrientationType.Left => Vector2Int.left,
                PlayerControler.OrientationType.Right => Vector2Int.right,
                _ => Vector2Int.zero
            };

            Vector3 playerPosition = pc.transform.position + Vector3.up;

            Vector2Int playerCell =
                gridManager.WorldToGridPosition(playerPosition);

            Vector2Int targetCell = playerCell + direction;

            bool isValid = direction != Vector2Int.zero
                           && gridManager.IsInsideGrid(targetCell);

            cellHighlight.gameObject.SetActive(isValid);

            if (!isValid)
                return;

            cellHighlight.position = gridManager.GridToWorld(targetCell);

            cellHighlight.localScale = new Vector3(
                gridManager.CellSize,
                gridManager.CellSize,
                1f
            );
        }
    }
}