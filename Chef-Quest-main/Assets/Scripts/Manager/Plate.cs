using UnityEngine;

public class Plate : MonoBehaviour
{
    //private void OnTriggerEnter2D(Collider2D other)
    //{
    //    IngredientItem item = other.GetComponent<IngredientItem>();

    //    if (item != null)
    //    {
    //        Transform t = item.transform;

    //        // ✅ Correct parenting
    //        t.SetParent(transform, false);

    //        // ✅ Move to center
    //        t.position = transform.position;

    //        // ✅ Fix scale
    //        t.localScale = Vector3.one;

    //        // Lock dragging
    //        DragIngredient drag = item.GetComponent<DragIngredient>();
    //        if (drag != null)
    //        {
    //            drag.SetOnPlate(true);
    //        }
    //    }
    //}
}