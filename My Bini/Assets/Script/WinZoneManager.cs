using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using TMPro;

public class WinZoneManager : MonoBehaviour
{
    [Header("Player")]
    public string playerTag = "Player";

    [Header("Fade Settings")]
    public CanvasGroup fadePanel;
    public float fadeDuration = 2f;

    [Header("Cutscene Settings")]
    public VideoPlayer cutscenePlayer;
    public GameObject cutscenePanel;

    [Header("Statistics UI")]
    public CanvasGroup statisticsPanel;
    public TextMeshProUGUI completionTimeText;
    public TextMeshProUGUI deathCountText;

    // Statistik permainan
    private static float startTime;
    private static int deathCount = 0;
    private static bool runInitialized = false;

    private bool hasWon = false;
    private bool cutsceneFinished = false;

    // Inisialisasi statistik permainan
    private void Awake()
    {
        if (!runInitialized)
        {
            ResetRunStats();
        }

        if (fadePanel != null)
            fadePanel.alpha = 0f;

        if (statisticsPanel != null)
            statisticsPanel.gameObject.SetActive(false);

        if (cutscenePanel != null)
            cutscenePanel.SetActive(false);

        if (cutscenePlayer != null)
        {
            cutscenePlayer.playOnAwake = false;
            cutscenePlayer.loopPointReached += OnCutsceneFinished;
        }
    }

    private void OnDestroy()
    {
        if (cutscenePlayer != null)
        {
            cutscenePlayer.loopPointReached -= OnCutsceneFinished;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (hasWon) return;

        hasWon = true;

        StartCoroutine(WinSequence(other.gameObject));
    }

    private IEnumerator WinSequence(GameObject player)
    {
        // Matikan kontrol player
        PlayerMovement movement =
            player.GetComponent<PlayerMovement>();

        if (movement != null)
            movement.enabled = false;

        MouseMovement mouse =
            player.GetComponent<MouseMovement>();

        if (mouse != null)
            mouse.enabled = false;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        // Bebaskan cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Fade out
        yield return StartCoroutine(FadeToBlack());

        // Putar cutscene
        if (cutscenePlayer != null)
        {
            if (cutscenePanel != null)
                cutscenePanel.SetActive(true);

            cutscenePlayer.Play();

            // Tunggu sampai cutscene selesai
            yield return new WaitUntil(() => cutsceneFinished);

            cutscenePlayer.Stop();
        }

        // Sembunyikan cutscene
        if (cutscenePanel != null)
            cutscenePanel.SetActive(false);

        // Tampilkan statistik
        ShowStatistics();
    }

    private IEnumerator FadeToBlack()
    {
        if (fadePanel == null)
            yield break;

        fadePanel.gameObject.SetActive(true);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            fadePanel.alpha = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            yield return null;
        }

        fadePanel.alpha = 1f;
    }

    private void OnCutsceneFinished(VideoPlayer vp)
    {
        cutsceneFinished = true;
    }

    private void ShowStatistics()
    {
        // Hitung waktu penyelesaian
        float completionTime =
            Time.realtimeSinceStartup - startTime;

        int totalMinutes = Mathf.FloorToInt(
            completionTime / 60f
        );

        int totalSeconds = Mathf.FloorToInt(
            completionTime % 60f
        );

        int totalHours = Mathf.FloorToInt(
            completionTime / 3600f
        );

        // Format waktu
        string formattedTime;

        if (totalHours > 0)
        {
            formattedTime = string.Format(
                "{0:00}:{1:00}:{2:00}",
                totalHours,
                totalMinutes % 60,
                totalSeconds
            );
        }
        else
        {
            formattedTime = string.Format(
                "{0:00}:{1:00}",
                totalMinutes,
                totalSeconds
            );
        }

        // Masukkan statistik ke UI
        if (completionTimeText != null)
        {
            completionTimeText.text =
                "Completion Time: " + formattedTime;
        }

        if (deathCountText != null)
        {
            deathCountText.text =
                "Total Deaths: " + deathCount;
        }

        if (statisticsPanel != null)
        {
            statisticsPanel.gameObject.SetActive(true);
            statisticsPanel.alpha = 1f;
        }

        Debug.Log("GAME COMPLETED!");
        Debug.Log("Completion Time: " + formattedTime);
        Debug.Log("Total Deaths: " + deathCount);
    }

    // Dipanggil saat player mati
    public static void RegisterDeath()
    {
        deathCount++;
    }

    // Reset statistik saat memulai New Game
    public static void ResetRunStats()
    {
        startTime = Time.realtimeSinceStartup;
        deathCount = 0;
        runInitialized = true;
    }
}
