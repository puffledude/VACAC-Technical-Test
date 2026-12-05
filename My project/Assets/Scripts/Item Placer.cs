using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPlacer : MonoBehaviour
{

    //[SerializeField] private GameObject activePrefab;
    private GameObject currentObject;
    [SerializeField] private Camera mainCamera;
    InputAction rotateLeft;
    InputAction rotateRight;

    // Update is called once per frame
    void Start()
    {
        rotateLeft = InputSystem.actions.FindAction("RotateL");
        rotateRight = InputSystem.actions.FindAction("RotateR");
    }

    public void SetCurrentObject(GameObject obj)
    {
        currentObject = obj;
    }

    void Update()
    {
        // Raycast mouse position to world position.
        // If no active prefab, but the mouse is over an object, select the object.
        // If there is an active prefab, place the prefab at the mouse position.
        Ray ray = UnityEngine.Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (currentObject == null)
            {
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    currentObject = hit.collider.gameObject;
                }
            }
            if (currentObject != null)
            {
                // Place the object at the mouse position.
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    currentObject.transform.position = hit.point;
                    currentObject = null;
                }
            }

        }

        if (currentObject != null)
        {
            // Move the object to the mouse position.
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                currentObject.transform.position = hit.point;
            }
            if (rotateLeft.IsPressed())
            {
                currentObject.transform.Rotate(Vector3.up, -90f);
            }
            if (rotateRight.IsPressed())
            {
                currentObject.transform.Rotate(Vector3.up, 90f);
            }
        }
    }
}
