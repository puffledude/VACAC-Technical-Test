using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPlacer : MonoBehaviour
{

    //[SerializeField] private GameObject activePrefab;
    [SerializeField] GameObject currentObject;
    [SerializeField] private Camera mainCamera;
    InputAction rotateLeft;
    InputAction rotateRight;
    InputAction delete;
    float cooldown = 0.5f;
    // Update is called once per frame
    void Start()
    {
        rotateLeft = InputSystem.actions.FindAction("RotateL");
        rotateRight = InputSystem.actions.FindAction("RotateR");
        delete = InputSystem.actions.FindAction("Delete");
    }

    public void SetCurrentObject(GameObject obj)
    {
        if (currentObject != null)
        {
            Destroy(currentObject);
        }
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
            cooldown = 0.5f;
            if (currentObject == null)
            {
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    if (hit.collider.gameObject.CompareTag("Placeable"))
                    {
                        currentObject = hit.collider.gameObject;
                    }
                }
            }
            else if (currentObject != null)
            {

                // Place the object at the mouse position.
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    currentObject.transform.position = hit.point + new Vector3(0, 1, 0);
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
                //if (hit.collider.gameObject.CompareTag("Placeable"))
                //{
                    currentObject.transform.position = hit.point+new Vector3(0,1,0);
                //}
                //else
                //{
                //    currentObject.transform.position = hit.point;
                //}
                //cooldown = 0.5f;
            }
            if (rotateLeft.IsPressed()&& cooldown <= 0f)
            {
                currentObject.transform.Rotate(Vector3.forward, -90f);
                cooldown = 0.5f;
            }
            if (rotateRight.IsPressed()&& cooldown <= 0f)
            {
                currentObject.transform.Rotate(Vector3.forward, 90f);
                cooldown = 0.5f;
            }
            if (delete.IsPressed()&& cooldown <= 0f)
            {
                Destroy(currentObject);
                currentObject = null;
            }
        }
        cooldown -= Time.unscaledDeltaTime;
    }
}
