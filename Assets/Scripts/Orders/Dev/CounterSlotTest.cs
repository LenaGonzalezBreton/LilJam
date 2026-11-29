using UnityEngine;

public class CounterSlotTest : MonoBehaviour
{
   public CounterSlot counterSlot;
   public ItemData testItem;

   [ContextMenu("Deposit Item")]
   public void DepositItem()
   {
      bool deposited = counterSlot.TryDeposit(testItem);
      Debug.Log("Item deposé : " + deposited);
   }

   [ContextMenu("Take Item")]
   public void TakeItem()
   {
      ItemData item = counterSlot.TakeItem();
      if (item != null)
         Debug.Log("Item récupéré : " + item.displayName);
      else
         Debug.Log("Counter slot vide");
   }
}
