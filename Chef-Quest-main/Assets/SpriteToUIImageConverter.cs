using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class SpriteToUIImageConverter : MonoBehaviour
{
    private void OnValidate()
    {
        // Get or add Image component
        Image img = GetComponent<Image>();
        if (img == null)
        {
            img = gameObject.AddComponent<Image>();
        }

        // Get SpriteRenderer
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        // Assign sprite if available
        if (sr.sprite != null)
        {
            img.sprite = sr.sprite;

            // ✅ Set native size
            img.SetNativeSize();
        }

        // Disable SpriteRenderer
        sr.enabled = false;
    }
}