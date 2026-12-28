
using UnityEngine;

public class WeatherZoneTrigger : MonoBehaviour
{
    [Header("Weather Settings")]
    public WeatherManager weatherManager;
    public WeatherType weatherType;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (weatherManager == null)
        {
            Debug.LogWarning(
                "WeatherManager belum dihubungkan!"
            );
            return;
        }

        weatherManager.SetWeather(weatherType);

        Debug.Log("Player memasuki zona: " + weatherType);
    }
}