using UnityEngine;

public class propeller : MonoBehaviour
{
    // rotation speed in degrees per second
    public float rotationSpeed = 1000f;
    // axis to rotate around in local space (default is forward)
    public Vector3 rotationAxis = Vector3.forward;
    // enable or disable spinning
    public bool spin = true;

    // Update is called once per frame
    void Update()
    {
        if (!spin) return;

        // rotate in local space for predictable behavior regardless of parent
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime, Space.Self);
    }
}
