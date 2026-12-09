
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DistanceProgress : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform startPoint;
    public Transform targetPoint;

    [Header("UI")]
    public Slider progressSlider;
    public TMP_Text distanceText;

    [Header("Settings")]
    public bool showRemainingDistance = true;

    private float totalDistance;

    void Start()
    {
        progressSlider.minValue = 0f;
        progressSlider.maxValue = 1f;

        Vector3 start = startPoint.position;
        Vector3 target = targetPoint.position;

        start.y = 0;
        target.y = 0;

        totalDistance = Vector3.Distance(start, target);

        if (totalDistance <= 0.001f)
        {
            Debug.LogError("Start Point dan Target Point terlalu dekat!");
            enabled = false;
        }
    }

    void Update()
    {
        UpdateProgress();
    }

    void UpdateProgress()
    {
        Vector3 start = startPoint.position;
        Vector3 target = targetPoint.position;
        Vector3 current = player.position;

        // Mengabaikan ketinggian player
        start.y = 0;
        target.y = 0;
        current.y = 0;

        Vector3 direction = target - start;

        // Menghitung progress berdasarkan posisi player
        float progress = Vector3.Dot(
            current - start,
            direction
        ) / direction.sqrMagnitude;

        progress = Mathf.Clamp01(progress);

        // Update Slider
        progressSlider.value = progress;

        // Menghitung jarak
        float remainingDistance =
            totalDistance * (1f - progress);

        float traveledDistance =
            totalDistance * progress;

        // Update teks jarak
        if (distanceText != null)
        {
            float distance = showRemainingDistance
                ? remainingDistance
                : traveledDistance;

            distanceText.text =
                Mathf.RoundToInt(distance) + " m";
        }
    }
}
