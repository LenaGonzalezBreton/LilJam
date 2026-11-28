using UnityEngine;
using System.Collections.Generic;
public class RecipeTest : MonoBehaviour
{
   public RecipeData recipe;
   public List<ItemData> items = new List<ItemData>();

   [ContextMenu("Test recipe")]
   public void TestRecipe()
   {
      bool isValid = recipe.Matches(items);
      Debug.Log("Recette : " + isValid);
   }
}
