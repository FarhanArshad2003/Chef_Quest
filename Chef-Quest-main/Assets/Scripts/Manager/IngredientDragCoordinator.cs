using UnityEngine;

/// <summary>
/// Central drag input so overlapping colliders (e.g. small cooked bacon under a large merged pile)
/// still pick the intended ingredient: chooses the draggable with the smallest collider area at the click.
/// </summary>
public class IngredientDragCoordinator : MonoBehaviour
{
    public static IngredientDragCoordinator Instance { get; private set; }

    [Tooltip("World radius used to find colliders under the cursor (slightly forgiving for thin colliders).")]
    public float pickRadius = 0.12f;

    Camera cam;
    DragIngredient active;

    public static void EnsureExists()
    {
        if (Instance != null) return;
        GameObject go = new GameObject("IngredientDragCoordinator");
        go.AddComponent<IngredientDragCoordinator>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        cam = Camera.main;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Update()
    {
        if (cam == null)
            cam = Camera.main;
        if (cam == null) return;

        if (active != null)
        {
            if (Input.GetMouseButton(0))
                active.NotifyDrag(GetMouseWorld());
            else
            {
                active.NotifyEndDrag();
                active = null;
            }

            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            DragIngredient pick = PickIngredientAtMouse();
            if (pick != null)
            {
                pick.NotifyBeginDrag(GetMouseWorld());
                if (pick.IsDragging)
                    active = pick;
            }
        }
    }

    Vector3 GetMouseWorld()
    {
        Vector3 p = cam.ScreenToWorldPoint(Input.mousePosition);
        p.z = 0f;
        return p;
    }

    DragIngredient PickIngredientAtMouse()
    {
        Vector3 w = GetMouseWorld();
        Collider2D[] cols = Physics2D.OverlapCircleAll(w, Mathf.Max(0.02f, pickRadius));
        DragIngredient best = null;
        float bestScore = float.MaxValue;

        for (int i = 0; i < cols.Length; i++)
        {
            Collider2D c = cols[i];
            if (c == null) continue;

            DragIngredient d = c.GetComponent<DragIngredient>();
            if (d == null)
                d = c.GetComponentInParent<DragIngredient>();
            if (d == null || !d.enabled || !d.gameObject.activeInHierarchy) continue;
            if (!d.CanBeginDrag()) continue;

            Bounds b = c.bounds;
            float area = b.size.x * b.size.y;
            if (area < 1e-6f)
                area = 1e-6f;
            float distBias = ((Vector2)w - (Vector2)b.center).sqrMagnitude * 0.01f;
            float score = area + distBias;

            if (score < bestScore)
            {
                bestScore = score;
                best = d;
            }
        }

        return best;
    }
}
