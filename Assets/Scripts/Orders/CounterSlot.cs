using UnityEngine;

public class CounterSlot : MonoBehaviour
{
    [SerializeField] private NPCOrder currentOrder;
    [SerializeField] private ItemData depositedItem;

    public bool TryDeposit(ItemData item)
    {
        if (item == null || depositedItem !=null || currentOrder == null)
            return false;
        depositedItem = item;
        CheckDelivery();
        return true;
    }

    private void CheckDelivery()
    {
        if (depositedItem != currentOrder.RequestedItem)
            return;
        depositedItem = null;
        currentOrder = null;
        Debug.Log("Order completed");
    }

    public ItemData TakeItem()
    {
        ItemData item = depositedItem;
        depositedItem = null;
        return item;
    }
}
