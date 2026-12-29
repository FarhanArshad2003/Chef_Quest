using UnityEngine;

public class CookingStationSpawner : MonoBehaviour
{
    

    public GameObject heatPrefab;
    public GameObject ovenPrefab;
    //public GameObject grillPrefab;
    public GameObject boilerPrefab;
    //public GameObject fryerPrefab;

    GameObject currentStation;

    public void SpawnStation(CookingStationType type)
    {
        //if (currentStation != null)
        //    Destroy(currentStation);

        if (type == CookingStationType.None)
            return;

        GameObject prefab = null;

        switch (type)
        {
            case CookingStationType.Heat:
                prefab = heatPrefab;
                break;

            case CookingStationType.Oven:
                prefab = ovenPrefab;
                break;

            //case CookingStationType.Grill:
            //    prefab = grillPrefab;
            //    break;

            case CookingStationType.Boiler:
                prefab = boilerPrefab;
                break;

                //case CookingStationType.Fryer:
                //    prefab = fryerPrefab;
                //    break;
        }

        //if (prefab != null)
        //{
        //    if (WorldSpaceCanvasSpawner.Instance != null)
        //        currentStation = WorldSpaceCanvasSpawner.Instance.SpawnOnCanvas(prefab, stationSpawnPoint.position, Quaternion.identity);
        //    else
        //        currentStation = Instantiate(prefab, stationSpawnPoint.position, Quaternion.identity);
        //}
    }
}