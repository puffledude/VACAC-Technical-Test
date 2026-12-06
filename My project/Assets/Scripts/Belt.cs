using UnityEngine;

public class Belt : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{

    //}

    //// Update is called once per frame
    //void Update()
    //{

    //}
    [SerializeField] private float speed = 5f;


    private void OnCollisionEnter(Collision collision)
    {
        //Vector3 forward = this.transform.up;
        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = Vector3.zero;
    }

    private void OnCollisionStay(Collision collision)
    {
        if(collision.gameObject.CompareTag("Placeable")) return;
        Vector3 forward = this.transform.up;
        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
        if (rb != null) rb.AddForce(forward * speed, ForceMode.Force);
    }

}
