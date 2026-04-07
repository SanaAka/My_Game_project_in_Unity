using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane;
    private Vector3 offset;
    // configurable offsets to place the camera beside the plane
    public float sideOffset = 8f;
    public float heightOffset = 3f;
    public bool followRight = true;
    public bool lookAtPlane = true;
    // allow using a fixed offset/rotation (useful for tutorial values)
    public bool useFixedTransform = true;
    public Vector3 fixedOffset = new Vector3(30f, 0f, 10f);
    public Vector3 fixedRotation = new Vector3(0f, -90f, 0f);

    // Start is called before the first frame update
    void Start()
    {
        // Try to auto-assign the plane if the reference wasn't set in the Inspector
        if (plane == null)
        {
            // common options: tagged "Player", named "Player", or named "Plane"
            plane = GameObject.FindWithTag("Player");
            if (plane == null)
                plane = GameObject.Find("Player");
            if (plane == null)
                plane = GameObject.Find("Plane");
        }

        if (plane == null)
        {
            Debug.LogError("FollowPlayerX: 'plane' is not assigned and could not be found in the scene.");
            return;
        }

        // calculate a default offset (will be updated every frame to stay beside the plane)
        offset = transform.position - plane.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (plane == null)
            return; // avoid throwing when plane is missing

        if (useFixedTransform)
        {
            transform.position = plane.transform.position + fixedOffset;
            transform.rotation = Quaternion.Euler(fixedRotation);
            return;
        }

        // compute a side + height offset relative to the plane so the camera sits beside it
        Vector3 sideDir = followRight ? plane.transform.right : -plane.transform.right;
        Vector3 desiredOffset = sideDir * sideOffset + Vector3.up * heightOffset;

        transform.position = plane.transform.position + desiredOffset;

        if (lookAtPlane)
            transform.LookAt(plane.transform);
    }
}
