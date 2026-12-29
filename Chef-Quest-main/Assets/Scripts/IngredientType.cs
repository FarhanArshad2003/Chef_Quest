using UnityEngine;

public enum IngredientCategory
{
    Protein,
    Dairy,
    Carb,
    Vegetable,
    Seasoning,
    Instruments,
    Mixture,
    Dish
}

public enum IngredientState
{
    Raw,
    Prepared,
    Cooked,
    None
}

[CreateAssetMenu(fileName = "Ingredient", menuName = "RestaurantGame/Ingredient")]
public class IngredientData : ScriptableObject
{
    [Header("Basic Info")]
    public string ingredientName;
    public Sprite icon;

    [Header("Prefab (Spawn On Table)")]
    public GameObject prefab;   // ← ADD THIS

    [Header("Category (UI Filter)")]
    public IngredientCategory category;

    [Header("State (Game Logic)")]
    public IngredientState state;
}
[CreateAssetMenu(fileName = "Combination", menuName = "RestaurantGame/Combinations")]
public class CombinationData : IngredientData
{
    

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Force default values so they don't matter
        category = IngredientCategory.Mixture;
        state = IngredientState.Prepared;
    }
#endif
}
