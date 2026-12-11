
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public GameOverSequence gameOverSequence;

    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        // Matikan pergerakan player
        PlayerMovement movement =
            GetComponent<PlayerMovement>();

        if (movement != null)
            movement.enabled = false;

        // Matikan kamera
        MouseMovement mouse =
            GetComponent<MouseMovement>();

        if (mouse != null)
            mouse.enabled = false;

        // Matikan Character Controller
        CharacterController controller =
            GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        // Jalankan Game Over Cinematic
        if (gameOverSequence != null)
        {
            gameOverSequence.PlaySequence();
        }
        else
        {
            Debug.LogError(
                "GameOverSequence belum dihubungkan!"
            );
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("PLAYER DIED!");
    }
}
