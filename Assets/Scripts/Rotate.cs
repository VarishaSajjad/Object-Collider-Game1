using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    private float spinDuration = 3f;   // Duration to spin (3 seconds)
    private float stopDuration = 3f;   // Duration to stop (3 seconds)
    private float elapsedTime = 0f;    // Elapsed time
    private bool isSpinning = true;    // Track whether the spinner is rotating
    private Quaternion originalRotation; // Store the original rotation

    void Start()
    {
        // Store the original rotation of the spinner when the game starts
        originalRotation = transform.rotation;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime; // Increment elapsed time

        if (isSpinning)
        {
            // Rotate the spinner while it's spinning
            transform.Rotate(0, 10, 0);

            // Stop rotating after the spin duration
            if (elapsedTime >= spinDuration)
            {
                isSpinning = false;    // Stop spinning
                elapsedTime = 0f;      // Reset elapsed time

                // Reset the rotation to the original position
                transform.rotation = originalRotation;
            }
        }
        else
        {
            // After stopDuration, start spinning again
            if (elapsedTime >= stopDuration)
            {
                isSpinning = true;     // Start spinning again
                elapsedTime = 0f;      // Reset elapsed time
            }
        }
    }
}
