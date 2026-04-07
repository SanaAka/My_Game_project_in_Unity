using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    // default speed lowered to be more manageable
    public float speed = 10.0f;
    public float rotationSpeed;
    public float verticalInput;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // get the user's vertical input
        verticalInput = Input.GetAxis("Vertical");

        // move the plane forward at a constant rate
        // move forward and multiply by Time.deltaTime for consistent speed
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // tilt the plane up/down only when the up/down arrow keys are pressed
        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.Rotate(Vector3.right * -rotationSpeed * Time.deltaTime);
        }
    }
}
