using UnityEngine;
using UnityEngine.UI;
public class Collector : MonoBehaviour
{

    Manager manager;
    void Start()
    {
        manager = GameObject.Find("GameManager").GetComponent<Manager>();
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Physics"))
        {
            Destroy(collision.gameObject);
            manager.addScore(1);
        }
    }
}
