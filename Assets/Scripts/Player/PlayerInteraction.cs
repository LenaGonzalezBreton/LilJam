using UnityEngine;

namespace Player
{
    using UnityEngine;

    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private float interactionRadius = .8f;
        [SerializeField] private LayerMask interactableLayer;
        [SerializeField] private float yOffset = 1f;

        public void TryInteract()
        {
            Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(
                GetPositionWithOffset(),
                interactionRadius,
                interactableLayer
            );
            
            IInteractable closest = null;
            float closestDistance = float.MaxValue;

            foreach (Collider2D nearbyCollider in nearbyColliders)
            {
                IInteractable interactable =
                    nearbyCollider.GetComponentInParent<IInteractable>();

                if (interactable == null)
                    continue;

                Vector2 closestPoint = nearbyCollider.ClosestPoint(GetPositionWithOffset());
                float distance = Vector2.Distance(GetPositionWithOffset(), closestPoint);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = interactable;
                }
            }

            if (closest != null)
            {
                closest.Interact(inventory);
                return;
            }

            if (!inventory.IsEmpty)
            {
                inventory.Drop();
                return;
            }
        }

        private Vector3 GetPositionWithOffset()
        {
            return transform.position + new Vector3(0, yOffset, 0);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(GetPositionWithOffset(), interactionRadius);
        }
    }
}