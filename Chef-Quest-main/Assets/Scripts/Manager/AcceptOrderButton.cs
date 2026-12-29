using UnityEngine;

public class AcceptOrderButton : MonoBehaviour
{
    public CookingStationSpawner stationSpawner;

    public void OnClick()
    {
        SoundManager.Instance.PlayClick();
        var order = OrderManager.Instance.currentOrder;
        if(SoundManager.Instance != null)
            SoundManager.Instance.PlayClick();
        if (order == null)
        {
            Debug.LogError("❌ No order found!");
            return;
        }

        bool needMerge = false;
        bool needCook = false;

        if (order.steps != null && order.steps.Count > 0)
        {
            if (RecipeManager.Instance != null)
                RecipeManager.Instance.SetOrder(order);

            bool stationSpawned = false;
            foreach (var step in order.steps)
            {
                if (step == null) continue;
                if (step.action == OrderStepAction.Merge)
                    needMerge = true;

                if (step.action == OrderStepAction.Cook)
                {
                    needCook = true;
                    //if (!stationSpawned && step.station != CookingStationType.None && stationSpawner != null)
                    //{
                    //    stationSpawner.SpawnStation(step.station);
                    //    stationSpawned = true;
                    //}
                }
            }
        }

        // ❌ INVALID ORDER
        if (!needMerge && !needCook)
        {
            Debug.LogError("❌ Order has nothing to do!");
            return;
        }

        // ✅ PROGRESS SYSTEM
        if (RecipeProgressManager.Instance != null)
            RecipeProgressManager.Instance.SetupRecipe(needMerge, needCook);

        // ✅ OPEN COOKING PANEL
        UIManager.Instance.OpenCooking();

        if (GameManager.Instance != null)
            GameManager.Instance.StartOrderTimer(order.timer);

        Debug.Log("✅ Order Accepted");
    }
}