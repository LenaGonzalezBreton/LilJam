using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class OrderManager : MonoBehaviour
{
    [SerializeField]
    private CounterSlot counterSlot;
    [SerializeField]
    private List<NPCOrder> orders = new List<NPCOrder>();

    private int currentIndex = 0;
    private NPCOrder activeOrder;

    public Image CreditsImage;
    [SerializeField, Min(0f)] private float creditsFadeDuration = 2f;

    private void OnEnable()
    {
        if (counterSlot != null)
            counterSlot.OrderCompleted += HandleOrderCompleted; // Ecoute des evenements du comptoir
    }

    private void OnDisable()
    {
        if (counterSlot != null)
            counterSlot.OrderCompleted -= HandleOrderCompleted;
    }

    private void Start() // Désactive tous les PNJ et affiche le premier
    {
        if (CreditsImage != null)
            CreditsImage.enabled = false;

        foreach (NPCOrder order in orders)
        {
            if (order == null)
                continue;

            NPCMovement movement = order.GetComponent<NPCMovement>();
            if (movement != null)
                movement.StopMoving();

            order.gameObject.SetActive(false);
        }

        ShowNextOrder();
    }

    private void ShowNextOrder() // Méthode qui affiche le prochain pnj et lui donne l'ordre d'avancer
    {
        if (currentIndex >= orders.Count)
        {
            if (counterSlot != null)
                counterSlot.SetCurrentOrder(null);

            if (CreditsImage != null)
            {
                CreditsImage.enabled = true;
                CreditsImage.canvasRenderer.SetAlpha(0f);
                CreditsImage.CrossFadeAlpha(1f, creditsFadeDuration, true);
            }

            return;
        }

        activeOrder = orders[currentIndex];
        activeOrder.gameObject.SetActive(true);

        NPCMovement movement = activeOrder.GetComponent<NPCMovement>();
        if (movement != null)
            movement.StartMoving();

        if (counterSlot != null)
            counterSlot.SetCurrentOrder(activeOrder);

        string itemName = activeOrder.RequestedItem != null ? activeOrder.RequestedItem.displayName : "Aucun item";
        Debug.Log("Nouvelle commande : " + itemName);
    }

    private void HandleOrderCompleted(NPCOrder completedOrder) // Gestion de la complétion de la commande
    {
        Debug.Log("OrderManager received event");
        if (completedOrder != activeOrder)
        {
            Debug.LogWarning("Completed order is not the active order");
            return;
        }

        NPCMovement movement = completedOrder.GetComponent<NPCMovement>();
        if (movement != null)
            movement.StopMoving();

        completedOrder.gameObject.SetActive(false);
        activeOrder = null;
        currentIndex++;
        ShowNextOrder();
    }
}
