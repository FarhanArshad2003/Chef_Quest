using UnityEngine;

public class RecipeProgressManager : MonoBehaviour
{
    public static RecipeProgressManager Instance;

    public bool requireMerge;
    public bool requireCooking;

    bool mergeCompleted;
    bool cookingCompleted;

    void Awake()
    {
        Instance = this;
    }

    public void SetupRecipe(bool mergeNeeded, bool cookingNeeded)
    {
        requireMerge = mergeNeeded;
        requireCooking = cookingNeeded;

        mergeCompleted = false;
        cookingCompleted = false;
    }

    public void MergeDone()
    {
        mergeCompleted = true;
        CheckWin();
    }

    public void CookingDone()
    {
        cookingCompleted = true;
        CheckWin();
    }

    void CheckWin()
    {
        if ((!requireMerge || mergeCompleted) &&
            (!requireCooking || cookingCompleted))
        {
            GameManager.Instance.WinGame();
        }
    }
}