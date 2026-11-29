using UnityEngine;
using System;
using Crafting;
using GridSystem;
using Stations;

public class CounterSlot : MonoBehaviour
{
    [SerializeField] private NPCOrder currentOrder;
    [SerializeField] private ItemData depositedItem;
    
    public event Action<NPCOrder> OrderCompleted;
    public ParticleSystem successParticles;
    [SerializeField] private Vector2Int rewardCell;
    [SerializeField] private GridManager gridManager;
    [SerializeField] private CarryableItem rewardPrefab;


    [Header("Audio")]
    [SerializeField] private StationAudio successStationAudio;
    [SerializeField] private StationAudio failStationAudio;
    
    public void CheckItem(CarryableItem item)
    {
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
        {
            if(failStationAudio)
                failStationAudio.PlayDeposit();
            return false;
        }
        depositedItem = item;
        CheckDelivery();
        return true;
    }

    private void CheckDelivery()
    {
        NPCOrder completedOrder = currentOrder;
        
        depositedItem = null;
        currentOrder = null;
        if (completedOrder.RewardItem && gridManager != null && rewardPrefab != null
            && gridManager.IsInsideGrid(rewardCell))
        {
            Vector3 position = gridManager.GridToWorld(rewardCell);
            CarryableItem reward = Instantiate(rewardPrefab, position, Quaternion.identity);
            reward.SetData(completedOrder.RewardItem);
            reward.SetCarried(false);
        }

        successParticles.Play();
        if (successStationAudio)
            successStationAudio.PlayDeposit();
        
        OrderCompleted?.Invoke(completedOrder);
    }

    public ItemData TakeItem()
    {
        ItemData item = depositedItem;
        depositedItem = null;
        return item;
    }
}
