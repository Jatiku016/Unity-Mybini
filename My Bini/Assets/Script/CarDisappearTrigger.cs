
using System.Collections;
using UnityEngine;

public class CarDisappearTrigger : MonoBehaviour
{
    [Header("Player Settings")]
    public string playerTag = "Player";

    [Header("Car Settings")]
    public GameObject targetCar;

    [Header("Timer Settings")]
    public float disappearDelay = 120f;

    [Header("Narrator Audio")]
    public AudioSource narratorAudio;

    private bool isTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (isTriggered) return;

        isTriggered = true;

        Debug.Log("Player memasuki zona. Timer dimulai!");

        StartCoroutine(DisappearCar());
    }

    private IEnumerator DisappearCar()
    {
        Debug.Log("Timer mobil dimulai: " + disappearDelay + " detik.");

        // Tunggu selama 120 detik
        yield return new WaitForSeconds(disappearDelay);

        // Putar audio narrator
        if (narratorAudio != null)
        {
            narratorAudio.Play();

            Debug.Log("Narrator mulai berbicara!");
        }
        else
        {
            Debug.LogWarning("Narrator AudioSource belum diatur!");
        }

        // Hilangkan mobil
        if (targetCar != null)
        {
            targetCar.SetActive(false);

            Debug.Log("Mobil berhasil menghilang!");
        }
        else
        {
            Debug.LogWarning("Target Car belum diatur!");
        }
    }
}
