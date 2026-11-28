using Player;
using UnityEngine;

namespace Stations
{
    public class SawingStation : MonoBehaviour, IInteractable
    {
        public void Interact(PlayerInventory player)
        {
            Debug.Log("Interact with Station");
            GetComponent<SpriteRenderer>().color = GetRandomColor();
        }

        private Color GetRandomColor()
        {
            Color randomColor;
            ColorUtility.TryParseHtmlString("#" + Random.Range(0, 255), out randomColor);
            return randomColor;
        }
    }
}