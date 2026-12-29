using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngredientCategoryUI : MonoBehaviour
{
    public IngredientDatabase database;
    public Transform content;
    public GameObject ingredientButtonPrefab;

    [Header("Category Buttons")]
    public List<Button> categoryButtons;

    [Header("Category Text Colors")]
    [Tooltip("Selected category text keeps normal color.")]
    public Color selectedTextColor = new Color32(0xD7, 0x93, 0x20, 0xFF);
    [Tooltip("Unselected category text uses this muted color.")]
    public Color unselectedTextColor = new Color(0.65f, 0.65f, 0.65f, 1f);

    private int currentSelectedIndex = -1;

    void Start()
    {
        // ✅ Select Protein by default (change index if needed)
        OpenCategory((int)IngredientCategory.Protein);
    }

    // 🔥 CALL THIS FROM BUTTON
    public void OpenCategory(int categoryIndex)
    {
        IngredientCategory selectedCategory = (IngredientCategory)categoryIndex;

        ShowIngredients(selectedCategory);
        HighlightButton(categoryIndex);
    }

    void ShowIngredients(IngredientCategory category)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        foreach (IngredientData ingredient in database.allIngredients)
        {
            if (ingredient.category == category && ingredient.state == IngredientState.Raw)
            {
                GameObject btn = Instantiate(ingredientButtonPrefab, content);

                IngredientUIButton ui = btn.GetComponent<IngredientUIButton>();
                if (ui != null)
                    ui.Setup(ingredient);
            }
        }
    }

    void HighlightButton(int index)
    {
        for (int i = 0; i < categoryButtons.Count; i++)
        {
            // Keep button background unchanged; only adjust label text color.
            TMP_Text tmpLabel = categoryButtons[i].GetComponentInChildren<TMP_Text>(true);
            if (tmpLabel != null)
            {
                tmpLabel.color = (i == index) ? selectedTextColor : unselectedTextColor;
            }
            else
            {
                Text legacyLabel = categoryButtons[i].GetComponentInChildren<Text>(true);
                if (legacyLabel != null)
                    legacyLabel.color = (i == index) ? selectedTextColor : unselectedTextColor;
            }
        }

        currentSelectedIndex = index;
    }
}