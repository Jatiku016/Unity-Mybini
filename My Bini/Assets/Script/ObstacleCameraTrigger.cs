
using UnityEngine;
using System.Collections;

public class ObstacleCameraTrigger : MonoBehaviour
{
    [Header("Camera Settings")]
    public Transform lookTarget;

    public float lockDuration = 0f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            MouseMovement mouse =
                other.GetComponentInChildren<MouseMovement>(true);

            if (mouse != null)
            {
                hasTriggered = true;

                mouse.LockCamera(
                    lookTarget != null ? lookTarget : transform
                );

                // Jika lockDuration lebih dari 0,
                // kamera akan kembali normal setelah durasi tersebut.
                if (lockDuration > 0f)
                {
                    StartCoroutine(UnlockAfterDuration(mouse));
                }
            }
            else
            {
                Debug.LogWarning(
                    "MouseMovement tidak ditemukan pada Player!"
                );
            }
        }
    }

    IEnumerator UnlockAfterDuration(MouseMovement mouse)
    {
        yield return new WaitForSeconds(lockDuration);

        if (mouse != null)
        {
            mouse.UnlockCamera();
        }
    }
}
