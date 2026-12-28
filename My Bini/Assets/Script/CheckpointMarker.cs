
using UnityEngine;

public class CheckpointMarker : MonoBehaviour
{
    [Header("Floating Settings")]
    public float floatHeight = 0.5f;
    public float floatSpeed = 2f;

    [Header("Rotation Settings")]
    public Vector3 rotationSpeed = new Vector3(0f, 60f, 0f);

    [Header("Pickup Sound")]
    public AudioSource sfxSource;
    public AudioClip pickupSFX;
    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    [Header("Marker Settings")]
    public bool hideOnCheckpoint = true;

    private Vector3 startPosition;
    private bool isCollected = false;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (isCollected) return;

        // Floating animation
        float newY = startPosition.y +
                     Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        transform.position = new Vector3(
            startPosition.x,
            newY,
            startPosition.z
        );

        // Rotation animation
        transform.Rotate(
            rotationSpeed * Time.deltaTime,
            Space.World
        );
    }

    public void HideMarker()
    {
        if (isCollected) return;

        isCollected = true;

        // Play pickup sound
        if (sfxSource != null && pickupSFX != null)
        {
            sfxSource.PlayOneShot(pickupSFX, sfxVolume);
        }

        // Hide marker
        if (hideOnCheckpoint)
        {
            gameObject.SetActive(false);
        }
    }

    public void ShowMarker()
    {
        isCollected = false;
        startPosition = transform.position;
        gameObject.SetActive(true);
    }
}
