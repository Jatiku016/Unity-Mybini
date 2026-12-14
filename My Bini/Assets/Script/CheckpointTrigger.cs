
using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    public string checkpointName = "Checkpoint 1";

    private bool activated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.CompareTag("Player"))
        {
            activated = true;

            CheckpointManager.Instance.SetCheckpoint(
                transform,
                checkpointName
            );

            Debug.Log("CHECKPOINT AKTIF!");
        }
    }
}
