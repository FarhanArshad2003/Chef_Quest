using UnityEngine;
using DG.Tweening;

public class PulseEffect : MonoBehaviour
{
    public RectTransform target;
    public float scaleUp = 1f;
    public float duration = 0.2f;

    private Vector3 originalScale;
    private Tween pulseTween;

    void Awake()
    {
        if (target == null)
            target = GetComponent<RectTransform>();

        originalScale = target.localScale;
    }

    void Start()
    {
        PlayPulse();
    }

    public void PlayPulse()
    {
        // Kill old tween if already running (important!)
        pulseTween?.Kill();

        target.localScale = originalScale;

        pulseTween = target.DOScale(originalScale * scaleUp, duration)
            .SetLoops(-1, LoopType.Yoyo) // 🔁 infinite loop
            .SetEase(Ease.InOutSine);
    }

    public void StopPulse()
    {
        pulseTween?.Kill();
        target.localScale = originalScale;
    }
}