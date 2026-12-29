using System.Collections.Generic;
using UnityEngine;

public class CookingStation : MonoBehaviour
{
    public CookingStationType stationType;

    [Header("Station Animations")]
    [Tooltip("If empty, CookingStation will auto-find all Animator components in children (including inactive).")]
    public Animator[] animatorsToControl;

    [Tooltip("If true, StartCookingAnimation() calls Rebind() so the animation always starts from the beginning.")]
    public bool rebindOnStart = true;

    [Header("Start Behaviour")]
    [Tooltip("If true, animators are frozen (speed=0) on Awake so they don't play before cooking starts.")]
    public bool freezeAnimatorsOnStart = true;

    private Animator[] cachedAnimators;

    private void Awake()
    {
        CacheAnimators();
        if (freezeAnimatorsOnStart)
            StopCookingAnimation();
    }

    private void OnEnable()
    {
        // Handles case where the station starts inactive.
        CacheAnimators();
        if (freezeAnimatorsOnStart)
            StopCookingAnimation();
    }

    private void CacheAnimators()
    {
        var list = new List<Animator>();

        if (animatorsToControl != null && animatorsToControl.Length > 0)
        {
            for (int i = 0; i < animatorsToControl.Length; i++)
            {
                if (animatorsToControl[i] != null && !list.Contains(animatorsToControl[i]))
                    list.Add(animatorsToControl[i]);
            }
        }

        if (list.Count == 0)
        {
            // Auto-find all animators under this station.
            Animator[] found = GetComponentsInChildren<Animator>(true);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && !list.Contains(found[i]))
                    list.Add(found[i]);
            }
        }

        cachedAnimators = list.ToArray();
    }

    public void StartCookingAnimation()
    {
        if (cachedAnimators == null || cachedAnimators.Length == 0)
            CacheAnimators();

        if (cachedAnimators == null || cachedAnimators.Length == 0)
            return;

        for (int i = 0; i < cachedAnimators.Length; i++)
        {
            Animator a = cachedAnimators[i];
            if (a == null) continue;

            a.speed = 1f;

            if (rebindOnStart)
            {
                // Reset to beginning of the controller/default state.
                a.Rebind();
                a.Update(0f);
            }
        }
    }

    public void StopCookingAnimation()
    {
        if (cachedAnimators == null || cachedAnimators.Length == 0)
            CacheAnimators();

        if (cachedAnimators == null || cachedAnimators.Length == 0)
            return;

        for (int i = 0; i < cachedAnimators.Length; i++)
        {
            Animator a = cachedAnimators[i];
            if (a == null) continue;

            a.Play(0, 0, 0f); // 👈 force first frame
           // a.Update(0f);     // 👈 apply instantly
            a.speed = 0f;     // 👈 freeze
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Cooking is handled by drop flow in DragIngredient.OnMouseUp().
        // Keeping this empty prevents spawned result colliders from re-triggering station logic.
    }
}