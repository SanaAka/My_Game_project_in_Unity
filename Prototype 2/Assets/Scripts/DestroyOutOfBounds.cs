using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topBound = 30.0f;
    private float lowerBound = -10.0f;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // No initialization required for this script
    }

    // Update is called once per frame
    void Update()
    {
        // If object moves past the top boundary, destroy it
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }
        // If object moves past the lower boundary, log Game Over and destroy it
        else if (transform.position.z < lowerBound)
        {
            Debug.Log("Game Over!");
            Destroy(gameObject);
        }
    }
}

