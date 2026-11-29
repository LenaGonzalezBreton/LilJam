using UnityEngine;
using System.Collections.Generic;
    
// Formulaire intra unity de création de recette
[CreateAssetMenu(fileName = "RecipeData", menuName = "Pair&Son/NewRecipe")]
public class RecipeData : ScriptableObject
{
    [System.Serializable]
    public class Ingredient
    {
        public ItemData item;

        [Min(1)] public int quantity = 1; // Quantité nécéssaire à la création 
        public bool consume = true; // Est-ce que l'objet sera consommé ?
    }
    public Ingredient[] ingredients; // Tableau des ingrédients
    public ItemData result; // Indique le résultat
    [Min(1)]
    public int resultQuantity = 1; // Indique la quantité produite

    public bool Matches(List<ItemData> depositedItems)
    {
        List<ItemData> remainingItems = new List<ItemData>(depositedItems); // Créer une copie de la liste des objets déposés
        // Permet de travailler sur les objets sans les supprimer
        foreach (Ingredient ingredient in ingredients) // Parcours chaque ingrédients de la recette 
        {
            for (int i = 0; i < ingredient.quantity; i++)
            {
                if (!remainingItems.Remove(ingredient.item))
                    return false;  // Si un objet est manquant -> invalide
            }
        }

        return remainingItems.Count == 0; // Vérifie qu'il ne reste plus d'ingrédient à la liste
    }
}
