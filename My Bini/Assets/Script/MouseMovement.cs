
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSensitivity = 100f;

    [Header("Camera Lock Settings")]
    public float cameraLockSpeed = 5f;

    private float xRotation = 0f;
    private float YRotation = 0f;

    private bool isCameraLocked = false;

    private Transform cameraTarget;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Jika kamera sedang terkunci ke obstacle
        if (isCameraLocked)
        {
            RotateTowardsTarget();
            return;
        }

        // Jangan gerakkan kamera saat mouse bebas
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        // Input mouse
        float mouseX = Input.GetAxis("Mouse X") *
                       mouseSensitivity * Time.deltaTime;

        float mouseY = Input.GetAxis("Mouse Y") *
                       mouseSensitivity * Time.deltaTime;

        // Rotasi vertikal
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Rotasi horizontal
        YRotation += mouseX;

        // Terapkan rotasi
        transform.localRotation = Quaternion.Euler(
            xRotation,
            YRotation,
            0f
        );
    }

    // Mengunci kamera ke arah obstacle
    public void LockCamera(Transform target)
    {
        if (target == null) return;

        cameraTarget = target;
        isCameraLocked = true;
    }

    // Memutar kamera menuju obstacle
    private void RotateTowardsTarget()
    {
        if (cameraTarget == null) return;

        Vector3 direction = cameraTarget.position -
                            transform.position;

        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction.normalized);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            cameraLockSpeed * Time.deltaTime
        );
    }

    // Mengembalikan kontrol kamera ke mouse
    public void UnlockCamera()
    {
        isCameraLocked = false;
        cameraTarget = null;

        Vector3 angles = transform.localEulerAngles;

        xRotation = angles.x;
        if (xRotation > 180f)
            xRotation -= 360f;

        YRotation = angles.y;
        if (YRotation > 180f)
            YRotation -= 360f;
    }
}
