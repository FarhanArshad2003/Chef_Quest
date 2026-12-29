using UnityEngine;

public class IngredientItem : MonoBehaviour
{
    public IngredientData ingredientData;
    private Vector3 originalScale;
    public Vector3 panScale = new Vector3(0.6f, 0.6f, 0.6f);
    [HideInInspector]
    public bool isMerging = false;
    public bool isRecipe = false;
    public bool canMerge = true;
    public bool isStation;
    private void Awake()
    {
        originalScale = transform.localScale;
    }
    public void SetOnPan(bool onPan)
    {
        if (onPan)
            transform.localScale = panScale;
        else
            transform.localScale = originalScale;
    }
}