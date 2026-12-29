using UnityEngine;
using System.Collections.Generic;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance;

    public List<OrderData> orders;
    public int currentOrderIndex = 0;

    public OrderData currentOrder;
    // public GameObject plateOnTable;
    [Header("Live Step Debug")]
    public bool enableLiveStepDebug = true;
    public float liveStepDebugInterval = 1f;
    public int currentStepIndex = 0;
    private float nextDebugTime = 0f;
    private bool orderCompleted = false;

    private const string PLAYERPREF_ORDER_KEY = "CurrentOrderIndex";
    
    void Awake()
    {
        Instance = this;
        currentOrderIndex = PlayerPrefs.GetInt(PLAYERPREF_ORDER_KEY, 0);
        //// ✅ Load saved order index
        //if (PlayerPrefs.HasKey(PLAYERPREF_ORDER_KEY))
        //{
        //    currentOrderIndex = PlayerPrefs.GetInt(PLAYERPREF_ORDER_KEY, 0);
        //    Debug.Log("✅ Loaded saved order index: " + currentOrderIndex);
        //    // -1 because NextOrder() will ++
        //}
        //else
        //{
        //    currentOrderIndex = 0;
        //    Debug.Log("No saved order index found. Starting from 0.");
        //}
    }

    void Start()
    {
        ShowMainMenuAtStart();
    }

    void Update()
    {
        if (!enableLiveStepDebug) return;
        if (Time.time < nextDebugTime) return;
        nextDebugTime = Time.time + Mathf.Max(0.2f, liveStepDebugInterval);
        DebugCurrentStepRequirement();
    }

    // 🔹 Control plate visibility
    //public void SetPlateActive(bool value)
    //{
    //    if (plateOnTable != null)
    //        plateOnTable.SetActive(value);
    //}

    public void StartFirstOrder()
    {
        Debug.Log("🚀 Starting first order..." + currentOrderIndex);
        
        CurrentOrder();
        //NextOrder();
    }
    public void CurrentOrder()
    {
        if (currentOrderIndex >= orders.Count)
        {
            Debug.Log("🎉 All orders completed!");
            return;
        }

        currentOrder = orders[currentOrderIndex];
        Debug.Log("currentOrder"+" "+ currentOrderIndex + " " + currentOrder.orderNo);
        currentStepIndex = 0;
        nextDebugTime = 0f;
        orderCompleted = false;

        if (currentOrder == null)
        {
            Debug.LogError("❌ Order is NULL!");
            return;
        }

        bool hasMerge = false;
        bool hasCook = false;
        if (currentOrder.steps != null)
        {
            foreach (var step in currentOrder.steps)
            {
                if (step == null) continue;
                if (step.action == OrderStepAction.Merge) hasMerge = true;
                if (step.action == OrderStepAction.Cook) hasCook = true;
            }
        }

        //// ✅ RESET kitchen FIRST
        //KitchenManager.Instance.ResetKitchen();

        // CookingManager cookingManager = FindObjectOfType<CookingManager>();
        //if (cookingManager != null)
        //    cookingManager.SetCookPlateActive(false);

        // 🔥 PLATE LOGIC (FIXED)
        // Only hide plate if it's PURE cooking (no merge at all)
        //if (hasCook && !hasMerge)
        //{
        //    SetPlateActive(false); // cooking only
        //}
        //else
        //{
        //    SetPlateActive(true); // merge OR complex recipes
        //}

        // ✅ DEBUG (UPDATED)
        if (hasMerge && hasCook)
        {
            Debug.Log("🧾 Order: Complex (Merge + Cook)");
        }
        else if (hasMerge)
        {
            Debug.Log("🧾 Order: Merge Only");
        }
        else if (hasCook)
        {
            Debug.Log("🍳 Order: Cook Only");
        }
        else
        {
            Debug.LogError("Invalid Order: No steps assigned.");
            return;
        }

        // ✅ FINAL DISH DEBUG
        if (currentOrder.finalResult != null)
        {
            Debug.Log("🎯 Final Dish: " + currentOrder.finalResult.ingredientName);
        }

        // ✅ SHOW UI
        UIManager.Instance.ShowOrderPanel(currentOrder);
    }
    public void NextOrder()
    {
        currentOrderIndex++;

        // ✅ Save progress
        PlayerPrefs.SetInt(PLAYERPREF_ORDER_KEY, currentOrderIndex);
        PlayerPrefs.Save();

        if (currentOrderIndex >= orders.Count)
        {
            Debug.Log("🎉 All orders completed!");
            return;
        }

        currentOrder = orders[currentOrderIndex];
        currentStepIndex = 0;
        nextDebugTime = 0f;
        orderCompleted = false;

        if (currentOrder == null)
        {
            Debug.LogError("❌ Order is NULL!");
            return;
        }

        bool hasMerge = false;
        bool hasCook = false;
        if (currentOrder.steps != null)
        {
            foreach (var step in currentOrder.steps)
            {
                if (step == null) continue;
                if (step.action == OrderStepAction.Merge) hasMerge = true;
                if (step.action == OrderStepAction.Cook) hasCook = true;
            }
        }

        // ✅ RESET kitchen FIRST
        KitchenManager.Instance.ResetKitchen();

        // CookingManager cookingManager = FindObjectOfType<CookingManager>();
        //if (cookingManager != null)
        //    cookingManager.SetCookPlateActive(false);

        // 🔥 PLATE LOGIC (FIXED)
        // Only hide plate if it's PURE cooking (no merge at all)
        //if (hasCook && !hasMerge)
        //{
        //    SetPlateActive(false); // cooking only
        //}
        //else
        //{
        //    SetPlateActive(true); // merge OR complex recipes
        //}

        // ✅ DEBUG (UPDATED)
        if (hasMerge && hasCook)
        {
            Debug.Log("🧾 Order: Complex (Merge + Cook)");
        }
        else if (hasMerge)
        {
            Debug.Log("🧾 Order: Merge Only");
        }
        else if (hasCook)
        {
            Debug.Log("🍳 Order: Cook Only");
        }
        else
        {
            Debug.LogError("Invalid Order: No steps assigned.");
            return;
        }

        // ✅ FINAL DISH DEBUG
        if (currentOrder.finalResult != null)
        {
            Debug.Log("🎯 Final Dish: " + currentOrder.finalResult.ingredientName);
        }

        // ✅ SHOW UI
        UIManager.Instance.ShowOrderPanel(currentOrder);
    }

    public void TryAdvanceStep(IngredientData output)
    {
        if (currentOrder == null || currentOrder.steps == null || output == null) return;
        if (currentStepIndex < 0 || currentStepIndex >= currentOrder.steps.Count) return;

        OrderStepData currentStep = currentOrder.steps[currentStepIndex];
        if (currentStep == null || currentStep.output == null) return;

        if (currentStep.output == output)
        {
            currentStepIndex++;
            Debug.Log("[OrderStep] Advanced to index: " + currentStepIndex);
            DebugCurrentStepRequirement();

            if (currentStepIndex >= currentOrder.steps.Count)
            {
                CompleteOrderFromSteps(output);
            }
        }
    }

    private void CompleteOrderFromSteps(IngredientData lastOutput)
    {
        if (orderCompleted) return;
        orderCompleted = true;

        if (currentOrder == null) return;

        if (currentOrder.finalResult != null && lastOutput != currentOrder.finalResult)
        {
            Debug.LogWarning("[OrderStep] Steps finished, but last output does not match finalResult. Check OrderData finalResult.");
        }

        if (GameManager.Instance != null)
            GameManager.Instance.OnFinalRecipeReady();
        else
            Debug.LogError("[OrderStep] GameManager.Instance is null. Win panel cannot be shown.");
    }

    private void DebugCurrentStepRequirement()
    {
        if (currentOrder == null)
        {
            Debug.Log("[OrderStep] No current order.");
            return;
        }

        if (currentOrder.steps == null || currentOrder.steps.Count == 0)
        {
            Debug.Log("[OrderStep] Current order has no steps.");
            return;
        }

        if (currentStepIndex >= currentOrder.steps.Count)
        {
            string finalName = currentOrder.finalResult != null ? currentOrder.finalResult.ingredientName : "None";
            Debug.Log("[OrderStep] All steps completed. Final required: " + finalName);
            return;
        }

        OrderStepData step = currentOrder.steps[currentStepIndex];
        if (step == null)
        {
            Debug.Log("[OrderStep] Step " + currentStepIndex + " is null.");
            return;
        }

        string action = step.action.ToString();
        string station = step.station == CookingStationType.None ? "None" : step.station.ToString();
        string output = step.output != null ? step.output.ingredientName : "None";
        string inputs = "None";

        if (step.inputs != null && step.inputs.Count > 0)
        {
            List<string> names = new List<string>();
            foreach (var ing in step.inputs)
                names.Add(ing != null ? ing.ingredientName : "NullIngredient");
            inputs = string.Join(", ", names);
        }

        Debug.Log("[OrderStep] Index " + currentStepIndex + "/" + (currentOrder.steps.Count - 1) +
                  " | Action: " + action +
                  " | Inputs: [" + inputs + "]" +
                  " | Station: " + station +
                  " | Output: " + output);
    }
    public void CompleteCurrentOrder()
    {
        // Save NEXT order index (current + 1)
        PlayerPrefs.SetInt(PLAYERPREF_ORDER_KEY, currentOrderIndex + 1);
        PlayerPrefs.Save();

        Debug.Log("✅ Order Completed & Saved: " + (currentOrderIndex + 1));
    }
    //// 🔹 Reset full progress
    //public void ResetOrders()
    //{
    //    currentOrderIndex = -1;
    //    PlayerPrefs.DeleteKey(PLAYERPREF_ORDER_KEY);
    //    PlayerPrefs.Save();

    //    StartFirstOrder();
    //}

    // 🔹 OPTIONAL: Restart current order (after lose)
    public void RestartCurrentOrder()
    {
        currentOrderIndex--;
        Debug.Log("🚀 RestartCurrentOrder..." + currentOrderIndex);

        NextOrder();
    }
    void ShowMainMenuAtStart()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.mainMenuPanel.SetActive(true);
            UIManager.Instance.orderPanel.SetActive(false);
            UIManager.Instance.cookingPanel.SetActive(false);

        }
    }
}