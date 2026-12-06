using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Manager : MonoBehaviour
{
    [SerializeField] bool simulating = false;
    float cooldown;
    [SerializeField] GameObject[] PlacementPieces;
    [SerializeField] GameObject[] SimulationPieces;
    InputAction pauseAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //PlacementPieces = GameObject.FindGameObjectsWithTag("Placement");
        //SimulationPieces = GameObject.FindGameObjectsWithTag("Simulation");
        pauseAction = InputSystem.actions.FindAction("Jump");
        cooldown = 1f;
        pauseSimulation();
    }

    // Update is called once per frame
    private void Update()
    {
        if(pauseAction.IsPressed() && cooldown <= 0f)
        {
            if (simulating)
            {
                pauseSimulation();
                simulating = false;
                cooldown = 1f;
            }
            else
            {
                resumeSimulation();
                simulating = true;
                cooldown = 1f;
            }
        }
        cooldown -= Time.unscaledDeltaTime;
    }

    private void pauseSimulation()
    {
        foreach(GameObject piece in PlacementPieces)
        {
            piece.SetActive(true);
        }
        foreach(GameObject piece in SimulationPieces)
        {
            piece.SetActive(false);
        }
        Time.timeScale = 0f;
    }

    private void resumeSimulation()
    {
        foreach(GameObject piece in PlacementPieces)
        {
            piece.SetActive(false);
        }
        foreach(GameObject piece in SimulationPieces)
        {
            piece.SetActive(true);
        }
        Time.timeScale = 1f;
    }
}
