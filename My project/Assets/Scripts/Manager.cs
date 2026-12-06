using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Manager : MonoBehaviour
{
    [SerializeField] bool simulating = false;
    float cooldown;
    int currentScore = 0;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] GameObject[] PlacementPieces;
    [SerializeField] GameObject[] SimulationPieces;
    [SerializeField] ItemPlacer itemPlacer;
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
        itemPlacer.gameObject.SetActive(true);
        foreach (GameObject piece in PlacementPieces)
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
        itemPlacer.Reset();
        itemPlacer.gameObject.SetActive(false);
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

    public void addScore(int score)
    {
        currentScore += score;
        scoreText.text = ("Collected: " + currentScore.ToString());
    }

    public void clearPhysics()
    {
        GameObject[] physicsObjects = GameObject.FindGameObjectsWithTag("Physics");
        foreach(GameObject obj in physicsObjects)
        {
            Destroy(obj);
        }
    }

    public void deleteAll()
    {
        clearPhysics();
        GameObject[] placeableObjects = GameObject.FindGameObjectsWithTag("Placeable");
        foreach(GameObject obj in placeableObjects)
        {
            Destroy(obj);
        }
    }
}
