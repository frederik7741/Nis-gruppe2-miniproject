using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxFactor; // 0 = far away, 1 = near

    private Vector3 previousCameraPosition;

    void Start()
    {
        previousCameraPosition = cameraTransform.position;
    }

    void Update()
    {
        Vector3 delta = cameraTransform.position - previousCameraPosition;
        transform.position += delta * parallaxFactor;
        previousCameraPosition = cameraTransform.position;
    }
}