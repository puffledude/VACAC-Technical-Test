using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class ItemPlacer : MonoBehaviour
{

    //[SerializeField] private GameObject activePrefab;
    [SerializeField] GameObject currentObject;
    [SerializeField] private Camera mainCamera;
    [SerializeField] RawImage rotationArrow;
    InputAction rotateLeft;
    InputAction rotateRight;
    InputAction delete;
    Vector3 objePrevPos;
    Quaternion objePrevRot;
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
        SetPhysicsState(currentObject, true);
    }

    private void SetPhysicsState(GameObject obj, bool held)
    {
        Rigidbody[] rigidbodies = obj.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody rigidbody in rigidbodies)
        {
            rigidbody.isKinematic = held;
            rigidbody.useGravity = !held;

            if (!held)
            {
                rigidbody.WakeUp();
            }
        }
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
                        GameObject hitobj = hit.collider.gameObject;
                        Transform parentTransform = hitobj.transform.parent;
                        SetCurrentObject(parentTransform.gameObject);
                        SetPhysicsState(currentObject, true);

                        objePrevPos = currentObject.transform.position;
                        objePrevRot = currentObject.transform.rotation;
                        currentObject.transform.rotation = Quaternion.identity;
                    }
                }
            }
            else if (currentObject != null)
            {

                // Place the object at the mouse position.
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    currentObject.transform.position = hit.point + new Vector3(0, 0.4f, 0);
                    SetPhysicsState(currentObject, false);

                    currentObject = null;
                    objePrevPos = Vector3.zero;
                    objePrevRot = Quaternion.identity;
                    rotationArrow.gameObject.transform.rotation = Quaternion.identity;
                }
            }

        }

        if (currentObject != null)
        {
            // Move the object to the mouse position.
            RaycastHit hit;
            rotationArrow.gameObject.transform.rotation = Quaternion.Euler(0, 0, -currentObject.transform.rotation.eulerAngles.y +180f);

            if (Physics.Raycast(ray, out hit))
            {
                currentObject.transform.position = hit.point + new Vector3(0, 0.4f, 0);
            }
            if (rotateLeft.IsPressed()&& cooldown <= 0f)
            {
                    currentObject.transform.parent.Rotate(Vector3.up, -90f);
                cooldown = 0.5f;
            }
            if (rotateRight.IsPressed()&& cooldown <= 0f)
            {
                
                    currentObject.transform.Rotate(Vector3.up, 90f);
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

    private void CancelPlacement()
    {
        if (currentObject != null)
        {
            if(objePrevPos == Vector3.zero)
            {
                Destroy(currentObject);
            }
            else
            {
                currentObject.transform.position = objePrevPos;
                currentObject = null;
            }
               
        }
    }
    public void Reset()
    {
        CancelPlacement();
    }
}
