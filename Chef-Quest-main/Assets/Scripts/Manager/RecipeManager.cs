using UnityEngine;

public class RecipeManager : MonoBehaviour
{
    public static RecipeManager Instance;

    public OrderData currentOrder;

    void Awake()
    {
        Instance = this;
    }

    public void SetOrder(OrderData order)
    {
        currentOrder = order;

        if (order != null)
            Debug.Log("Selected Order: " + order.name);
    }
}