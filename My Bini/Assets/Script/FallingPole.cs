
using UnityEngine;
using System.Collections;

public class FallingPole : MonoBehaviour
{
    [Header("Pole Settings")]
    public Transform polePivot;

    public float fallDuration = 0.7f;
    public Vector3 fallRotation = new Vector3(0, 0, 85);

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
        Quaternion startRotation = polePivot.localRotation;

        Quaternion targetRotation =
            startRotation * Quaternion.Euler(fallRotation);

        float elapsed = 0f;

        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / fallDuration);

            polePivot.localRotation =
                Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        polePivot.localRotation = targetRotation;

        // Player terkena tiang
        PlayerDeath death = player.GetComponent<PlayerDeath>();

        if (death != null)
        {
            death.Die();
        }
    }
}
