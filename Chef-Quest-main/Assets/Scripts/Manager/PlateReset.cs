using UnityEngine;

public class PlateReset : MonoBehaviour
{
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    public void ResetPlate()
    {
        //gameObject.SetActive(true);
        //transform.position = startPos;

        //// remove all children (ingredients)
        //foreach (Transform child in transform)
        //{
        //    Destroy(child.gameObject);
        //}
    }
}