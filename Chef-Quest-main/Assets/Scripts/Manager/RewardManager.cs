using UnityEngine;

public class RewardManager : MonoBehaviour
{
    public static RewardManager Instance;

    private const string PlayerCoinsKey = "PlayerCoins";

    void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// Give reward for completing the current order
    /// </summary>
    public void GiveReward(OrderData order)
    {
        if (order == null)
            return;

        int orderReward = order.reward;

        // ✅ Add reward to player prefs
        int totalCoins = PlayerPrefs.GetInt(PlayerCoinsKey, 0) + orderReward;
        PlayerPrefs.SetInt(PlayerCoinsKey, totalCoins);
        PlayerPrefs.Save();

        Debug.Log($"🎉 Order {order.orderNo} completed! Reward: {orderReward} coins");
        Debug.Log($"💰 Total coins: {totalCoins}");
    }

    /// <summary>
    /// Get current total coins
    /// </summary>
    public int GetCoins()
    {
        return PlayerPrefs.GetInt(PlayerCoinsKey, 0);
    }

    /// <summary>
    /// Reset coins (optional)
    /// </summary>
    public void ResetCoins()
    {
        PlayerPrefs.SetInt(PlayerCoinsKey, 0);
        PlayerPrefs.Save();
    }
}