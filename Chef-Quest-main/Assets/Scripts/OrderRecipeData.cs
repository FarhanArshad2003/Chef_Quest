using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "OrderRecipeData", menuName = "RestaurantGame/Recipes")]
public class OrderRecipeData : ScriptableObject
{
    [Header("Dish")]
    public string dishName;
    public List<IngredientData> orderIngredients = new List<IngredientData>();
    public List<OrderStepData> steps = new List<OrderStepData>();

    [Header("Final Result")]
    public IngredientData finalResult;
}
