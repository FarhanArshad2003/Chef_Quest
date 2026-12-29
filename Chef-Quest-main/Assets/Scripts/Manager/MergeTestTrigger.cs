using UnityEngine;


public class MergeTestTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Merge is handled on drop (DragIngredient.OnMouseUp), not on trigger enter.
        // Keeping this empty prevents auto-merge while dragging/holding.
    }
}