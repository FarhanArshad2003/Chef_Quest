using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IngredientDatabase", menuName = "RestaurantGame/Database/Ingredient")]
public class IngredientDatabase : ScriptableObject
{
    public List<IngredientData> allIngredients;
}