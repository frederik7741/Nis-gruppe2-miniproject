using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public float sensitivity = 0.1f; // Adjust to taste

    // Set the boundaries for camera movement
    public Vector2 minPosition; // Minimum x and y
    public Vector2 maxPosition; // Maximum x and y

    void Start()
    {
        // Hide the cursor and lock it to the center
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Get mouse movement
        float moveX = Input.GetAxis("Mouse X") * sensitivity;
        float moveY = Input.GetAxis("Mouse Y") * sensitivity;

        // Calculate new position
        Vector3 newPos = transform.position + new Vector3(moveX, moveY, 0f);

        // Clamp position to limits
        newPos.x = Mathf.Clamp(newPos.x, minPosition.x, maxPosition.x);
        newPos.y = Mathf.Clamp(newPos.y, minPosition.y, maxPosition.y);

        // Apply new position
        transform.position = newPos;
    }
}