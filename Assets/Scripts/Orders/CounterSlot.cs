using UnityEngine;
using System;
using Crafting;

public class CounterSlot : MonoBehaviour
{
    [SerializeField] private NPCOrder currentOrder;
    [SerializeField] private ItemData depositedItem;
    public event Action<NPCOrder> OrderCompleted;
    public ParticleSystem successParticles;
    
    public void CheckItem(CarryableItem item)
    {
        successParticles.Play();
        if (item == null)
            return;

        if (TryDeposit(item.Data))
            Destroy(item.gameObject);
    }
    
    public void SetCurrentOrder(NPCOrder order)
    {
        currentOrder = order;
    }
    public bool TryDeposit(ItemData item)
    {
        if (item == null || currentOrder == null || item != currentOrder.RequestedItem)
            return false;
        depositedItem = item;
        CheckDelivery();
        return true;
    }

    private void CheckDelivery()
    {
        NPCOrder completedOrder = currentOrder;
        
        depositedItem = null;
        currentOrder = null;
        Debug.Log("Order completed");
        successParticles.Play();
        
        OrderCompleted?.Invoke(completedOrder);
    }

    public ItemData TakeItem()
    {
        ItemData item = depositedItem;
        depositedItem = null;
        return item;
    }
}
