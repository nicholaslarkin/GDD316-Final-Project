using UnityEngine;

public class SkyboxRotator : MonoBehaviour
{
    public Transform mainCamera;
    public float xRotationSpeed = 5f;
    private float currentRotation = 0f;

    void LateUpdate()
    {
        currentRotation += xRotationSpeed * Time.deltaTime;
        // Apply the main camera's rotation, then offset it around the X-axis
        transform.rotation = mainCamera.rotation * Quaternion.Euler(0f, currentRotation, 0f);
    }
}
