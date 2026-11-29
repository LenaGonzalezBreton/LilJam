using Crafting;
using Player;
using UnityEngine;

namespace Stations
{
    public class Trashcan : MonoBehaviour, IInteractable
    {
        public void Interact(PlayerInventory player)
        {
            if (player.IsEmpty)
                return;

            CarryableItem item = player.TakeItem();
            Destroy(item.gameObject);
        }
    }
}
