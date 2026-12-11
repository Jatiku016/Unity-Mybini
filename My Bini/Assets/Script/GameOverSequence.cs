
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[DefaultExecutionOrder(10000)]
public class GameOverSequence : MonoBehaviour
{
    [Header("Visual Effects")]
    public CanvasGroup bloodstain;
    public CanvasGroup blackOverlay;
    public CanvasGroup buttonsGroup;

    [Header("Buttons")]
    public GameObject skipButton;

    [Header("Narrator")]
    public AudioSource narrator;

    [Header("Animation Duration")]
    public float bloodFadeDuration = 1.2f;
    public float blackFadeDuration = 1.5f;
    public float buttonsFadeDuration = 0.5f;

    [Header("Scene Settings")]
    public string menuSceneName = "menu";

    private bool sequenceStarted = false;
    private bool skipRequested = false;
    private bool buttonsShown = false;

    public void PlaySequence()
    {
        if (sequenceStarted) return;

        sequenceStarted = true;
        gameObject.SetActive(true);

        // Unlock cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Pause gameplay
        Time.timeScale = 0f;

        // Reset visual states
        bloodstain.alpha = 0f;
        blackOverlay.alpha = 0f;
        buttonsGroup.alpha = 0f;

        buttonsGroup.interactable = false;
        buttonsGroup.blocksRaycasts = false;

        skipButton.SetActive(false);
        buttonsGroup.gameObject.SetActive(true);

        StartCoroutine(GameOverRoutine());
    }

    void LateUpdate()
    {
        if (!sequenceStarted) return;

        // Keep cursor visible during death scene
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    IEnumerator GameOverRoutine()
    {
        // 1. Bloodstain appears
        yield return StartCoroutine(
            Fade(bloodstain, 1f, bloodFadeDuration)
        );

        // 2. Fade to black
        yield return StartCoroutine(
            Fade(blackOverlay, 1f, blackFadeDuration)
        );

        // 3. Play narrator
        if (narrator != null && narrator.clip != null)
        {
            skipButton.SetActive(true);

            // Reset audio before playing
            narrator.Stop();
            narrator.time = 0f;
            narrator.loop = false;
            narrator.Play();

            // Wait until audio finishes or Skip is pressed
            while (narrator.isPlaying && !skipRequested)
            {
                yield return null;
            }

            narrator.Stop();
        }

        // 4. Hide Skip automatically
        skipButton.SetActive(false);

        // 5. Show Respawn and Back
        yield return StartCoroutine(ShowButtons());
    }

    IEnumerator Fade(
        CanvasGroup group,
        float targetAlpha,
        float duration)
    {
        float startAlpha = group.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            group.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                t
            );

            yield return null;
        }

        group.alpha = targetAlpha;
    }

    public void SkipNarration()
    {
        if (!sequenceStarted || buttonsShown) return;

        skipRequested = true;

        if (narrator != null && narrator.isPlaying)
            narrator.Stop();
    }

    IEnumerator ShowButtons()
    {
        if (buttonsShown) yield break;

        buttonsShown = true;

        buttonsGroup.alpha = 0f;

        yield return StartCoroutine(
            Fade(buttonsGroup, 1f, buttonsFadeDuration)
        );

        buttonsGroup.interactable = true;
        buttonsGroup.blocksRaycasts = true;
    }

    public void Respawn()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(menuSceneName);
    }
}
