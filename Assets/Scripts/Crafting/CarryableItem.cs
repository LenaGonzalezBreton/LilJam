using Player;
using UnityEngine;

namespace Crafting
{
    using UnityEngine;

    using UnityEngine;

    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class CarryableItem : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemData itemData;

        private Collider2D itemCollider;
        private SpriteRenderer spriteRenderer;

        public ItemData Data => itemData;

        private void Awake()
        {
            itemCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (itemData != null)
                spriteRenderer.sprite = itemData.sprite;
        }
        
        public void Interact(PlayerInventory player)
        {
            if (!player.IsEmpty)
                return;

            player.PickUp(this);
        }

        public void SetCarried(bool isCarried)
        {
            itemCollider.enabled = !isCarried;
        }
        
        public void SetData(ItemData data)
        {
            itemData = data;

            // Récupère le composant si nécessaire, par exemple juste après Instantiate.
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

            spriteRenderer.sprite = data != null ? data.sprite : null;
        }
    }
}