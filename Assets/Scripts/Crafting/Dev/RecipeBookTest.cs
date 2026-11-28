using UnityEngine;
using System.Collections.Generic;
public class RecipeBookTest : MonoBehaviour
{
   public RecipeBook recipeBook;
   public List<ItemData> items = new List<ItemData>();

   [ContextMenu("Find recipe")]
   public void FindRecipe()
   {
      RecipeData recipe = recipeBook.FindMatchingRecipe(items);
      if (recipe != null)
      {
         Debug.Log("Recipe found: " + recipe.result.displayName);
      }
      else
      {
         Debug.Log("No recipe found");
      }
   }
}
