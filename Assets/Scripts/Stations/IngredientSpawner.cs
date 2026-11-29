using Crafting;
using Player;
using UnityEngine;

namespace Stations
{
    public class IngredientSpawner : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemData Ingredient;
        [SerializeField] private CarryableItem ItemPrefab;
        
        [Header("Audio")]
        [SerializeField] private StationAudio stationAudio;

        public void Start()
        {
            stationAudio = GetComponent<StationAudio>();
        }
        
        public void Interact(PlayerInventory player)
        {
            if (!player.IsEmpty)
                return;

            if (Ingredient == null || ItemPrefab == null)
                return;

            CarryableItem item = Instantiate(ItemPrefab);
            item.SetData(Ingredient);

            player.PickUp(item);
            if (stationAudio)
                stationAudio.PlayDeposit();
        }
    }
}