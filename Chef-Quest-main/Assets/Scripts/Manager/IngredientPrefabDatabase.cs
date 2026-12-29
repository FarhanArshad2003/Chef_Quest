using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class IngredientPrefabEntry
{
    public IngredientData ingredient;
    public GameObject prefab;
}

public class IngredientPrefabDatabase : MonoBehaviour
{
    public List<IngredientPrefabEntry> entries;

    public GameObject GetPrefab(IngredientData data)
    {
        foreach (var entry in entries)
        {
            if (entry.ingredient == data)
                return entry.prefab;
        }

        return null;
    }
}