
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

        // 1. RESET SEMUA FALLING POLE
        FallingPole[] poles =
            FindObjectsByType<FallingPole>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (FallingPole pole in poles)
        {
            pole.ResetObstacle();
        }

        // 2. RESET SEMUA TRASHCAN
        TrashcanObstacle[] trashcans =
            FindObjectsByType<TrashcanObstacle>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (TrashcanObstacle trashcan in trashcans)
        {
            trashcan.ResetObstacle();
        }

        // 3. PINDAHKAN PLAYER KE CHECKPOINT
        CheckpointManager.Instance.RespawnPlayer(gameObject);

        // 4. RESET MOVEMENT
        PlayerMovement movement =
            GetComponent<PlayerMovement>();

        if (movement != null)
        {
            movement.ResetMovement();
            movement.enabled = true;
        }

        // 5. RESET KAMERA
        MouseMovement mouse =
            GetComponentInChildren<MouseMovement>(true);

        if (mouse != null)
        {
            mouse.ResetCameraAfterRespawn();
            mouse.enabled = true;
        }

        // 6. RESET STATUS KEMATIAN
        isDead = false;

        // 7. TUTUP GAME OVER
        if (gameOverSequence != null)
        {
            gameOverSequence.ResetSequence();
        }

        // 8. KUNCI CURSOR
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("PLAYER RESPAWNED!");
        Debug.Log("ALL OBSTACLES RESET!");
    }
}
