using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dropper : MonoBehaviour
{
    private Rigidbody rb;
    private Renderer rend;  // To control the visibility
    private float dropInterval = 8f;   // Interval between each drop
    private float elapsedTime = 0f;    // Track elapsed time
    private bool isDropped = false;    // Track whether the object is dropped

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();

        rb.useGravity = false;    // Disable gravity at start
        rend.enabled = true;      // Ensure the dropper is visible at start
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;  // Update elapsed time

        // If the dropper hasn't dropped yet and time > 3 seconds
        if (!isDropped && Time.time > 3)
        {
            rb.useGravity = true;       // Enable gravity to make it drop
            isDropped = true;           // Mark it as dropped
        }

        // After the object has dropped, hide and reset it after the interval
        if (isDropped && elapsedTime >= dropInterval)
        {
            rb.useGravity = false;      // Disable gravity again
            rb.velocity = Vector3.zero; // Reset velocity to prevent continued falling
            rend.enabled = false;       // Hide the object
            ResetPosition();            // Move it back to its original position

            // Re-enable the object and make it drop again after another interval
            StartCoroutine(ReDrop());
            elapsedTime = 0f;           // Reset elapsed time for next cycle
            isDropped = false;          // Mark as not dropped
        }
    }

    // Coroutine to wait and re-enable the dropper after 5 seconds
    IEnumerator ReDrop()
    {
        yield return new WaitForSeconds(5f);
        rend.enabled = true;            // Show the object
        rb.useGravity = false;          // Disable gravity (ready for the next drop)
    }

    // Reset the dropper's position to its original location
    private void ResetPosition()
    {
        transform.position = new Vector3(transform.position.x, 10f, transform.position.z); // Example y-position
    }
}
