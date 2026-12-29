using UnityEngine;

public class IngredientObject : MonoBehaviour
{
    public IngredientData data;
    public bool canMerge = false;
    public void Setup(IngredientData ingredient)
    {
        data = ingredient;
    }
}