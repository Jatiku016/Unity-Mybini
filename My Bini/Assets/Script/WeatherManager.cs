
using System.Collections;
using UnityEngine;

public enum WeatherType
{
    Normal,
    Drizzle,
    Storm
}

public class WeatherManager : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public Vector3 rainOffset = new Vector3(0, 10, 0);

    [Header("Rain Effects")]
    public ParticleSystem drizzleRain;
    public ParticleSystem stormRain;

    [Header("Lighting")]
    public Light sun;

    [Header("Skybox")]
    public Material normalSkybox;
    public Material drizzleSkybox;
    public Material stormSkybox;

    [Header("Weather Settings")]
    public float drizzleIntensity = 100f;
    public float stormIntensity = 700f;

    public float drizzleSunIntensity = 0.75f;
    public float stormSunIntensity = 0.4f;

    [Header("Fog")]
    public bool useFog = true;
    public float drizzleFogDensity = 0.005f;
    public float stormFogDensity = 0.015f;

    [Header("Transition")]
    public float transitionDuration = 3f;

    private float normalSunIntensity;
    private float currentDrizzle = 0f;
    private float currentStorm = 0f;
    private float currentFog = 0f;

    private Coroutine transitionRoutine;

    void Start()
    {
        // Simpan intensitas cahaya normal
        if (sun != null)
            normalSunIntensity = sun.intensity;

        // Persiapkan efek hujan
        PrepareRain(drizzleRain);
        PrepareRain(stormRain);

        // Simpan kondisi fog awal
        if (useFog && RenderSettings.fog)
            currentFog = RenderSettings.fogDensity;

        // Atur skybox awal
        if (normalSkybox != null)
        {
            RenderSettings.skybox = normalSkybox;
            DynamicGI.UpdateEnvironment();
        }
    }

    void LateUpdate()
    {
        // Hujan mengikuti posisi player
        if (player != null)
        {
            if (drizzleRain != null)
                drizzleRain.transform.position =
                    player.position + rainOffset;

            if (stormRain != null)
                stormRain.transform.position =
                    player.position + rainOffset;
        }
    }

    void PrepareRain(ParticleSystem rain)
    {
        if (rain == null) return;

        rain.Play();

        var emission = rain.emission;
        emission.rateOverTime = 0f;
    }

    void SetRainIntensity(
        ParticleSystem rain,
        float intensity
    )
    {
        if (rain == null) return;

        var emission = rain.emission;
        emission.rateOverTime = intensity;
    }

    // Mengganti Skybox berdasarkan cuaca
    void SetSkybox(WeatherType weather)
    {
        Material targetSkybox = null;

        switch (weather)
        {
            case WeatherType.Normal:
                targetSkybox = normalSkybox;
                break;

            case WeatherType.Drizzle:
                targetSkybox = drizzleSkybox;
                break;

            case WeatherType.Storm:
                targetSkybox = stormSkybox;
                break;
        }

        if (targetSkybox != null)
        {
            RenderSettings.skybox = targetSkybox;
            DynamicGI.UpdateEnvironment();
        }
    }

    // Dipanggil oleh WeatherZone
    public void SetWeather(WeatherType weather)
    {
        if (transitionRoutine != null)
            StopCoroutine(transitionRoutine);

        // Ganti Skybox
        SetSkybox(weather);

        // Mulai transisi cuaca
        transitionRoutine =
            StartCoroutine(ChangeWeather(weather));
    }

    IEnumerator ChangeWeather(WeatherType weather)
    {
        float targetDrizzle = 0f;
        float targetStorm = 0f;
        float targetSun = normalSunIntensity;
        float targetFog = 0f;

        switch (weather)
        {
            case WeatherType.Normal:
                break;

            case WeatherType.Drizzle:
                targetDrizzle = drizzleIntensity;

                targetSun = normalSunIntensity *
                            drizzleSunIntensity;

                targetFog = drizzleFogDensity;
                break;

            case WeatherType.Storm:
                targetStorm = stormIntensity;

                targetSun = normalSunIntensity *
                            stormSunIntensity;

                targetFog = stormFogDensity;
                break;
        }

        // Aktifkan fog jika diperlukan
        if (useFog && weather != WeatherType.Normal)
            RenderSettings.fog = true;

        float startDrizzle = currentDrizzle;
        float startStorm = currentStorm;

        float startSun = sun != null
            ? sun.intensity
            : 0f;

        float startFog = currentFog;

        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;

            float t = transitionDuration > 0f
                ? Mathf.Clamp01(elapsed / transitionDuration)
                : 1f;

            // Transisi intensitas hujan
            currentDrizzle = Mathf.Lerp(
                startDrizzle,
                targetDrizzle,
                t
            );

            currentStorm = Mathf.Lerp(
                startStorm,
                targetStorm,
                t
            );

            // Transisi Fog
            currentFog = Mathf.Lerp(
                startFog,
                targetFog,
                t
            );

            SetRainIntensity(
                drizzleRain,
                currentDrizzle
            );

            SetRainIntensity(
                stormRain,
                currentStorm
            );

            // Transisi cahaya matahari
            if (sun != null)
            {
                sun.intensity = Mathf.Lerp(
                    startSun,
                    targetSun,
                    t
                );
            }

            if (useFog)
                RenderSettings.fogDensity = currentFog;

            yield return null;
        }

        // Pastikan nilai akhir tepat
        currentDrizzle = targetDrizzle;
        currentStorm = targetStorm;
        currentFog = targetFog;

        SetRainIntensity(drizzleRain, currentDrizzle);
        SetRainIntensity(stormRain, currentStorm);

        if (sun != null)
            sun.intensity = targetSun;

        if (useFog)
        {
            RenderSettings.fogDensity = currentFog;

            if (weather == WeatherType.Normal)
                RenderSettings.fog = false;
        }

        transitionRoutine = null;

        Debug.Log("Cuaca berubah menjadi: " + weather);
    }
}
