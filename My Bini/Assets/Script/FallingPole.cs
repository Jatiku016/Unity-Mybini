
using UnityEngine;
using System.Collections;

public class FallingPole : MonoBehaviour
{
    [Header("Pole Settings")]
    public Transform polePivot;

    public float fallDuration = 0.7f;
    public float fallAngle = 90f;

    private bool hasFallen = false;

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
        // Menghitung arah player dari posisi tiang
        Vector3 direction = player.transform.position -
                            polePivot.position;

        // Mengabaikan perbedaan ketinggian
        direction.y = 0f;
        direction.Normalize();

        // Menghitung sumbu rotasi agar tiang jatuh ke player
        Vector3 fallAxis = Vector3.Cross(
            Vector3.up, direction
        ).normalized;

        Quaternion startRotation = polePivot.rotation;

        Quaternion targetRotation =
            Quaternion.AngleAxis(fallAngle, fallAxis)
            * startRotation;

        float elapsed = 0f;

        // Animasi tiang tumbang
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

        // Player mati
        PlayerDeath death =
            player.GetComponent<PlayerDeath>();

        if (death != null)
        {
            death.Die();
        }
    }
}
