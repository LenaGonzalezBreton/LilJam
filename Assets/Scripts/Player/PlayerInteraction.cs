using UnityEngine;

namespace Player
{
    using UnityEngine;

    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private float interactionRadius = .8f;
        [SerializeField] private LayerMask interactableLayer;

        public void TryInteract()
        {
            Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(
                transform.position,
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

                Vector2 closestPoint = nearbyCollider.ClosestPoint(transform.position);
                float distance = Vector2.Distance(transform.position, closestPoint);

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

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }
    }
}