using UnityEngine;

public class SpawnButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject prefabToSpawn;
    public GameObject itemPlacer;
    public Vector3 spawnAngle;
    public void SpawnPrefab()
    {
        if (prefabToSpawn != null)
        {
            GameObject spawnedObject = Instantiate(prefabToSpawn, Vector3.zero, Quaternion.Euler(spawnAngle));
            if (itemPlacer != null)
            {
                itemPlacer.GetComponent<ItemPlacer>().SetCurrentObject(spawnedObject);
            }
        }
    }


}
