using UnityEngine;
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
}
