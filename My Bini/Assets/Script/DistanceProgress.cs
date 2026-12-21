
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DistanceProgress : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform startPoint;
    public Transform targetPoint;

    [Header("Route Waypoints")]
    [Tooltip("Isi titik-titik jalan secara berurutan dari awal sampai akhir.")]
    public Transform[] intermediatePoints;

    [Header("UI")]
    public Slider progressSlider;
    public TMP_Text distanceText;

    [Header("Settings")]
    public bool showRemainingDistance = true;

    private Vector3[] pathPoints;
    private float[] segmentLengths;
    private float[] cumulativeDistances;

    private float totalDistance;

    void Start()
    {
        if (!BuildRoute())
        {
            enabled = false;
            return;
        }

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 1f;
        progressSlider.value = 0f;
    }

    bool BuildRoute()
    {
        if (player == null || startPoint == null ||
            targetPoint == null || progressSlider == null)
        {
            Debug.LogError("Reference DistanceProgress belum lengkap!");
            return false;
        }

        // Susun jalur: Start -> Waypoints -> Target
        pathPoints = new Vector3[intermediatePoints.Length + 2];

        pathPoints[0] = startPoint.position;

        for (int i = 0; i < intermediatePoints.Length; i++)
        {
            if (intermediatePoints[i] == null)
            {
                Debug.LogError("Waypoint ke-" + i + " belum diisi!");
                return false;
            }

            pathPoints[i + 1] = intermediatePoints[i].position;
        }

        pathPoints[pathPoints.Length - 1] = targetPoint.position;

        segmentLengths = new float[pathPoints.Length - 1];
        cumulativeDistances = new float[pathPoints.Length];

        totalDistance = 0f;

        // Hitung panjang setiap segmen jalan
        for (int i = 0; i < segmentLengths.Length; i++)
        {
            segmentLengths[i] = Vector3.Distance(
                Flatten(pathPoints[i]),
                Flatten(pathPoints[i + 1])
            );

            totalDistance += segmentLengths[i];
            cumulativeDistances[i + 1] = totalDistance;
        }

        if (totalDistance <= 0.001f)
        {
            Debug.LogError("Total panjang jalur terlalu pendek!");
            return false;
        }

        return true;
    }

    void Update()
    {
        UpdateProgress();
    }

    void UpdateProgress()
    {
        Vector3 current = Flatten(player.position);

        float closestDistance = float.MaxValue;
        float progressDistance = 0f;

        // Cari segmen jalan yang paling dekat dengan player
        for (int i = 0; i < segmentLengths.Length; i++)
        {
            Vector3 a = Flatten(pathPoints[i]);
            Vector3 b = Flatten(pathPoints[i + 1]);

            Vector3 segment = b - a;

            float t = 0f;

            if (segment.sqrMagnitude > 0.001f)
            {
                t = Mathf.Clamp01(
                    Vector3.Dot(current - a, segment) /
                    segment.sqrMagnitude
                );
            }

            Vector3 closestPoint = a + segment * t;

            float distance = (current - closestPoint).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;

                progressDistance =
                    cumulativeDistances[i] +
                    segmentLengths[i] * t;
            }
        }

        float progress = Mathf.Clamp01(
            progressDistance / totalDistance
        );

        progressSlider.value = progress;

        float distanceValue = showRemainingDistance
            ? totalDistance - progressDistance
            : progressDistance;

        if (distanceText != null)
        {
            distanceText.text =
                Mathf.RoundToInt(distanceValue) + " m";
        }
    }

    Vector3 Flatten(Vector3 position)
    {
        position.y = 0f;
        return position;
    }
}