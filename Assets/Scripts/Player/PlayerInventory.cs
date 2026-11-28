namespace Player
{
    using UnityEngine;

    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private Transform holdPoint;

        public GameObject HeldItem { get; private set; }

        public bool IsEmpty => HeldItem == null;

        public void SetItem(GameObject item)
        {
            HeldItem = item;

            item.transform.SetParent(holdPoint);
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;
        }

        public GameObject TakeItem()
        {
            GameObject item = HeldItem;
            HeldItem = null;

            return item;
        }
    }
}