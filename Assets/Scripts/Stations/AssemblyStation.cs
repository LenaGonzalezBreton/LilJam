using System.Collections;
using System.Collections.Generic;
using Crafting;
using Player;
using UnityEngine;

namespace Stations
{
    public class AssemblyStation : MonoBehaviour, IInteractable
    {
        [Header("Configuration")]
        [SerializeField] private RecipeBook recipeBook;
        [SerializeField] private CarryableItem itemPrefab;
        [SerializeField] private float craftingTime = 3f;

        [Header("Emplacements des ingrédients")]
        [SerializeField] private Transform slotPointP1;
        [SerializeField] private Transform slotPointP2;

        [Header("Points de sortie")]
        [SerializeField] private Transform outputPointP1;
        [SerializeField] private Transform outputPointP2;

        [Header("Audio")]
        [SerializeField] private StationAudio stationAudio;

        private CarryableItem slotP1;
        private CarryableItem slotP2;
        private int lastDepositorPlayerId;
        private bool isCrafting;

        public void Interact(PlayerInventory player)
        {
            if (isCrafting)
            {
                Debug.Log($"{name} est en cours d'assemblage.");
                return;
            }

            if (!TryGetPlayerId(player, out int playerId))
            {
                return;
            }

            if (!player.IsEmpty)
            {
                DepositItem(player, playerId);
                return;
            }

            TakeItem(player, playerId);
        }

        private bool TryGetPlayerId(PlayerInventory player, out int playerId)
        {
            playerId = 0;

            if (player == null)
            {
                return false;
            }

            PlayerControler controller = player.GetComponentInParent<PlayerControler>();

            if (controller == null)
            {
                Debug.LogWarning("Aucun PlayerControler trouvé sur le joueur.", player);
                return false;
            }

            if (controller.PlayerId != 1 && controller.PlayerId != 2)
            {
                Debug.LogWarning(
                    $"PlayerId non supporté ({controller.PlayerId}) sur {controller.name}.",
                    controller
                );
                return false;
            }

            playerId = controller.PlayerId;
            return true;
        }

        private void DepositItem(PlayerInventory player, int playerId)
        {
            CarryableItem heldItem = player.HeldItem;

            if (heldItem.Data == null)
            {
                Debug.LogWarning("L'objet porté n'a pas de ItemData.", heldItem);
                return;
            }

            if (GetSlot(playerId) != null)
            {
                Debug.Log($"Le slot du joueur {playerId} sur {name} est déjà occupé.");
                return;
            }

            Transform slotPoint = GetSlotPoint(playerId);

            if (slotPoint == null)
            {
                Debug.LogWarning(
                    $"Le slotPoint pour le joueur {playerId} n'est pas assigné sur {name}.",
                    this
                );
                slotPoint = transform;
            }

            CarryableItem item = player.TakeItem();

            item.SetCarried(true);
            item.transform.SetParent(slotPoint);
            item.transform.localPosition = Vector3.zero;
            item.transform.localRotation = Quaternion.identity;

            SetSlot(playerId, item);
            lastDepositorPlayerId = playerId;

            if (stationAudio) stationAudio.PlayDeposit();

            Debug.Log($"{item.Data.displayName} déposé sur {name} (slot Joueur {playerId}).");

            TryStartCrafting();
        }

        private void TakeItem(PlayerInventory player, int playerId)
        {
            CarryableItem item = GetSlot(playerId);

            if (item == null)
            {
                Debug.Log($"Le slot du joueur {playerId} sur {name} est vide.");
                return;
            }

            SetSlot(playerId, null);
            player.PickUp(item);
        }

        private void TryStartCrafting()
        {
            if (slotP1 == null || slotP2 == null)
            {
                return;
            }

            if (recipeBook == null)
            {
                Debug.LogWarning($"Aucun RecipeBook sur {name}.", this);
                return;
            }

            List<ItemData> depositedData = new() { slotP1.Data, slotP2.Data };
            RecipeData recipe = recipeBook.FindMatchingRecipe(depositedData);

            if (recipe == null)
            {
                Debug.Log($"Aucune recette d'assemblage correspondante sur {name}.");
                return;
            }

            if (recipe.result == null || itemPrefab == null)
            {
                Debug.LogWarning($"Résultat ou itemPrefab manquant sur {name}.", this);
                return;
            }

            StartCoroutine(Craft(recipe, lastDepositorPlayerId));
        }

        private IEnumerator Craft(RecipeData recipe, int outputPlayerId)
        {
            isCrafting = true;

            yield return new WaitForSeconds(craftingTime);

            ConsumeIngredients(recipe);
            SpawnResults(recipe, outputPlayerId);

            isCrafting = false;
        }

        private void ConsumeIngredients(RecipeData recipe)
        {
            bool p1Matched = false;
            bool p2Matched = false;

            foreach (RecipeData.Ingredient ingredient in recipe.ingredients)
            {
                for (int count = 0; count < ingredient.quantity; count++)
                {
                    if (!p1Matched && slotP1 != null && slotP1.Data == ingredient.item)
                    {
                        p1Matched = true;

                        if (ingredient.consume)
                        {
                            Destroy(slotP1.gameObject);
                            slotP1 = null;
                        }
                    }
                    else if (!p2Matched && slotP2 != null && slotP2.Data == ingredient.item)
                    {
                        p2Matched = true;

                        if (ingredient.consume)
                        {
                            Destroy(slotP2.gameObject);
                            slotP2 = null;
                        }
                    }
                    else
                    {
                        Debug.LogError(
                            "Ingrédient introuvable pendant l'assemblage.",
                            this
                        );
                        return;
                    }
                }
            }
        }

        private void SpawnResults(RecipeData recipe, int outputPlayerId)
        {
            Transform outputPoint = GetOutputPoint(outputPlayerId);

            if (outputPoint == null)
            {
                Debug.LogWarning(
                    $"Le outputPoint pour le joueur {outputPlayerId} n'est pas assigné sur {name}.",
                    this
                );
                outputPoint = transform;
            }

            for (int i = 0; i < recipe.resultQuantity; i++)
            {
                CarryableItem result = Instantiate(
                    itemPrefab,
                    outputPoint.position,
                    Quaternion.identity
                );

                result.SetData(recipe.result);

                // L'objet sort librement au sol pour être ramassé directement par le joueur de ce côté.
                result.SetCarried(false);
            }

            Debug.Log(
                $"{recipe.result.displayName} assemblé sur {name} et sorti côté Joueur {outputPlayerId}."
            );
        }

        private CarryableItem GetSlot(int playerId)
        {
            return playerId == 1 ? slotP1 : slotP2;
        }

        private void SetSlot(int playerId, CarryableItem item)
        {
            if (playerId == 1)
                slotP1 = item;
            else
                slotP2 = item;
        }

        private Transform GetSlotPoint(int playerId)
        {
            return playerId == 1 ? slotPointP1 : slotPointP2;
        }

        private Transform GetOutputPoint(int playerId)
        {
            return playerId == 1 ? outputPointP1 : outputPointP2;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            if (slotPointP1 != null) Gizmos.DrawWireSphere(slotPointP1.position, 0.15f);
            if (slotPointP2 != null) Gizmos.DrawWireSphere(slotPointP2.position, 0.15f);

            Gizmos.color = Color.green;
            if (outputPointP1 != null) Gizmos.DrawWireSphere(outputPointP1.position, 0.2f);
            if (outputPointP2 != null) Gizmos.DrawWireSphere(outputPointP2.position, 0.2f);
        }
    }
}
