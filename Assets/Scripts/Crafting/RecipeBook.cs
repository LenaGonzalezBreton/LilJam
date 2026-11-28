using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "RecipeBook", menuName = "Pair&Son/NewRecipeBook")]
public class RecipeBook : ScriptableObject // Création d'un livre de recette
{
    public List<RecipeData> recipes = new List<RecipeData>();

    public RecipeData FindMatchingRecipe(List<ItemData> depositedItems)
    {
        foreach (RecipeData recipe in recipes)
        {
            if (recipe != null && recipe.Matches(depositedItems))
            {
                return recipe;
            }
        }
        return null;
    }
}
