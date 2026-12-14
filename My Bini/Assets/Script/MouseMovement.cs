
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
        // Camera lock ke obstacle
        if (isCameraLocked)
        {
            RotateTowardsTarget();
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX = Input.GetAxis("Mouse X") *
                       mouseSensitivity * Time.deltaTime;

        float mouseY = Input.GetAxis("Mouse Y") *
                       mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        YRotation += mouseX;

        transform.localRotation = Quaternion.Euler(
            xRotation,
            YRotation,
            0f
        );
    }

    // Lock kamera ke obstacle
    public void LockCamera(Transform target)
    {
        if (target == null) return;

        cameraTarget = target;
        isCameraLocked = true;
    }

    // Arahkan kamera ke obstacle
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

    // Kembalikan kontrol kamera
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

    // RESET KAMERA SETELAH RESPAWN
    public void ResetCameraAfterRespawn()
    {
        // Hapus target obstacle
        cameraTarget = null;

        // Matikan camera lock
        isCameraLocked = false;

        // Reset sudut kamera
        xRotation = 0f;
        YRotation = 0f;

        // Kembali ke arah depan player
        transform.localRotation = Quaternion.identity;

        Debug.Log("CAMERA RESET AFTER RESPAWN!");
    }
}
