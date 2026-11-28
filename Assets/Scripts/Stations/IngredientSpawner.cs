using Crafting;
using Player;
using UnityEngine;

namespace Stations
{
    public class IngredientSpawner : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemData Ingredient;
        [SerializeField] private CarryableItem ItemPrefab;

        public void Interact(PlayerInventory player)
        {
            if (!player.IsEmpty)
            {
                Debug.Log("Le joueur porte déjà un objet.");
                return;
            }

            if (Ingredient == null || ItemPrefab == null)
            {
                Debug.LogWarning(
                    "L'ingrédient ou le prefab n'est pas configuré.",
                    this
                );
                return;
            }

            CarryableItem item = Instantiate(ItemPrefab);
            item.SetData(Ingredient);

            player.PickUp(item);

            Debug.Log($"{player.name} récupère : {Ingredient.displayName}");
        }
    }
}