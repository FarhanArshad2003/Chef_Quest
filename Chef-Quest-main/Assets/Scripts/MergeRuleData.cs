using System;
using UnityEngine;

[Serializable]   // ✅ IMPORTANT (so it shows in Inspector)
public class MergeRuleData
{
    public IngredientData ingredientA;
    public IngredientData ingredientB;

    public IngredientData result;
}