using System;
using UnityEngine;
using System.Collections;

public class Manager : MonoBehaviour
{
    public AudioSource audioSource1;
    public AudioClip Audio_Clipboard1;
    
    [SerializeField] private GameObject target;            // Your target object
    [SerializeField] private Camera mainCamera;            // Drag your camera here
    [SerializeField] private MonoBehaviour cameraMovement; // Drag your camera movement script here
    [SerializeField] private float moveDuration = 0.5f;    // Smooth transition duration
    [SerializeField] private GameObject canvasUI;          // Drag your canvas or UI root here

    public bool cameraLocked = false;
    private Coroutine moveRoutine;

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            ToggleCameraLock();
            ToggleTarget();
        }
    }

    public void ToggleCameraLock()
    {
        cameraLocked = !cameraLocked;

        if (cameraLocked)
        {
            audioSource1.clip = Audio_Clipboard1;
            audioSource1.Play();
            
            // Disable camera movement
            if (cameraMovement != null)
                cameraMovement.enabled = false;

            // Hide canvas while moving
            if (canvasUI != null)
                canvasUI.SetActive(false);

            // Smoothly move camera to 0,0,-10
            if (mainCamera != null)
            {
                if (moveRoutine != null)
                    StopCoroutine(moveRoutine);

                moveRoutine = StartCoroutine(SmoothMoveCamera(
                    mainCamera.transform,
                    new Vector3(0f, 0f, -10f),
                    moveDuration
                ));
            }
        }
        else
        {
            // Enable camera movement again
            if (cameraMovement != null)
                cameraMovement.enabled = true;

            // Hide canvas again if unlocking
            if (canvasUI != null)
                canvasUI.SetActive(false);
        }
    }

    private void ToggleTarget()
    {
        if (target != null)
        {
            target.SetActive(!target.activeSelf);
        }
    }

    private IEnumerator SmoothMoveCamera(Transform cam, Vector3 targetPos, float duration)
    {
        Vector3 startPos = cam.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Smooth easing
            t = t * t * (3f - 2f * t);

            cam.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        cam.position = targetPos;

        // 👉 Camera reached 0,0,-10 → Show the canvas
        if (canvasUI != null)
            canvasUI.SetActive(true);
    }
}
