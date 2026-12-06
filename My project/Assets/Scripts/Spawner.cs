using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] float cooldown = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (cooldown <= 0)
        {
            Instantiate(prefabToSpawn, transform.position , Quaternion.identity);

            cooldown = 1f;

        }
        cooldown -= Time.deltaTime;
    }
}
