using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingPanel;
    public GameObject orderPanel;
    public GameObject cookingPanel;

    [Header("Order UI")]
    public TMP_Text orderNo;
    public TMP_Text customerNameText;
    public TMP_Text recipeNameText;
    public TMP_Text rewardText;
    public TMP_Text cookingTimeText;
    

    [Header("Cooking UI")]
    public TMP_Text totalRewardText;
    public TMP_Text recipeNameInfo;

    [Header("Cook Action UI")]
    public Button cookActionButton;
   
    public GameObject cookingTimePanel;
    public Image cookingProgressGreen;
    
    public float cookCountdownSeconds = 10f;

    [Header("Deliver UI")]
    public Button deliverButton;
    

    
    public CookingPanelAnimator cookingPanelAnimator;
    public CookingManager cookingManager;
    private Coroutine cookCountdownRoutine;
  
    
    void Awake()
    {
        Instance = this;
    }
    private void Start()
    {

        UpdateRewardDisplay();
        if (cookingTimePanel != null)
            cookingTimePanel.SetActive(false);

        if (cookActionButton != null)
            cookActionButton.gameObject.SetActive(false);

        HideDeliverButton();
    }
    /// <summary>
    /// Show current order UI
    /// </summary>
    public void ShowOrderPanel(OrderData order)
    {
        orderPanel.SetActive(true);
        cookingPanel.SetActive(true);
        
        if (order == null)
        {
            Debug.LogError("❌ Order is NULL in UI!");
            return;
        }

        // ✅ Basic Info
        customerNameText.text =""+ order.customerName;
        orderNo.text = "Order #" + order.orderNo;
        rewardText.text = "" + order.reward.ToString();
        int minutes = Mathf.FloorToInt(order.timer / 60f);
        int seconds = Mathf.FloorToInt(order.timer % 60f);

        cookingTimeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        // Always show final dish for simple order flow.
        if (order.finalResult != null)
        {
            recipeNameText.text = "" +
    (string.IsNullOrWhiteSpace(order.dishName)
    ? order.finalResult.ingredientName
    : order.dishName);

            
        }
        else
        {
            recipeNameText.text = "Unknown Dish";
           
        }
        recipeNameInfo.text = "Order : " +
   (string.IsNullOrWhiteSpace(order.dishName)
   ? order.finalResult.ingredientName
   : order.dishName);
        // 🔹 Update total coins
        UpdateRewardDisplay();

        if (cookingPanelAnimator != null && cookingPanelAnimator.OrderPanel != null)
        {
            cookingPanelAnimator.OrderPanelSnapOffScreenRight();
            cookingPanelAnimator.OrderPanelSlideInAfterDelay();
        }
    }
   
    /// <summary>
    /// Switch to cooking panel
    /// </summary>
    public void OpenCooking()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayClick();
        if (cookingPanelAnimator != null)
            cookingPanelAnimator.CancelOrderSlideInDelay();
        orderPanel.SetActive(false);
        cookingPanel.SetActive(true);
     
    }

    public void SetCookButtonForStation(CookingStationType type)
    {
        

        if (cookActionButton != null)
            cookActionButton.gameObject.SetActive(true);

       
    }

    public void HideCookActionButton()
    {
        if (cookActionButton != null)
            cookActionButton.gameObject.SetActive(false);
    }

    /// <summary>
    /// Stops cook countdown UI, pending station FX, and queued cook (game over / time up).
    /// </summary>
    public void StopCookingDueToGameEnd()
    {
        if (cookCountdownRoutine != null)
        {
            StopCoroutine(cookCountdownRoutine);
            cookCountdownRoutine = null;
        }

        if (cookingTimePanel != null)
            cookingTimePanel.SetActive(false);

        if (cookingProgressGreen != null)
        {
            cookingProgressGreen.fillAmount = 0f;
            cookingProgressGreen.gameObject.SetActive(false);
        }

        CookingManager cm = cookingManager != null ? cookingManager : FindObjectOfType<CookingManager>();
        if (cm != null)
            cm.StopCookingActivityForGameEnd();

        HideCookActionButton();
    }

    public void ShowDeliverButton()
    {
        if (deliverButton != null)
            deliverButton.gameObject.SetActive(true);
    }

    public void HideDeliverButton()
    {
        if (deliverButton != null)
            deliverButton.gameObject.SetActive(false);
    }

    public void OnClickDeliver()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayClick();

        if (GameManager.Instance != null)
            GameManager.Instance.ConfirmDelivery();
    }

    public void OnClickCookAction()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayClick();
        cookingPanelAnimator.IngredientPanelSlideOutRight();
        if (cookCountdownRoutine != null)
            StopCoroutine(cookCountdownRoutine);

        // Start station animations while cook timer runs.
        if (cookingManager != null)
            cookingManager.StartPendingStationCookingAnimation();
        else
        {
            CookingManager cm = FindObjectOfType<CookingManager>();
            if (cm != null) cm.StartPendingStationCookingAnimation();
        }

        cookCountdownRoutine = StartCoroutine(CookCountdownThenExecute());
    }

    private IEnumerator CookCountdownThenExecute()
    {
        if (cookingTimePanel != null)
            cookingTimePanel.SetActive(true);

        if (cookingProgressGreen != null)
        {
            cookingProgressGreen.fillAmount = 0f;
            cookingProgressGreen.gameObject.SetActive(true);
        }

       

        float totalTime = Mathf.Max(0.1f, cookCountdownSeconds);
        float elapsed = 0f;

        while (elapsed < totalTime)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / totalTime);

            if (progress <= 1f)
            {
                // ✅ GREEN (0 → 75%)
                if (cookingProgressGreen != null)
                {
                    cookingProgressGreen.gameObject.SetActive(true);
                    cookingProgressGreen.fillAmount = progress; // 0 → 0.75
                }

                
            }
         

            yield return null;
        }

        // Final state
        if (cookingProgressGreen != null)
        {
            cookingProgressGreen.fillAmount = 1f; // final green portion
           
        }
     

        if (cookingTimePanel != null)
            cookingTimePanel.SetActive(false);

        // Stop station animations
        if (cookingManager != null)
            cookingManager.StopPendingStationCookingAnimation();

        HideCookActionButton();
        cookCountdownRoutine = null;

        if (GameManager.Instance != null && GameManager.Instance.HasGameEnded)
            yield break;

        bool canDeliver = GameManager.Instance != null && GameManager.Instance.canDeliver;
        if (!canDeliver && cookingPanelAnimator != null)
            cookingPanelAnimator.IngredientPanelSlideIn();
        
        if (cookingManager != null)
            cookingManager.ExecutePendingCook();
    }

    public void OnClickGetOrder()
    {
        SoundManager.Instance.PlayClick();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(false);
        
        // ✅ START ORDER HERE
        OrderManager.Instance.StartFirstOrder();
    }

    public void OnClickSetting()
    {
        SoundManager.Instance.PlayClick();
        //if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(true);
    }

    public void OnClickBackToMainMenuPanel()
    {
        SoundManager.Instance.PlayClick();
        if (settingPanel != null) settingPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    /// <summary>
    /// Update total reward (coins)
    /// </summary>
    public void UpdateRewardDisplay()
    {
        if (totalRewardText != null)
        {
            int totalCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
            totalRewardText.text = "" + totalCoins.ToString();
        }
    }
  
    /// <summary>
    /// OPTIONAL: Show step-by-step info (for debugging or future UI)
    /// </summary>
    public void DebugShowSteps(OrderData order)
    {
        if (order == null) return;

        Debug.Log("---- ORDER STEPS ----");
        if (order.steps != null)
        {
            foreach (var step in order.steps)
            {
                if (step == null || step.output == null) continue;
                Debug.Log(step.action + " -> " + step.output.ingredientName);
            }
        }

        Debug.Log("FINAL → " + order.finalResult.ingredientName);
    }
}