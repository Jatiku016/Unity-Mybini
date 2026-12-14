
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [Header("References")]
    public GameOverSequence gameOverSequence;

    private bool isDead = false;

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        PlayerMovement movement =
            GetComponent<PlayerMovement>();

        if (movement != null)
            movement.enabled = false;

        MouseMovement mouse =
            GetComponentInChildren<MouseMovement>(true);

        if (mouse != null)
            mouse.enabled = false;

        CharacterController controller =
            GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        if (gameOverSequence != null)
            gameOverSequence.PlaySequence();
        else
            Debug.LogError("GameOverSequence belum dihubungkan!");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("PLAYER DIED!");
    }

    public void Respawn()
    {
        if (!isDead) return;

        if (CheckpointManager.Instance == null)
        {
            Debug.LogError("CheckpointManager tidak ditemukan!");
            return;
        }

        // Pindahkan player ke checkpoint
        CheckpointManager.Instance.RespawnPlayer(gameObject);

        // Reset movement
        PlayerMovement movement =
            GetComponent<PlayerMovement>();

        if (movement != null)
        {
            movement.ResetMovement();
            movement.enabled = true;
        }

        // Reset kamera
        MouseMovement mouse =
            GetComponentInChildren<MouseMovement>(true);

        if (mouse != null)
        {
            mouse.ResetCameraAfterRespawn();
            mouse.enabled = true;
        }

        // Reset status kematian
        isDead = false;

        // Tutup Game Over
        if (gameOverSequence != null)
            gameOverSequence.ResetSequence();

        // Kunci cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("PLAYER RESPAWNED!");
    }
}
