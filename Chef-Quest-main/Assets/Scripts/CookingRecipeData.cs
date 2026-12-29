using System.Collections.Generic;
using UnityEngine;

//public enum CookingStationType
//{
//    Pan,
//    Heat,
//    Oven,
//    Grill,
//    Boiler,
//    Fryer
//}

[SerializeField]
public class CookingRecipeData 
{
    [Header("Ingredients required for this recipe")]
    public List<IngredientData> inputs;   // now supports multiple ingredients

    [Header("Cooking Station Required")]
    public CookingStationType station;

    [Header("Result")]
    public IngredientData result;

    [Header("Cook Time in Seconds")]
    public float cookTime;
}