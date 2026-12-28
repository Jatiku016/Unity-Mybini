
using UnityEngine;

public class CheckpointMarkerTrigger : MonoBehaviour
{
    [Header("Marker Reference")]
    public CheckpointMarker checkpointMarker;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (checkpointMarker != null)
        {
            checkpointMarker.HideMarker();
        }
    }
}