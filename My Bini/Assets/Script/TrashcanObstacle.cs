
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
        // Hanya mendeteksi Player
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
        // Memainkan efek ledakan
        if (explosionEffect != null)
        {
            explosionEffect.Play();
        }

        // Memainkan suara ledakan
        if (explosionAudio != null)
        {
            explosionAudio.Play();
        }

        // Menunggu efek ledakan
        yield return new WaitForSeconds(deathDelay);

        // Mematikan player
        playerDeath.Die();

        // Menonaktifkan zona deteksi
        gameObject.SetActive(false);
    }
}
