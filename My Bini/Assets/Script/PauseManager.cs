
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Pause UI")]
    public GameObject pausePanel;

    [Header("Background Music")]
    public AudioSource bgmSource;

    public static bool IsPaused { get; private set; }

    private bool isAltHeld;

    void Start()
    {
        pausePanel.SetActive(false);

        IsPaused = false;
        Time.timeScale = 1f;

        // Pastikan BGM berjalan saat game dimulai
        if (bgmSource != null)
        {
            bgmSource.UnPause();
        }

        LockCursor();
    }

    void Update()
    {
        // ESC untuk Pause / Resume
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused)
                ResumeGame();
            else
                PauseGame();
        }

        // ALT untuk membebaskan mouse sementara
        if (!IsPaused)
        {
            isAltHeld =
                Input.GetKey(KeyCode.LeftAlt) ||
                Input.GetKey(KeyCode.RightAlt);

            if (isAltHeld)
            {
                UnlockCursor();
            }
            else
            {
                LockCursor();
            }
        }
    }

    public void PauseGame()
    {
        IsPaused = true;

        pausePanel.SetActive(true);

        Time.timeScale = 0f;

        // Hentikan sementara BGM
        if (bgmSource != null)
        {
            bgmSource.Pause();
        }

        UnlockCursor();
    }

    public void ResumeGame()
    {
        IsPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1f;

        // Lanjutkan BGM dari posisi terakhir
        if (bgmSource != null)
        {
            bgmSource.UnPause();
        }

        LockCursor();
    }

    public void TogglePause()
    {
        if (IsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void BackToMenu()
    {
        // Kembalikan waktu game
        Time.timeScale = 1f;

        // Reset status pause
        IsPaused = false;

        // Hentikan BGM gameplay
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }

        // Bebaskan cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Pindah ke MainMenu
        SceneManager.LoadScene("menu");
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
