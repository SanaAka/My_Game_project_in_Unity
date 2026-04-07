using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject ObstarclePrefab;
    private float startDelay = 2.0f;
    private float repeatRate = 2.0f;
    private Vector3 spwanPos = new Vector3(25, 0, 0);
    private PlayerController playerControllerScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        //Instantiate(ObstarclePrefab, spwanPos, ObstarclePrefab.transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void SpawnObstacle()
    {
        if (playerControllerScript.gameOver == false) { 
            Instantiate(ObstarclePrefab, spwanPos, ObstarclePrefab.transform.rotation);
        }
            
    }
}
