using UnityEngine;


public class DragIngredient : MonoBehaviour
{
    private Vector3 offset;

    private MergeManager mergeManager;
    private CookingManager cookingManager;
    public IngredientItem ingredientItem;
    public bool IsDragging { get; private set; }

    private bool isOnPlate = false; // locks normal ingredients

    private SpriteRenderer[] sortRenderers;
    private int[] sortOrdersBackup;
    private bool sortBoosted;

    void Awake()
    {
        IngredientDragCoordinator.EnsureExists();
        if (ingredientItem == null)
            ingredientItem = GetComponent<IngredientItem>();
    }

    void Start()
    {
        mergeManager = FindObjectOfType<MergeManager>();
        cookingManager = FindObjectOfType<CookingManager>();
        if (ingredientItem == null)
            ingredientItem = GetComponent<IngredientItem>();
    }

    public void SetStartPosition(Vector3 pos)
    {
    }

    public void SetOnPlate(bool value)
    {
        isOnPlate = value;
    }

    public bool CanBeginDrag()
    {
        if (ingredientItem == null) return false;
        if (!ingredientItem.isRecipe && isOnPlate) return false;
        return true;
    }

    public void NotifyBeginDrag(Vector3 worldMouse)
    {
        if (!CanBeginDrag())
        {
            IsDragging = false;
            return;
        }

        if (mergeManager == null) mergeManager = FindObjectOfType<MergeManager>();
        if (cookingManager == null) cookingManager = FindObjectOfType<CookingManager>();

        ingredientItem.SetOnPan(false);
        if (cookingManager != null)
            cookingManager.RemoveFromPending(ingredientItem);

        worldMouse.z = transform.position.z;
        offset = transform.position - worldMouse;
        IsDragging = true;
        BoostDrawOrder();
    }

    public void NotifyDrag(Vector3 worldMouse)
    {
        if (!IsDragging) return;
        if (!ingredientItem.isRecipe && isOnPlate) return;

        worldMouse.z = transform.position.z;
        transform.position = worldMouse + offset;
    }

    public void NotifyEndDrag()
    {
        if (!IsDragging) return;
        IsDragging = false;
        RestoreDrawOrder();

        if (!ingredientItem.isRecipe && isOnPlate)
            return;

        if (mergeManager == null) mergeManager = FindObjectOfType<MergeManager>();
        if (cookingManager == null) cookingManager = FindObjectOfType<CookingManager>();

        bool usedByStation = false;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.01f);

        for (int i = 0; i < hits.Length; i++)
        {
            CookingStation station = hits[i].GetComponent<CookingStation>();
            if (station != null && cookingManager != null)
            {
                if (station.stationType == CookingStationType.Heat)
                {
                    cookingManager.QueueIngredientForStationCook(ingredientItem, station);
                }
                else
                {
                    if (ingredientItem != null)
                        ingredientItem.canMerge = false;

                    usedByStation = true;

                    cookingManager.QueueIngredientForStationCook(ingredientItem, station);

                    if (UIManager.Instance != null)
                        UIManager.Instance.OnClickCookAction();

                    gameObject.SetActive(false);
                }
                break;
            }

            IngredientItem other = hits[i].GetComponent<IngredientItem>();

            if (other != null && other != ingredientItem)
            {
                mergeManager.TryMerge(ingredientItem, other);
                break;
            }
        }

        if (usedByStation) return;
    }

    void BoostDrawOrder()
    {
        sortRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        if (sortRenderers == null || sortRenderers.Length == 0) return;

        sortOrdersBackup = new int[sortRenderers.Length];
        for (int i = 0; i < sortRenderers.Length; i++)
        {
            sortOrdersBackup[i] = sortRenderers[i].sortingOrder;
            sortRenderers[i].sortingOrder = sortOrdersBackup[i] + 100;
        }
        sortBoosted = true;
    }

    void RestoreDrawOrder()
    {
        if (!sortBoosted || sortRenderers == null || sortOrdersBackup == null) return;
        for (int i = 0; i < sortRenderers.Length && i < sortOrdersBackup.Length; i++)
        {
            if (sortRenderers[i] != null)
                sortRenderers[i].sortingOrder = sortOrdersBackup[i];
        }
        sortBoosted = false;
        sortRenderers = null;
        sortOrdersBackup = null;
    }
}
