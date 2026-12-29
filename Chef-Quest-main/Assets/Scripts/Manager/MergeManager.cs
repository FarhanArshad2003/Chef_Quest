using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MergeManager : MonoBehaviour
{
    //public List<MergeRuleData> mergeRules;        // pairwise merge rules
    public IngredientPrefabDatabase prefabDatabase;
    public GameObject blackDishPrefab;
    [Header("Merge Detection")]
    [Tooltip("Max ingredients in one merge cluster (contact chain from the two items you dropped together).")]
    public int maxMergeClusterSize = 16;

    private bool isMergingGlobal = false;

    public void TryMerge(IngredientItem a, IngredientItem b)
    {
        if (isMergingGlobal) return;
        if (a == null || b == null) return;

        // Handle ingredient + stationary instrument separately:
        // - valid pair -> let CookingStation trigger handle cooking
        // - wrong pair -> show black dish, lose, DO NOT destroy station
        CookingStation stationA = a.GetComponent<CookingStation>();
        CookingStation stationB = b.GetComponent<CookingStation>();
        bool aIsStation = a.isStation || stationA != null;
        bool bIsStation = b.isStation || stationB != null;
        if (aIsStation || bIsStation)
        {
            IngredientItem ingredient = aIsStation ? b : a;
            CookingStation station = aIsStation ? stationA : stationB;

            // Station-to-station collision: ignore.
            if (aIsStation && bIsStation) return;

            // If this ingredient is valid for the station in current order, skip merge path.
            if (station != null && IsValidStationIngredient(station, ingredient))
                return;

            // Wrong ingredient on station -> black dish, keep station.
            if (ingredient != null)
                Destroy(ingredient.gameObject);

            Vector3 badPos = station != null
                ? station.transform.position
                : (a.transform.position + b.transform.position) * 0.5f;
            SpawnManaged(blackDishPrefab, badPos);
            GameManager.Instance.LoseGame();
            return;
        }

        // 🔴 IMPORTANT: block merge while spawning
        if (!a.canMerge || !b.canMerge) return;

        if (a.isMerging || b.isMerging) return;

        isMergingGlobal = true;

        Vector3 fallbackPos = (a.transform.position + b.transform.position) / 2;

        OrderData currentOrder = OrderManager.Instance.currentOrder;

        // 1️⃣ Check pairwise merge rules first
        //foreach (var rule in mergeRules)
        //{
        //    if ((rule.ingredientA == a.ingredientData && rule.ingredientB == b.ingredientData) ||
        //        (rule.ingredientA == b.ingredientData && rule.ingredientB == a.ingredientData))
        //    {
        //        //Debug.Break();
        //        HandleMerge(a, b, rule.result, currentOrder);
        //        return;
        //    }
        //}

        List<IngredientItem> plateIngredients = CollectMergeCandidates(a, b);

        bool merged = false;
        if (currentOrder != null && currentOrder.steps != null)
        {
            foreach (var step in currentOrder.steps)
            {
                if (step == null || step.inputs == null || step.output == null) continue;

                bool allPresent = true;

                foreach (var req in step.inputs)
                {
                    bool found = plateIngredients.Exists(i => i != null && i.ingredientData == req);
                    if (!found)
                    {
                        allPresent = false;
                        break;
                    }
                }

                if (allPresent)
                {
                    // Cooking is handled only by stationary CookingStation trigger.
                    // Do not auto-cook from generic ingredient merge logic.
                    if (step.action == OrderStepAction.Cook)
                        continue;

                    if (step.action == OrderStepAction.Merge)
                    {
                        HandleMerge(plateIngredients, step.output, currentOrder);
                        merged = true;
                        break;
                    }
                }
            }
        }

        if (merged)
        {
            UnlockMerge();
            return;
        }

        // If any ingredient is part of this order, treat as partial and keep it.
        bool aInRecipe = IsIngredientInOrder(a.ingredientData);
        bool bInRecipe = IsIngredientInOrder(b.ingredientData);

        if (aInRecipe && bInRecipe)
        {
            Debug.Log("Valid partial ingredients. Waiting for full step.");
            UnlockMerge();
            return;
        }

        if (aInRecipe ^ bInRecipe)
        {
            Debug.Log("Mixed valid/invalid ingredient -> black dish.");
            Destroy(a.gameObject);
            Destroy(b.gameObject);
            SpawnManaged(blackDishPrefab, fallbackPos);
            GameManager.Instance.LoseGame();

            UnlockMerge();
            return;
        }

        Destroy(a.gameObject);
        Destroy(b.gameObject);
        SpawnManaged(blackDishPrefab, fallbackPos);
        GameManager.Instance.LoseGame();
        UnlockMerge();
    }


    private void HandleMerge(List<IngredientItem> items, IngredientData result, OrderData order)
    {
        Vector3 spawnPos = Vector3.zero;
        int validCount = 0;
        foreach (var i in items)
        {
            if (i != null)
            {
                // Safety: never destroy stationary/instrument objects as part of merge.
                if (i.isStation || i.GetComponent<CookingStation>() != null)
                    continue;

                validCount++;
                spawnPos += i.transform.position;
                Destroy(i.gameObject);
            }
        }

        if (validCount > 0)
            spawnPos /= validCount;
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayMerge();
        SpawnResult(result, spawnPos);

        if (order != null && result == order.finalResult)
        {
            Debug.Log("Final dish completed.");
            GameManager.Instance.OnFinalRecipeReady();
        }
        else if (OrderManager.Instance != null)
        {
            OrderManager.Instance.TryAdvanceStep(result);
        }
    }

    private void SpawnResult(IngredientData result, Vector3 pos)
    {
       
        if (result == null) return;
        Vector3 spawnPos = GetFinalProductSpawnOr(pos);

        // Get prefab
        GameObject prefab = prefabDatabase.GetPrefab(result);
        if (prefab == null) return;

        GameObject obj = SpawnManaged(prefab, spawnPos);
        if (obj == null) return;

        // Setup IngredientItem
        IngredientItem item = obj.GetComponent<IngredientItem>();
        if (item != null)
            item.isRecipe = true;

        // Setup DragIngredient
        DragIngredient drag = obj.GetComponent<DragIngredient>();
        if (drag != null)
        {   
            drag.SetOnPlate(false);
            drag.SetStartPosition(spawnPos);
        }

        if (IngredientSpawnManager.Instance != null)
            IngredientSpawnManager.Instance.PlayIngredientSpawnPop(obj.transform);
    }

    private Vector3 GetFinalProductSpawnOr(Vector3 fallbackPos)
    {
        if (IngredientSpawnManager.Instance != null && IngredientSpawnManager.Instance.finalProductSpawn != null)
            return IngredientSpawnManager.Instance.finalProductSpawn.position;

        return fallbackPos;
    }

    private GameObject SpawnManaged(GameObject prefab, Vector3 worldPos)
    {
        if (prefab == null) return null;

        Transform parent = IngredientSpawnManager.Instance != null
            ? IngredientSpawnManager.Instance.ingredientSpawnParent
            : null;

        if (WorldSpaceCanvasSpawner.Instance != null)
            return WorldSpaceCanvasSpawner.Instance.SpawnOnCanvas(prefab, worldPos, Quaternion.identity, parent);

        GameObject obj = Instantiate(prefab, worldPos, Quaternion.identity);
        if (parent != null)
        {
            obj.transform.SetParent(parent, true);
            obj.transform.position = worldPos;
            obj.transform.localScale = prefab.transform.localScale;
        }
        return obj;
    }

    private void UnlockMerge()
    {
        StartCoroutine(ResetMergeLock());
    }

    IEnumerator ResetMergeLock()
    {
        yield return new WaitForSeconds(0.1f);
        isMergingGlobal = false;
    }

    private List<IngredientItem> CollectMergeCandidates(IngredientItem a, IngredientItem b)
    {
        // Only grow the merge set through actual 2D collider overlap (contact chain).
        // Large radius-based gathering was merging ingredients that were merely near the pan.
        List<IngredientItem> candidates = new List<IngredientItem>();
        if (a == null || b == null) return candidates;

        int cap = Mathf.Max(2, maxMergeClusterSize);
        HashSet<IngredientItem> seen = new HashSet<IngredientItem>();
        Queue<IngredientItem> queue = new Queue<IngredientItem>();
        List<Collider2D> overlapBuffer = new List<Collider2D>(16);

        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = true;
        filter.useLayerMask = true;
        filter.SetLayerMask(Physics2D.AllLayers);

        void TryAdd(IngredientItem item)
        {
            if (item == null || seen.Contains(item)) return;
            if (item.isStation || item.GetComponent<CookingStation>() != null) return;
            if (item.isMerging || !item.canMerge) return;
            if (seen.Count >= cap) return;
            seen.Add(item);
            candidates.Add(item);
            queue.Enqueue(item);
        }

        TryAdd(a);
        TryAdd(b);

        while (queue.Count > 0)
        {
            IngredientItem current = queue.Dequeue();
            Collider2D col = current.GetComponent<Collider2D>();
            if (col == null)
                col = current.GetComponentInChildren<Collider2D>();

            if (col == null) continue;

            overlapBuffer.Clear();
            col.Overlap(filter, overlapBuffer);

            for (int i = 0; i < overlapBuffer.Count; i++)
            {
                Collider2D otherCol = overlapBuffer[i];
                if (otherCol == null || otherCol == col) continue;

                IngredientItem ing = otherCol.GetComponent<IngredientItem>();
                if (ing == null)
                    ing = otherCol.GetComponentInParent<IngredientItem>();

                if (ing == null || ing == current) continue;

                TryAdd(ing);
            }
        }

        return candidates;
    }

    private bool IsIngredientInOrder(IngredientData data)
    {
        OrderData order = OrderManager.Instance.currentOrder;
        if (order == null) return false;

        if (order.orderIngredients != null && order.orderIngredients.Contains(data))
            return true;

        if (order.steps != null)
        {
            foreach (var step in order.steps)
            {
                if (step == null) continue;
                if (step.inputs != null && step.inputs.Contains(data))
                    return true;
                if (step.output == data)
                    return true;
            }
        }

        if (order.finalResult == data)
            return true;

        return false;
    }

    private bool IsValidStationIngredient(CookingStation station, IngredientItem ingredient)
    {
        if (station == null || ingredient == null || ingredient.ingredientData == null) return false;

        CookingManager cm = Object.FindObjectOfType<CookingManager>();
        if (cm == null) return false;

        return cm.CookStationMergeSilentOk(station, ingredient.ingredientData);
    }
}