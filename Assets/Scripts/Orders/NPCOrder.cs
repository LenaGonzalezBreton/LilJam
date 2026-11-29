using UnityEngine;

public class NPCOrder : MonoBehaviour
{
    [SerializeField] private ItemData requestedItem;
    public ItemData RequestedItem => requestedItem;
}
