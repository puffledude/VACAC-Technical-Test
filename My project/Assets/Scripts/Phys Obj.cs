using UnityEngine;

public class PhysObj : MonoBehaviour
{
    [SerializeField] private float maxSpeed = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Rigidbody rb = this.GetComponent<Rigidbody>();
        //rb.maxLinearVelocity = maxSpeed;
    }


    // FixedUpdate is called once per physics step
    void FixedUpdate()
    {
        
    }
}
