using UnityEngine;
using UnityEngine.InputSystem;

public class Camera : MonoBehaviour


{
    [SerializeField] UnityEngine.Camera camera;
    [SerializeField] Vector3 startPos;
    [SerializeField] float speed = 5f;
    [SerializeField] int sprintmultiplyer = 2;

    InputAction moveAction;
    InputAction sprintAction;
    InputAction zoomIn;
    InputAction zoomOut;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera.transform.position = startPos;
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        zoomIn = InputSystem.actions.FindAction("ZoomIn");
        zoomOut = InputSystem.actions.FindAction("ZoomOut");
    }

    // Update is called once per frame
    void Update()
    {
       Vector2 moveInput = moveAction.ReadValue<Vector2>();
        //int sprintMultiplier = 1;
        Vector3 move = new Vector3(moveInput.x, moveInput.y,0 ) * speed * Time.unscaledDeltaTime;
        
        if (sprintAction.IsPressed())
        {
            move *= sprintmultiplyer;
        }
        float zoomInput = zoomIn.ReadValue<float>() - zoomOut.ReadValue<float>();
        move.z += zoomInput * speed * Time.unscaledDeltaTime;
        camera.transform.Translate(move);
    }
}
