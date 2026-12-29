using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]   // ✅ THIS is correct for classes
public class RecipeData
{
    public int recipeID;
    public string recipeName;

    public List<IngredientData> requiredIngredients;

    public IngredientData resultIngredient; // final dish
}