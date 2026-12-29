using System.Collections;
using UnityEngine;
using DG.Tweening;

public class CookingPanelAnimator : MonoBehaviour
{
    public RectTransform IngredientPanel;
    public RectTransform OrderPanel;
    public float duration = 0.4f;
    public float slideDistance = 1100f;
    [Tooltip("Seconds after order UI is shown before the order panel slides in.")]
    public float orderPanelSlideInDelay = 2f;

    private Vector2 ingredientOriginalMin;
    private Vector2 ingredientOriginalMax;
    private Vector2 orderOriginalMin;
    private Vector2 orderOriginalMax;

    private Tween tweenMin;
    private Tween tweenMax;
    private Coroutine orderSlideInDelayRoutine;

    private void Awake()
    {
        if (IngredientPanel != null)
        {
            ingredientOriginalMin = IngredientPanel.offsetMin;
            ingredientOriginalMax = IngredientPanel.offsetMax;
        }

        if (OrderPanel != null)
        {
            orderOriginalMin = OrderPanel.offsetMin;
            orderOriginalMax = OrderPanel.offsetMax;
        }
    }

    public void IngredientPanelSlideIn()
    {
        if (IngredientPanel == null) return;
        KillTweens();

        tweenMin = DOTween.To(() => IngredientPanel.offsetMin,
                              x => IngredientPanel.offsetMin = x,
                              ingredientOriginalMin,
                              duration);

        tweenMax = DOTween.To(() => IngredientPanel.offsetMax,
                              x => IngredientPanel.offsetMax = x,
                              ingredientOriginalMax,
                              duration);

        tweenMin.SetEase(Ease.OutBack);
        tweenMax.SetEase(Ease.OutBack);
    }

    public void OrderPanelSlideIn()
    {
        if (OrderPanel == null) return;
        KillTweens();

        tweenMin = DOTween.To(() => OrderPanel.offsetMin,
                              x => OrderPanel.offsetMin = x,
                              orderOriginalMin,
                              duration);

        tweenMax = DOTween.To(() => OrderPanel.offsetMax,
                              x => OrderPanel.offsetMax = x,
                              orderOriginalMax,
                              duration);

        tweenMin.SetEase(Ease.OutBack);
        tweenMax.SetEase(Ease.OutBack);
    }

    /// <summary>
    /// Places the order panel off-screen to the right (no animation). Call when showing order UI before delayed slide-in.
    /// </summary>
    public void OrderPanelSnapOffScreenRight()
    {
        if (OrderPanel == null) return;
        KillTweens();
        CancelOrderSlideInDelay();
        Vector2 targetMin = new Vector2(orderOriginalMin.x + slideDistance, orderOriginalMin.y);
        Vector2 targetMax = new Vector2(orderOriginalMax.x + slideDistance, orderOriginalMax.y);
        OrderPanel.offsetMin = targetMin;
        OrderPanel.offsetMax = targetMax;
    }

    /// <summary>
    /// Cancels any pending delayed slide-in, then starts <see cref="orderPanelSlideInDelay"/> wait before <see cref="OrderPanelSlideIn"/>.
    /// </summary>
    public void OrderPanelSlideInAfterDelay()
    {
        OrderPanelSlideInAfterDelay(orderPanelSlideInDelay);
    }

    public void OrderPanelSlideInAfterDelay(float delaySeconds)
    {
        if (OrderPanel == null) return;
        CancelOrderSlideInDelay();
        orderSlideInDelayRoutine = StartCoroutine(OrderPanelSlideInDelayedRoutine(delaySeconds));
    }

    public void CancelOrderSlideInDelay()
    {
        if (orderSlideInDelayRoutine != null)
        {
            StopCoroutine(orderSlideInDelayRoutine);
            orderSlideInDelayRoutine = null;
        }
    }

    private IEnumerator OrderPanelSlideInDelayedRoutine(float delaySeconds)
    {
        if (delaySeconds > 0f)
            yield return new WaitForSeconds(delaySeconds);
        orderSlideInDelayRoutine = null;
        OrderPanelSlideIn();
    }

    public void OrderPanelSlideOutRight()
    {
        if (OrderPanel == null) return;
        KillTweens();

        Vector2 targetMin = new Vector2(orderOriginalMin.x + slideDistance, orderOriginalMin.y);
        Vector2 targetMax = new Vector2(orderOriginalMax.x + slideDistance, orderOriginalMax.y);

        tweenMin = DOTween.To(() => OrderPanel.offsetMin,
                              x => OrderPanel.offsetMin = x,
                              targetMin,
                              duration);

        tweenMax = DOTween.To(() => OrderPanel.offsetMax,
                              x => OrderPanel.offsetMax = x,
                              targetMax,
                              duration);

        tweenMin.SetEase(Ease.InBack);
        tweenMax.SetEase(Ease.InBack);
    }

    public void IngredientPanelSlideOutRight()
    {
        if (IngredientPanel == null) return;
        KillTweens();

        Vector2 targetMin = new Vector2(ingredientOriginalMin.x + slideDistance, ingredientOriginalMin.y);
        Vector2 targetMax = new Vector2(ingredientOriginalMax.x + slideDistance, ingredientOriginalMax.y);

        tweenMin = DOTween.To(() => IngredientPanel.offsetMin,
                              x => IngredientPanel.offsetMin = x,
                              targetMin,
                              duration);

        tweenMax = DOTween.To(() => IngredientPanel.offsetMax,
                              x => IngredientPanel.offsetMax = x,
                              targetMax,
                              duration);

        tweenMin.SetEase(Ease.InBack);
        tweenMax.SetEase(Ease.InBack);
    }

    /// <summary>
    /// Snaps ingredient and order panels to their original layout and cancels a pending delayed order slide-in.
    /// Used when restarting or resetting scene flow.
    /// </summary>
    public void SlideIn()
    {
        CancelOrderSlideInDelay();
        KillTweens();
        if (IngredientPanel != null)
        {
            IngredientPanel.offsetMin = ingredientOriginalMin;
            IngredientPanel.offsetMax = ingredientOriginalMax;
        }
        if (OrderPanel != null)
        {
            OrderPanel.offsetMin = orderOriginalMin;
            OrderPanel.offsetMax = orderOriginalMax;
        }
    }

    private void KillTweens()
    {
        if (tweenMin != null && tweenMin.IsActive()) tweenMin.Kill();
        if (tweenMax != null && tweenMax.IsActive()) tweenMax.Kill();
    }
}
