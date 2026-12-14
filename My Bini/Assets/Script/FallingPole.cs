
using UnityEngine;
using System.Collections;

public class FallingPole : MonoBehaviour
{
    [Header("Pole Settings")]
    public Transform polePivot;
    public float fallDuration = 0.7f;
    public float fallAngle = 90f;

    [Header("Sound Effect")]
    public AudioSource audioSource;
    public AudioClip fallingSFX;

    private bool hasFallen = false;
    private Quaternion originalRotation;

    private void Awake()
    {
        if (polePivot != null)
        {
            originalRotation = polePivot.rotation;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasFallen) return;

        if (other.CompareTag("Player"))
        {
            hasFallen = true;
            StartCoroutine(FallAndKill(other.gameObject));
        }
    }

    IEnumerator FallAndKill(GameObject player)
    {
        if (audioSource != null && fallingSFX != null)
        {
            audioSource.PlayOneShot(fallingSFX);
        }

        Vector3 direction = player.transform.position -
                            polePivot.position;

        direction.y = 0f;
        direction.Normalize();

        Vector3 fallAxis = Vector3.Cross(
            Vector3.up, direction
        ).normalized;

        Quaternion startRotation = polePivot.rotation;

        Quaternion targetRotation =
            Quaternion.AngleAxis(fallAngle, fallAxis)
            * startRotation;

        float elapsed = 0f;

        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / fallDuration
            );

            polePivot.rotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                t
            );

            yield return null;
        }

        polePivot.rotation = targetRotation;

        Debug.Log("TIANG TUMBANG KE ARAH PLAYER!");

        PlayerDeath death =
            player.GetComponent<PlayerDeath>();

        if (death != null)
        {
            death.Die();
        }
    }

    // RESET OBSTACLE
    public void ResetObstacle()
    {
        StopAllCoroutines();

        hasFallen = false;

        if (polePivot != null)
        {
            polePivot.rotation = originalRotation;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
        }

        Debug.Log("FALLING POLE BERHASIL DI-RESET!");
    }
}
