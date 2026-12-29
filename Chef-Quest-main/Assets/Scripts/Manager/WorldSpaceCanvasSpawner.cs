using UnityEngine;

/// <summary>
/// Spawns prefabs under a world-space Canvas root while preserving world position.
/// Useful when your gameplay objects are UI (RectTransform) but still need colliders/interactions.
/// </summary>
public class WorldSpaceCanvasSpawner : MonoBehaviour
{
    public static WorldSpaceCanvasSpawner Instance;

    [Tooltip("Assign your world-space Canvas transform (or any parent under the canvas).")]
    public Transform canvasRoot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // ✅ MAIN METHOD (NOW SUPPORTS PARENT)
    public GameObject SpawnOnCanvas(GameObject prefab, Vector3 worldPos, Quaternion worldRot, Transform customParent = null)
    {
        if (prefab == null) return null;

        // Choose parent: custom > canvasRoot > none
        Transform parentToUse = customParent != null ? customParent : canvasRoot;

        GameObject obj = Instantiate(prefab, worldPos, worldRot);

        if (parentToUse != null)
        {
            // Preserve world position
            obj.transform.SetParent(parentToUse, true);
            obj.transform.position = worldPos;
            obj.transform.rotation = worldRot;

            // 🔥 Better: preserve original prefab scale instead of forcing 1
            obj.transform.localScale = prefab.transform.localScale;
        }

        return obj;
    }

    // Overload (no rotation)
    public GameObject SpawnOnCanvas(GameObject prefab, Vector3 worldPos)
    {
        return SpawnOnCanvas(prefab, worldPos, Quaternion.identity);
    }
}