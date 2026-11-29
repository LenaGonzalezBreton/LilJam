using UnityEngine;
using System;
using Crafting;

public class CounterSlot : MonoBehaviour
{
    [SerializeField] private NPCOrder currentOrder;
    [SerializeField] private ItemData depositedItem;
    public event Action<NPCOrder> OrderCompleted;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        CarryableItem item = other.GetComponentInParent<CarryableItem>();
        if (item == null)
            return;

        TryDeposit(item.Data);
    }
    
    public void SetCurrentOrder(NPCOrder order)
    {
        currentOrder = order;
    }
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
        NPCOrder completedOrder = currentOrder;
        
        depositedItem = null;
        currentOrder = null;
        Debug.Log("Order completed");
        
        OrderCompleted?.Invoke(completedOrder);
    }

    public ItemData TakeItem()
    {
        ItemData item = depositedItem;
        depositedItem = null;
        return item;
    }
}
