using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "RecipeBook", menuName = "Pair&Son/NewRecipeBook")]
public class RecipeBook : ScriptableObject // Création d'un livre de recette
{
    public List<RecipeData> recipes = new List<RecipeData>();

    public bool AcceptsIngredient(ItemData item)
    {
        foreach (RecipeData recipe in recipes)
        {
            if (recipe == null || recipe.ingredients == null)
                continue;

            foreach (RecipeData.Ingredient ingredient in recipe.ingredients)
            {
                if (ingredient != null && ingredient.item == item && ingredient.quantity > 0)
                    return true;
            }
        }

        return false;
    }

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
