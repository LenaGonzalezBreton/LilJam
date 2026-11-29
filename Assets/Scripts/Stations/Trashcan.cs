using Crafting;
using Player;
using UnityEngine;

namespace Stations
{
    public class Trashcan : MonoBehaviour, IInteractable
    {
        [Header("Audio")]
        [SerializeField] private StationAudio stationAudio;

        public ItemData exception;
        
        public void Start()
        {
            stationAudio = GetComponent<StationAudio>();
        }
        
        public void Interact(PlayerInventory player)
        {
            if (player.IsEmpty)
                return;
            
            if (player.HeldItem.Data == exception)
                return;

            CarryableItem item = player.TakeItem();
            
            Destroy(item.gameObject);
            if (stationAudio) stationAudio.PlayDeposit();
        }
    }
}
