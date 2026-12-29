using UnityEngine;

public class CookingRecipeSelectButton : MonoBehaviour
{
    public GameObject recipePanel;
    public GameObject cookingPanel;

    public CookingStationType stationType = CookingStationType.Heat;

    public CookingStationSpawner stationSpawner;

    public void SelectRecipe()
    {
        stationSpawner.SpawnStation(stationType);

        recipePanel.SetActive(false);
        cookingPanel.SetActive(true);
    }
}