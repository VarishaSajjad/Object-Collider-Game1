using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private Color originalColor;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        originalColor = meshRenderer.material.color; 
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player")
        {
            meshRenderer.material.color = Color.red;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        // Reset the color when the object exits the collision
        meshRenderer.material.color = originalColor; 
    }
}
