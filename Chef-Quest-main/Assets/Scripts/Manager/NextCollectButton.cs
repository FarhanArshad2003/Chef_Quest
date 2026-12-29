//using UnityEngine;
//using TMPro;
//using DG.Tweening;
//using System.Collections;

//public class NextCollectButton : MonoBehaviour
//{
//    public TMP_Text buttonText;

//    int stage = 0;

//    public RectTransform panelToMove;    // assign your panel here
//    public Transform targetPoint;        // assign the target point for the panel

//    public float moveDuration = 0.5f;    // time for DOTween animation
//    public Ease moveEase = Ease.OutBack; // easing type

//    public void OnClick()
//    {
//        IngredientSpawnManager manager = IngredientSpawnManager.Instance;

//        IngredientData a = manager.GetIngredient1();
//        IngredientData b = manager.GetIngredient2();

//        //if (a == null || b == null)
//        //{
//        //    Debug.Log("Please select both ingredients!");
//        //    return;
//        //}

//        Debug.Log("Selected: " + a.ingredientName + " + " + b.ingredientName);

//        StartCoroutine(PlayHand());
//    }
//    IEnumerator PlayHand() {
//        yield return new WaitForSeconds(0.5f);
//        GameManager.Instance.guideHandeForDishes.SetActive(true);

//    }
//}