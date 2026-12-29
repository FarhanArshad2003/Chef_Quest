using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class IngredientUIButton : MonoBehaviour
{
    public Image icon;
    public TMP_Text nameText;

    private IngredientData ingredient;

    public void Setup(IngredientData data)
    {
        ingredient = data;
        if (icon != null) icon.sprite = data.icon;
        if (nameText != null) nameText.text = data.ingredientName;
    }

    public void OnClick()
    {
        IngredientSpawnManager manager = IngredientSpawnManager.Instance;
        if (manager == null || ingredient == null) return;

        int slot = manager.GetCurrentSlot(); // ✅ now works
        Transform target = manager.GetCurrentTarget();

        if (target == null)
        {
            Debug.LogError("❌ Invalid target for slot " + slot);
            return;
        }

        if (manager.WouldExceedSingleIngredientOnTable(ingredient, slot))
        {
            Debug.Log($"Ingredient '{ingredient.ingredientName}' is already on the table.");
            return;
        }

        // destroy previous ingredient in this slot
        GameObject previous = manager.spawnedIngredients[slot];
        if (previous != null) Destroy(previous);

        Vector3 spawnWorldPos = manager.currentSlot != null
            ? manager.spawnPoints[slot].position
            : Vector3.zero;

        // Prefer dedicated ingredient parent (your spawn container transform).
        GameObject obj = Instantiate(ingredient.prefab, spawnWorldPos, Quaternion.identity);

        if (manager.ingredientSpawnParent != null)
        {
            obj.transform.SetParent(manager.ingredientSpawnParent, true);
            obj.transform.position = spawnWorldPos;
            obj.transform.localScale = Vector3.one;
        }
        else if (WorldSpaceCanvasSpawner.Instance != null && WorldSpaceCanvasSpawner.Instance.canvasRoot != null)
        {
            obj.transform.SetParent(WorldSpaceCanvasSpawner.Instance.canvasRoot, true);
            obj.transform.position = spawnWorldPos;
            obj.transform.rotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;
        }

        IngredientObject ing = obj.GetComponent<IngredientObject>();
        if (ing != null)
        {
            ing.Setup(ingredient);
        }

        // ✅ USE IngredientItem for merging control
        IngredientItem item = obj.GetComponent<IngredientItem>();
        if (item != null)
        {
            if (item.ingredientData == null)
                item.ingredientData = ingredient;
            item.canMerge = false; // ❌ disable merge while moving
        }

        DragIngredient drag = obj.GetComponent<DragIngredient>();
        if (drag != null) drag.enabled = false;

        //if (manager.spawnStartPoint != null)
        //    obj.transform.position = manager.spawnStartPoint.position;  

        // assign to slot
        manager.spawnedIngredients[slot] = obj;

        // animate to target
        
            if (drag != null)
            {
                drag.enabled = true;
                drag.SetStartPosition(target.position);
            }

            // ✅ enable merge AFTER movement
            if (item != null)
            {
                item.canMerge = true;
            }

            manager.AutoSelectSlot();

        manager.PlayIngredientSpawnPop(obj.transform);

        Debug.Log($"Spawning ingredient '{ingredient.ingredientName}' in slot {slot + 1}");
    }
}