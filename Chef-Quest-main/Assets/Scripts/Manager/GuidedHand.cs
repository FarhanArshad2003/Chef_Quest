using UnityEngine;
using DG.Tweening;

public class GuidedHand : MonoBehaviour
{
    public enum MoveDirection
    {
        Horizontal,
        Vertical
    }

    [Header("Movement Settings")]
    public MoveDirection direction = MoveDirection.Horizontal;

    public float distance = 150f;   // UI → use higher values (pixels)
    public float duration = 0.8f;   // speed (lower = faster)

    [Header("Loop Settings")]
    public int loopCount = -1;      // -1 = infinite
    public bool playOnStart = true;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;

        if (playOnStart)
            PlayAnimation();
    }

    public void PlayAnimation()
    {
        Vector3 target;

        if (direction == MoveDirection.Horizontal)
            target = startPos + Vector3.right * distance;
        else
            target = startPos + Vector3.up * distance;

        transform.DOLocalMove(target, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(loopCount, LoopType.Yoyo);
    }

    public void StopAnimation()
    {
        transform.DOKill();
        transform.localPosition = startPos;
    }
}