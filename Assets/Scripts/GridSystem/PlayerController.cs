using UnityEngine;
using UnityEngine.InputSystem;

namespace GridSystem
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private GridManager grid;
        [SerializeField] private Vector2Int startPosition;

        private Vector2Int gridPosition;
        private Vector2Int facingDirection = Vector2Int.down;

        private void Start()
        {
            gridPosition = startPosition;
            transform.position = grid.GridToWorld(gridPosition);
        }
        
        private void Update()
        {
            var keyboard = Keyboard.current;

            if (keyboard == null)
                return;

            if (keyboard.upArrowKey.wasPressedThisFrame)
                TryMove(Vector2Int.up);
            else if (keyboard.downArrowKey.wasPressedThisFrame)
                TryMove(Vector2Int.down);
            else if (keyboard.leftArrowKey.wasPressedThisFrame)
                TryMove(Vector2Int.left);
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
                TryMove(Vector2Int.right);

            if (keyboard.spaceKey.wasPressedThisFrame)
                Interact();
        }

        public void TryMove(Vector2Int direction)
        {
            facingDirection = direction;

            Vector2Int targetPosition = gridPosition + direction;

            if (!grid.CanMoveTo(targetPosition))
                return;

            gridPosition = targetPosition;
            transform.position = grid.GridToWorld(gridPosition);
        }

        public void Interact()
        {
            Vector2Int targetPosition = gridPosition + facingDirection;
            GridCell targetCell = grid.GetCell(targetPosition);

            targetCell?.Occupant?.Interact(this);
        }
    }
}