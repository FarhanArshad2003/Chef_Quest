using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CookingManager : MonoBehaviour
{
    public IngredientPrefabDatabase prefabDatabase;
    public GameObject blackDishPrefab;
    public GameObject DishSpawnOnPan;
    public GameObject DishSpawnOnOtherStations;
    //public GameObject cookPlate;
    bool isCooking = false;
    private Coroutine cookCoroutine;
    private List<IngredientItem> ingredientsAtStation = new List<IngredientItem>();

    private CookingStation pendingStation;
    private readonly List<IngredientItem> pendingIngredients = new List<IngredientItem>();

    public void StartPendingStationCookingAnimation()
    {
        if (pendingStation == null) return;
        pendingStation.StartCookingAnimation();
    }

    public void StopPendingStationCookingAnimation()
    {
        if (pendingStation == null) return;
        pendingStation.StopCookingAnimation();
    }

    private void Awake()
    {
       // SetCookPlateActive(false);
    }

    //public void SetCookPlateActive(bool value)
    //{
    //    //if (cookPlate != null)
    //    //    cookPlate.SetActive(value);
    //}

    public void AddIngredientToStation(IngredientItem item, CookingStation station)
    {
        if (item == null) return;
        if (station != null && !IsValidIngredientForStation(item, station))
        {
            Vector3 badPos = DishSpawnOnPan.transform.position;
            SpawnManaged(blackDishPrefab, badPos);
            Destroy(item.gameObject); // keep station, remove wrong ingredient only
            GameManager.Instance.LoseGame();
            return;
        }
        
        if (ingredientsAtStation.Contains(item)) return;
        ingredientsAtStation.Add(item);
        TryCook(station);
    }

    public void QueueIngredientForStationCook(IngredientItem item, CookingStation station)
    {
        if (item == null || station == null) return;

        pendingStation = station;
        if (!pendingIngredients.Contains(item))
            pendingIngredients.Add(item);

        // Optional UX: snap ingredient to station position while waiting.
        if (station.stationType == CookingStationType.Heat)
        {
            item.transform.position = DishSpawnOnPan.transform.position;
        }
        else
        {
            item.transform.position = station.transform.position;
        }
       
        item.SetOnPan(true);
        DragIngredient drag = item.GetComponent<DragIngredient>();
        if (drag != null)
            drag.enabled = false;
       
        if (UIManager.Instance != null)
            UIManager.Instance.SetCookButtonForStation(station.stationType);
    }

    public void ExecutePendingCook()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasGameEnded)
            return;
        if (pendingStation == null || pendingIngredients.Count == 0) return;

        // Validate wrong/correct when player confirms cooking.
        for (int i = 0; i < pendingIngredients.Count; i++)
        {
            IngredientItem ing = pendingIngredients[i];
            if (ing == null) continue;

            if (!IsValidIngredientForStation(ing, pendingStation))
            {
                Vector3 badPos = pendingStation.transform.position;
                SpawnManaged(blackDishPrefab, badPos);
                Destroy(ing.gameObject); // keep station, remove wrong ingredient
                pendingIngredients.Clear();
                CheckPanState();
                pendingStation = null;

                if (UIManager.Instance != null)
                    UIManager.Instance.HideCookActionButton();

                GameManager.Instance.LoseGame();
                return;
            }
        }

        // Multi-input cook steps: fail if Cook is pressed without every required ingredient queued.
        if (!PendingIngredientsFormCompleteCookStep(pendingStation))
        {
            Vector3 badPos = pendingStation.transform.position;
            SpawnManaged(blackDishPrefab, badPos);
            for (int i = 0; i < pendingIngredients.Count; i++)
            {
                if (pendingIngredients[i] != null)
                    Destroy(pendingIngredients[i].gameObject);
            }
            pendingIngredients.Clear();
            CheckPanState();
            pendingStation = null;
            if (UIManager.Instance != null)
                UIManager.Instance.HideCookActionButton();
            GameManager.Instance.LoseGame();
            return;
        }

        for (int i = pendingIngredients.Count - 1; i >= 0; i--)
        {
            IngredientItem ing = pendingIngredients[i];
            if (ing == null) continue;
            AddIngredientToStation(ing, pendingStation);
        }

        pendingIngredients.Clear();
        CheckPanState();
        pendingStation = null;
        
        if (UIManager.Instance != null)
            UIManager.Instance.HideCookActionButton();
    }

    private void TryCook(CookingStation station)
    {
        if (isCooking) return;

        OrderData currentOrder = OrderManager.Instance.currentOrder;
        if (currentOrder == null || currentOrder.steps == null) return;

        foreach (var step in currentOrder.steps)
        {
            if (step == null || step.action != OrderStepAction.Cook || step.inputs == null || step.output == null)
                continue;

            bool stationMatches = step.station == CookingStationType.None
                ? station == null
                : (station != null && step.station == station.stationType);
            if (!stationMatches) continue;

            bool allPresent = true;

            foreach (var req in step.inputs)
            {
                bool found = ingredientsAtStation.Exists(i => i != null && i.ingredientData == req);
                if (!found)
                {
                    allPresent = false;
                    break;
                }
            }

            if (allPresent)
            {
                isCooking = true;
                List<IngredientItem> usedIngredients = new List<IngredientItem>(ingredientsAtStation);

                Vector3 cookPos = station != null
                    ? station.transform.position
                    : usedIngredients[0].transform.position;

                if (cookCoroutine != null)
                {
                    StopCoroutine(cookCoroutine);
                    cookCoroutine = null;
                }

                cookCoroutine = StartCoroutine(Cook(step, station, cookPos, usedIngredients));
                return;
            }
        }
    }

    IEnumerator Cook(OrderStepData step, CookingStation station, Vector3 pos, List<IngredientItem> usedIngredients)
    {
        foreach (var ing in usedIngredients)
        {
            ing.SetOnPan(false);
           
            if (ing != null)
                Destroy(ing.gameObject);
        }

        ingredientsAtStation.Clear();

        if (station != null)
        {
            // Move cook plate exactly where the stationary instrument was.
            Vector3 stationPos = station.transform.position;
            Quaternion stationRot = station.transform.rotation;

            //station.gameObject.SetActive(false);

            //if (cookPlate != null)
            //{
            //   // cookPlate.transform.SetPositionAndRotation(stationPos, stationRot);
            //    cookPlate.SetActive(true);
            //}
            //else
            //{
            //    SetCookPlateActive(true);
            //}
        }



        OrderData currentOrder = OrderManager.Instance.currentOrder;

        bool isWrong = false;

        if (currentOrder != null)
        {
            bool isFinal = (step.output == currentOrder.finalResult);
            bool isValidStep = IsOutputInOrderSteps(currentOrder, step.output);

            if (!isFinal && !isValidStep)
                isWrong = true;
        }

        // ❌ WRONG COOK
        if (isWrong)
        {
            SpawnManaged(blackDishPrefab, pos);
            GameManager.Instance.LoseGame();
            isCooking = false;
            cookCoroutine = null;
            yield break;
        }

        // ✅ SPAWN RESULT
        GameObject prefab = prefabDatabase.GetPrefab(step.output);
        Vector3 resultSpawnPos = DishSpawnOnPan.transform.position;

        if (prefab != null)
        {
            if(station != null)
            {
                if (station.stationType == CookingStationType.Heat)
                    resultSpawnPos = DishSpawnOnPan.transform.position;
                else
                    resultSpawnPos = DishSpawnOnOtherStations.transform.position;
            }
            else
            {
                resultSpawnPos = GetFinalProductSpawnOr(pos);
            }
            GameObject newObj = SpawnManaged(prefab, resultSpawnPos);
            Debug.Log("Cooking Manager");
            IngredientItem item = newObj.GetComponent<IngredientItem>();
            if (item != null)
            {
                item.isRecipe = true;
                item.SetOnPan(true);
            }
            DragIngredient drag = newObj.GetComponent<DragIngredient>();
            if (drag != null)
            {
                drag.SetOnPlate(false);
                drag.SetStartPosition(resultSpawnPos);
            }

            if (IngredientSpawnManager.Instance != null)
                IngredientSpawnManager.Instance.PlayIngredientSpawnPop(newObj.transform);
        }

        Debug.Log("Cooked: " + step.output.ingredientName);

        // 🎉 FINAL CHECK
        if (currentOrder != null && step.output == currentOrder.finalResult)
        {
            GameManager.Instance.OnFinalRecipeReady();
           // OrderManager.Instance.NextOrder();
        }
        else if (OrderManager.Instance != null)
        {
            OrderManager.Instance.TryAdvanceStep(step.output);
        }

        isCooking = false;
        cookCoroutine = null;
    }

    /// <summary>
    /// Stops cook coroutine, station cook FX, and pending cook queue (game over / time up).
    /// Does not execute <see cref="ExecutePendingCook"/>.
    /// </summary>
    public void StopCookingActivityForGameEnd()
    {
        if (cookCoroutine != null)
        {
            StopCoroutine(cookCoroutine);
            cookCoroutine = null;
        }
        isCooking = false;

        StopPendingStationCookingAnimation();

        for (int i = 0; i < pendingIngredients.Count; i++)
        {
            IngredientItem ing = pendingIngredients[i];
            if (ing == null) continue;
            DragIngredient drag = ing.GetComponent<DragIngredient>();
            if (drag != null) drag.enabled = true;
            ing.SetOnPan(false);
        }
        pendingIngredients.Clear();
        pendingStation = null;

        if (UIManager.Instance != null)
            UIManager.Instance.HideCookActionButton();
    }
    public void RemoveFromPending(IngredientItem item)
    {
        if (item == null) return;

        if (pendingIngredients.Contains(item))
        {
            pendingIngredients.Remove(item);

            // If no ingredients left → hide button
            if (pendingIngredients.Count == 0)
            {
                if (UIManager.Instance != null)
                    UIManager.Instance.HideCookActionButton();
            }
        }
    }
    private void CheckPanState()
    {
        if (pendingIngredients.Count == 0)
        {
            if (UIManager.Instance != null)
                UIManager.Instance.HideCookActionButton();
        }
    }
    private bool IsOutputInOrderSteps(OrderData order, IngredientData output)
    {
        if (order == null || order.steps == null) return false;
        foreach (var s in order.steps)
        {
            if (s != null && s.output == output) return true;
        }
        return false;
    }

    private bool IsValidIngredientForStation(IngredientItem item, CookingStation station)
    {
        if (item == null || item.ingredientData == null || station == null) return false;
        if (OrderManager.Instance == null || OrderManager.Instance.currentOrder == null) return false;

        List<OrderStepData> steps = OrderManager.Instance.currentOrder.steps;
        if (steps == null) return false;

        for (int i = 0; i < steps.Count; i++)
        {
            OrderStepData step = steps[i];
            if (step == null || step.action != OrderStepAction.Cook || step.inputs == null) continue;
            if (step.station != CookingStationType.None && step.station != station.stationType) continue;

            if (step.inputs.Contains(item.ingredientData))
                return true;
        }

        return false;
    }

    /// <summary>
    /// True if pending queue contains every input for at least one Cook step on this station.
    /// </summary>
    public bool PendingIngredientsFormCompleteCookStep(CookingStation station)
    {
        if (station == null || pendingIngredients.Count == 0) return false;
        OrderData order = OrderManager.Instance != null ? OrderManager.Instance.currentOrder : null;
        if (order == null || order.steps == null) return false;

        HashSet<IngredientData> have = new HashSet<IngredientData>();
        for (int i = 0; i < pendingIngredients.Count; i++)
        {
            IngredientItem p = pendingIngredients[i];
            if (p != null && p.ingredientData != null)
                have.Add(p.ingredientData);
        }

        foreach (OrderStepData step in order.steps)
        {
            if (step == null || step.action != OrderStepAction.Cook || step.inputs == null) continue;
            if (step.station != CookingStationType.None && step.station != station.stationType) continue;

            bool all = true;
            foreach (IngredientData req in step.inputs)
            {
                if (req == null || !have.Contains(req))
                {
                    all = false;
                    break;
                }
            }
            if (all) return true;
        }

        return false;
    }

    /// <summary>
    /// All cook-step inputs are present (pending + on station + this ingredient).
    /// </summary>
    public bool CookStepInputsSatisfiedForStationDrop(CookingStation station, IngredientData ingredient)
    {
        if (station == null || ingredient == null) return false;
        OrderData order = OrderManager.Instance != null ? OrderManager.Instance.currentOrder : null;
        if (order == null || order.steps == null) return false;

        HashSet<IngredientData> have = BuildHaveSetForStationDrop(ingredient);

        foreach (OrderStepData step in order.steps)
        {
            if (step == null || step.action != OrderStepAction.Cook || step.inputs == null) continue;
            if (step.station != CookingStationType.None && step.station != station.stationType) continue;
            if (!step.inputs.Contains(ingredient)) continue;

            if (CookStepAllInputsInSet(step, have))
                return true;
        }

        return false;
    }

    /// <summary>
    /// MergeManager: allow silent return on pan touch only if the full cook set is ready, or another input
    /// for the same cook step is already queued / on the station. Butter bread + pan with no cheese → false.
    /// </summary>
    public bool CookStationMergeSilentOk(CookingStation station, IngredientData ingredient)
    {
        if (station == null || ingredient == null) return false;
        OrderData order = OrderManager.Instance != null ? OrderManager.Instance.currentOrder : null;
        if (order == null || order.steps == null) return false;

        if (CookStepInputsSatisfiedForStationDrop(station, ingredient))
            return true;

        HashSet<IngredientData> already = BuildHaveSetForStationDrop(ingredient);
        already.Remove(ingredient);

        foreach (OrderStepData step in order.steps)
        {
            if (step == null || step.action != OrderStepAction.Cook || step.inputs == null) continue;
            if (step.station != CookingStationType.None && step.station != station.stationType) continue;
            if (!step.inputs.Contains(ingredient)) continue;

            foreach (IngredientData req in step.inputs)
            {
                if (req == null || req == ingredient) continue;
                if (already.Contains(req))
                    return true;
            }
        }

        return false;
    }

    HashSet<IngredientData> BuildHaveSetForStationDrop(IngredientData ingredient)
    {
        HashSet<IngredientData> have = new HashSet<IngredientData>();
        for (int i = 0; i < pendingIngredients.Count; i++)
        {
            IngredientItem p = pendingIngredients[i];
            if (p != null && p.ingredientData != null)
                have.Add(p.ingredientData);
        }
        for (int i = 0; i < ingredientsAtStation.Count; i++)
        {
            IngredientItem s = ingredientsAtStation[i];
            if (s != null && s.ingredientData != null)
                have.Add(s.ingredientData);
        }
        have.Add(ingredient);
        return have;
    }

    static bool CookStepAllInputsInSet(OrderStepData step, HashSet<IngredientData> have)
    {
        foreach (IngredientData req in step.inputs)
        {
            if (req == null || !have.Contains(req))
                return false;
        }
        return true;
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
}