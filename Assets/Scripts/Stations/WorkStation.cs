using System.Collections;
using System.Collections.Generic;
using Crafting;
using Player;
using UnityEngine;

namespace Stations
{
    public class WorkStation : MonoBehaviour, IInteractable
    {
        [Header("Configuration")]
        [SerializeField] private RecipeBook recipeBook;
        [SerializeField] private CarryableItem itemPrefab;
        [SerializeField] private float craftingTime = 3f;

        [Header("Affichage des objets")]
        [SerializeField] private Transform itemPoint;
        [SerializeField] private float itemSpacing = 0.3f;

        [Header("Audio")]
        [SerializeField] private StationAudio stationAudio;

        private readonly List<CarryableItem> items = new();
        public bool isCrafting;

        public void Start()
        {
            stationAudio = GetComponent<StationAudio>();
        }

        public void Interact(PlayerInventory player)
        {
            if (isCrafting)
            {
                Debug.Log($"{name} est en cours de fabrication.");
                return;
            }

            if (!player.IsEmpty)
            {
                DepositItem(player);
                return;
            }

            TakeItem(player);
        }

        private void DepositItem(PlayerInventory player)
        {
            CarryableItem heldItem = player.HeldItem;

            if (heldItem.Data == null)
            {
                Debug.LogWarning("L'objet porté n'a pas de ItemData.", heldItem);
                return;
            }

            if (recipeBook == null || !recipeBook.AcceptsIngredient(heldItem.Data))
                return;

            CarryableItem item = player.TakeItem();

            item.SetCarried(true);
            item.transform.SetParent(itemPoint);

            items.Add(item);
            UpdateItemPositions();

            if (stationAudio) stationAudio.PlayDeposit();

            Debug.Log($"{item.Data.displayName} déposé sur {name}.");

            TryStartCrafting();
        }

        private void TakeItem(PlayerInventory player)
        {
            if (items.Count == 0)
            {
                Debug.Log($"{name} est vide.");
                return;
            }

            // On récupère le dernier objet déposé ou fabriqué.
            int lastIndex = items.Count - 1;
            CarryableItem item = items[lastIndex];

            items.RemoveAt(lastIndex);
            player.PickUp(item);

            UpdateItemPositions();
        }

        private void TryStartCrafting()
        {
            if (recipeBook == null)
            {
                Debug.LogWarning($"Aucun RecipeBook sur {name}.", this);
                return;
            }

            List<ItemData> depositedData = new();

            foreach (CarryableItem item in items)
            {
                depositedData.Add(item.Data);
            }

            RecipeData recipe = recipeBook.FindMatchingRecipe(depositedData);

            if (recipe == null)
                return;

            if (recipe.result == null || itemPrefab == null)
            {
                return;
            }

            StartCoroutine(Craft(recipe));
        }

        private IEnumerator Craft(RecipeData recipe)
        {
            isCrafting = true;

            yield return new WaitForSeconds(craftingTime);

            ConsumeIngredients(recipe);
            CreateResults(recipe);
            UpdateItemPositions();

            isCrafting = false;
        }

        private void ConsumeIngredients(RecipeData recipe)
        {
            // On suit les objets déjà associés à un ingrédient pour ne pas
            // réutiliser le même objet deux fois, notamment si une recette
            // contient plusieurs entrées pour le même ItemData.
            HashSet<CarryableItem> matchedItems = new();

            foreach (RecipeData.Ingredient ingredient in recipe.ingredients)
            {
                for (int count = 0; count < ingredient.quantity; count++)
                {
                    CarryableItem matchingItem = FindUnmatchedItem(
                        ingredient.item,
                        matchedItems
                    );

                    if (matchingItem == null)
                    {
                        Debug.LogError(
                            "Ingrédient introuvable pendant la fabrication.",
                            this
                        );
                        return;
                    }

                    matchedItems.Add(matchingItem);

                    if (!ingredient.consume)
                        continue;

                    items.Remove(matchingItem);
                    Destroy(matchingItem.gameObject);
                }
            }
        }

        private CarryableItem FindUnmatchedItem(
            ItemData data,
            HashSet<CarryableItem> matchedItems
        )
        {
            foreach (CarryableItem item in items)
            {
                if (item.Data == data && !matchedItems.Contains(item))
                    return item;
            }

            return null;
        }

        private void CreateResults(RecipeData recipe)
        {
            for (int i = 0; i < recipe.resultQuantity; i++)
            {
                CarryableItem result = Instantiate(itemPrefab, itemPoint);

                result.SetData(recipe.result);

                // La station reste responsable de l'interaction avec cet objet.
                result.SetCarried(true);

                items.Add(result);
            }
        }

        private void UpdateItemPositions()
        {
            for (int i = 0; i < items.Count; i++)
            {
                float offsetX = (i - (items.Count - 1) / 2f) * itemSpacing;

                items[i].transform.localPosition = new Vector3(offsetX, 0f, 0f);
                items[i].transform.localRotation = Quaternion.identity;
            }
        }
    }
}
