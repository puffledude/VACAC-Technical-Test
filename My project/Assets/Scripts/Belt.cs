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


    private void OnCollisionStay(Collision collision)
    {
        Vector3 forward = this.transform.up;
        Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
        rb.AddForce(forward * 10f, ForceMode.Force);
    }

}
