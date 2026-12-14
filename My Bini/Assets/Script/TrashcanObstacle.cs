
using System.Collections;
using UnityEngine;

public class TrashcanObstacle : MonoBehaviour
{
    [Header("Explosion Effect")]
    public ParticleSystem explosionEffect;
    public AudioSource explosionAudio;

    [Header("Settings")]
    public float deathDelay = 0.3f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (hasTriggered) return;

        PlayerDeath playerDeath =
            other.GetComponentInParent<PlayerDeath>();

        if (playerDeath != null)
        {
            Debug.Log("PLAYER MENDEKATI TEMPAT SAMPAH!");

            hasTriggered = true;
            StartCoroutine(Explode(playerDeath));
        }
    }

    IEnumerator Explode(PlayerDeath playerDeath)
    {
        if (explosionEffect != null)
        {
            explosionEffect.Play();
        }

        if (explosionAudio != null)
        {
            explosionAudio.Play();
        }

        yield return new WaitForSeconds(deathDelay);

        playerDeath.Die();

        gameObject.SetActive(false);
    }

    // RESET OBSTACLE
    public void ResetObstacle()
    {
        StopAllCoroutines();

        hasTriggered = false;

        // Aktifkan kembali tempat sampah
        gameObject.SetActive(true);

        // Reset particle effect
        if (explosionEffect != null)
        {
            explosionEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        // Reset audio
        if (explosionAudio != null)
        {
            explosionAudio.Stop();
        }

        Debug.Log("TRASHCAN BERHASIL DI-RESET!");
    }
}
