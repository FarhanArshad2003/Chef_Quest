using UnityEngine;

public class KitchenManager : MonoBehaviour
{
    public static KitchenManager Instance;
    public PlateReset plate;

    void Awake()
    {
        Instance = this;
    }

    public void ResetKitchen()
    {
        // Destroy all ingredients
        IngredientItem[] items = FindObjectsOfType<IngredientItem>();
        foreach (var item in items)
        {
            if (item == null) continue;

            // Keep all stationary tools/instruments placed in scene.
            if (item.isStation || item.GetComponent<CookingStation>() != null)
                continue;

            if (item.ingredientData != null && item.ingredientData.category == IngredientCategory.Instruments)
                continue;
            Destroy(item.gameObject);
        }

        // Destroy all cooking stations
        //CookingStation[] stations = FindObjectsOfType<CookingStation>();
        //foreach (var s in stations)
        //{
        //    Destroy(s.gameObject);
        //}
        
        // Reset plate position + clear children, but don't force it active
        if (plate != null)
            plate.ResetPlate();

        Debug.Log("🔄 Kitchen Reset");
    }
}