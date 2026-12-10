
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [Header("Game Over")]
    public GameObject gameOverPanel;

    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        // Matikan kontrol player
        CharacterController controller =
            GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        // Tampilkan Game Over
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Tampilkan cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Hentikan permainan
        Time.timeScale = 0f;

        Debug.Log("PLAYER DIED!");
    }
}
