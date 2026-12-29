using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class IngredientSpawnManager : MonoBehaviour
{
    public static IngredientSpawnManager Instance;

    [Tooltip("Ingredients are parented here when set. Spawn world position still comes from spawnStartPoint.")]
    public Transform ingredientSpawnParent;

   
    public Transform finalProductSpawn;
    public List<Transform> spawnPoints = new List<Transform>(); // 🔹 multiple spawn points

    public GameObject[] spawnedIngredients; // 🔹 track ingredients per slot

    public GameObject[] GuideHand; // optional for tutorial hand

    public int currentSlot = 0;

    [Header("Spawn feedback")]
    [Tooltip("One-time scale pop when an ingredient appears (heart-beat style).")]
    public float spawnPopDuration = 0.32f;
    [Tooltip("Starts slightly smaller then eases to full size with overshoot.")]
    public float spawnPopFromScale = 0.82f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;

        // initialize spawnedIngredients array
        if (spawnPoints.Count > 0)
            spawnedIngredients = new GameObject[spawnPoints.Count];
    }

    public void AutoSelectSlot()
    {
        for (int i = 0; i < spawnPoints.Count; i++)
        {
            if (spawnedIngredients[i] == null)
            {
                currentSlot = i;
                return;
            }
        }
        // if all filled, keep currentSlot as-is
    }

    public int GetCurrentSlot()
    {
        AutoSelectSlot(); // ensures slot is empty
        return currentSlot;
    }

    public void SetSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < spawnPoints.Count)
            currentSlot = slotIndex;
    }

    public Transform GetCurrentTarget()
    {
        int slot = GetCurrentSlot();
        if (slot >= 0 && slot < spawnPoints.Count)
            return spawnPoints[slot];
        return null;
    }

    public void DiscardAll()
    {
        SoundManager.Instance.PlayClick();
        for (int i = 0; i < spawnedIngredients.Length; i++)
        {
            if (spawnedIngredients[i] != null)
            {
                Destroy(spawnedIngredients[i]);
                spawnedIngredients[i] = null;
            }
        }
        AutoSelectSlot();
    }

    /// <summary>
    /// Counts how many draggable ingredient instances of this data exist on the table (under spawn parent or tracked slots).
    /// </summary>
    public int CountIngredientInstances(IngredientData data)
    {
        if (data == null) return 0;
        int n = 0;

        if (ingredientSpawnParent != null)
        {
            foreach (IngredientItem item in ingredientSpawnParent.GetComponentsInChildren<IngredientItem>(true))
            {
                if (item == null || item.isStation) continue;
                if (item.ingredientData == data) n++;
            }

            foreach (IngredientObject io in ingredientSpawnParent.GetComponentsInChildren<IngredientObject>(true))
            {
                if (io == null || io.data != data) continue;
                if (io.GetComponent<IngredientItem>() != null) continue;
                n++;
            }

            return n;
        }

        if (spawnedIngredients == null) return 0;
        foreach (GameObject go in spawnedIngredients)
        {
            if (go == null) continue;
            if (GetIngredientDataFromObject(go) == data) n++;
        }

        return n;
    }

    /// <summary>
    /// True if spawning <paramref name="data"/> into <paramref name="slotIndex"/> would leave more than one of that ingredient on the table.
    /// Replacing the same ingredient in the same slot is allowed.
    /// </summary>
    public bool WouldExceedSingleIngredientOnTable(IngredientData data, int slotIndex)
    {
        if (data == null) return false;
        if (spawnedIngredients == null || slotIndex < 0 || slotIndex >= spawnedIngredients.Length)
            return CountIngredientInstances(data) >= 1;

        GameObject prev = spawnedIngredients[slotIndex];
        bool prevIsSame = prev != null && GetIngredientDataFromObject(prev) == data;
        int count = CountIngredientInstances(data);
        int afterSpawn = count - (prevIsSame ? 1 : 0) + 1;
        return afterSpawn > 1;
    }

    private static IngredientData GetIngredientDataFromObject(GameObject go)
    {
        if (go == null) return null;
        IngredientItem item = go.GetComponent<IngredientItem>();
        if (item != null && item.ingredientData != null) return item.ingredientData;
        IngredientObject io = go.GetComponent<IngredientObject>();
        if (io != null && io.data != null) return io.data;
        return null;
    }

    /// <summary>
    /// Single pulse: shrink slightly then pop to rest scale with overshoot (OutBack).
    /// </summary>
    public void PlayIngredientSpawnPop(Transform target)
    {
        if (target == null) return;
        target.DOKill(false);
        Vector3 end = target.localScale;
        if (end.sqrMagnitude < 0.0001f) end = Vector3.one;
        target.localScale = end * spawnPopFromScale;
        target.DOScale(end, spawnPopDuration).SetEase(Ease.OutBack);
    }
}