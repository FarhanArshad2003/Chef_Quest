using UnityEngine;
using System.Collections.Generic;

public enum OrderStepAction
{
    Merge,
    Cook
}

[System.Serializable]
public class OrderStepData
{
    public string stepName;
    [TextArea(2, 4)] public string procedureText;
    public OrderStepAction action = OrderStepAction.Merge;
    public List<IngredientData> inputs = new List<IngredientData>();
    public CookingStationType station = CookingStationType.None;
    public IngredientData output;
    
}

[CreateAssetMenu(fileName = "OrderData", menuName = "RestaurantGame/Order")]
public class OrderData : ScriptableObject
{
    [Header("Basic Info")]
    public string orderNo;
    public string customerName;

    [Header("Recipe Ref")]
    public OrderRecipeData recipeRef;

    [Header("Gameplay")]
    public float timer;
    public int reward;
    public int difficulty;

    // Backward-compatible accessors so gameplay scripts stay simple.
    public string dishName => recipeRef != null ? recipeRef.dishName : string.Empty;
    public List<IngredientData> orderIngredients => recipeRef != null ? recipeRef.orderIngredients : null;
    public List<OrderStepData> steps => recipeRef != null ? recipeRef.steps : null;
    public IngredientData finalResult => recipeRef != null ? recipeRef.finalResult : null;
}