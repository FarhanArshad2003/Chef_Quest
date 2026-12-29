using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject pausePanel;
    public GameObject timeUpPanel;


    [Header("Timer UI")]
    public TMP_Text timerText;

    public GameObject guideHandeForDishes;
    public GameObject infoText;
    [Header("Delay Settings")]
    public float panelDelay = 1f; // 1 second delay

    private bool timerRunning = false;
    private bool gameEnded = false;
    /// <summary>True after lose, time up, or win — gameplay should stop.</summary>
    public bool HasGameEnded => gameEnded;
    private bool isPaused = false;
    public bool canDeliver = false;
    private float timeRemaining = 0f;
    public CookingPanelAnimator panelAnimator;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        if (!timerRunning || gameEnded) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateTimerText();
            TriggerTimeoutLose();
            return;
        }

        UpdateTimerText();
    }

    public void StartOrderTimer(float seconds)
    {
        gameEnded = false;
        canDeliver = false;
        timeRemaining = Mathf.Max(0f, seconds);
        timerRunning = true;
        if (UIManager.Instance != null)
            UIManager.Instance.HideDeliverButton();
        UpdateTimerText();
    }

    public void StopOrderTimer()
    {
        timerRunning = false;
    }

    private void TriggerTimeoutLose()
    {
        if (gameEnded) return;
        timeUpsGame();
    }

    private void UpdateTimerText()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    /// <summary>
    /// Call this when player successfully finishes the recipe
    /// </summary>
    public void WinGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        timerRunning = false;
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayDeliver();
        if (OrderManager.Instance != null)
        {
            OrderManager.Instance.CompleteCurrentOrder();
        }
        StartCoroutine(ShowPanelWithDelay(winPanel));
    }

    public void OnFinalRecipeReady()
    {
        if (gameEnded) return;
        canDeliver = true;
        panelAnimator.IngredientPanelSlideOutRight();
        if (UIManager.Instance != null)
            UIManager.Instance.ShowDeliverButton();
    }

    public void ConfirmDelivery()
    {
        if (!canDeliver || gameEnded) return;

        canDeliver = false;
        if (UIManager.Instance != null)
            UIManager.Instance.HideDeliverButton();

        // Grant reward exactly when player confirms delivery.
        if (RewardManager.Instance != null && OrderManager.Instance != null)
        {
            RewardManager.Instance.GiveReward(OrderManager.Instance.currentOrder);
            if (UIManager.Instance != null)
                UIManager.Instance.UpdateRewardDisplay();
        }

        WinGame();
    }

    /// <summary>
    /// Call this when player fails the recipe
    /// </summary>
    public void LoseGame()
    {
        if (gameEnded) return;

        gameEnded = true;
        canDeliver = false;
        timerRunning = false;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.StopCookingDueToGameEnd();
            UIManager.Instance.HideDeliverButton();
        }
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayGameOver();
        StartCoroutine(ShowPanelWithDelay(losePanel));
    }
    public void timeUpsGame()
    {
        if (gameEnded) return;

        gameEnded = true;
        canDeliver = false;
        timerRunning = false;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.StopCookingDueToGameEnd();
            UIManager.Instance.HideDeliverButton();
        }
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayGameOver();
        StartCoroutine(ShowPanelWithDelay(timeUpPanel));
    }
    private IEnumerator ShowPanelWithDelay(GameObject panel)
    {
        yield return new WaitForSeconds(panelDelay);

        panel.SetActive(true);
    }

    /// <summary>
    /// Restart current order without reloading scene.
    /// </summary>
    public void RestartLevel()
    {
        SoundManager.Instance.PlayClick();
        ResetCookingPanelSlideState();
        Time.timeScale = 1f;
        isPaused = false;
        gameEnded = false;
        canDeliver = false;
        timerRunning = false;
        timeRemaining = 0f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if(timeUpPanel!=null) timeUpPanel.SetActive(false);
        if (UIManager.Instance != null) UIManager.Instance.HideDeliverButton();
        // Clear spawned ingredient references and kitchen objects.
        if (IngredientSpawnManager.Instance != null)
            IngredientSpawnManager.Instance.DiscardAll();

        // Restart same order data (without changing scene).
        if (OrderManager.Instance != null)
            OrderManager.Instance.RestartCurrentOrder();
        else
            Debug.LogError("OrderManager.Instance is null. Cannot restart current order.");
    }
    public void NextOrder()
    {
        SoundManager.Instance.PlayClick();
        ResetCookingPanelSlideState();
        canDeliver = false;
        if (UIManager.Instance != null) UIManager.Instance.HideDeliverButton();
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        StopOrderTimer();
        Debug.Log("🚀 NextOrder..." + OrderManager.Instance.currentOrderIndex);
        OrderManager.Instance.NextOrder();
    }

    public void PauseGame()
    {
        SoundManager.Instance.PlayClick();
        if (gameEnded || isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        SoundManager.Instance.PlayClick();
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void LoadMainMenu()
    {
        SoundManager.Instance.PlayClick();
        ResetCookingPanelSlideState();
        Time.timeScale = 1f;
        isPaused = false;


        SceneManager.LoadScene(1);
    }
    public void ToggleObject()
    {
        SoundManager.Instance.PlayClick();
        if (infoText != null)
        {
            infoText.SetActive(!infoText.activeSelf);
        }
    }

    private void ResetCookingPanelSlideState()
    {
        CookingPanelAnimator animator = panelAnimator;
        if (animator == null && UIManager.Instance != null)
            animator = UIManager.Instance.cookingPanelAnimator;

        if (animator != null)
            animator.SlideIn();
    }
}