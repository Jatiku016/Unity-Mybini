
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

    [Header("Checkpoint Data")]
    public Transform currentCheckpoint;
    public string checkpointName;

    [Header("Default Spawn")]
    public Transform defaultSpawnPoint;

    public bool HasCheckpoint => currentCheckpoint != null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SetCheckpoint(Transform checkpoint, string name)
    {
        currentCheckpoint = checkpoint;
        checkpointName = name;

        Debug.Log("Checkpoint tersimpan: " + name);
    }

    public void RespawnPlayer(GameObject player)
    {
        CharacterController controller =
            player.GetComponent<CharacterController>();

        Transform spawnPoint = HasCheckpoint
            ? currentCheckpoint
            : defaultSpawnPoint;

        if (spawnPoint == null)
        {
            Debug.LogError("Spawn point belum diatur!");
            return;
        }

        if (controller != null)
        {
            controller.enabled = false;
        }

        player.transform.SetPositionAndRotation(
            spawnPoint.position,
            spawnPoint.rotation
        );

        if (controller != null)
        {
            controller.enabled = true;
        }
    }

    public void ClearCheckpoint()
    {
        currentCheckpoint = null;
        checkpointName = "";
    }
}
