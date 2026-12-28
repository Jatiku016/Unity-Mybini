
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

    [Header("Weather Audio")]
    public AudioSource drizzleRainAudio;
    public AudioSource drizzleWindAudio;
    public AudioSource stormRainAudio;
    public AudioSource stormWindAudio;

    [Header("Audio Volume")]
    [Range(0f, 1f)]
    public float drizzleRainVolume = 0.35f;

    [Range(0f, 1f)]
    public float drizzleWindVolume = 0.2f;

    [Range(0f, 1f)]
    public float stormRainVolume = 0.8f;

    [Range(0f, 1f)]
    public float stormWindVolume = 0.7f;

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

    private float currentDrizzleRainAudio = 0f;
    private float currentDrizzleWindAudio = 0f;
    private float currentStormRainAudio = 0f;
    private float currentStormWindAudio = 0f;

    private Coroutine transitionRoutine;

    void Start()
    {
        if (sun != null)
            normalSunIntensity = sun.intensity;

        PrepareRain(drizzleRain);
        PrepareRain(stormRain);

        PrepareAudio(drizzleRainAudio);
        PrepareAudio(drizzleWindAudio);
        PrepareAudio(stormRainAudio);
        PrepareAudio(stormWindAudio);

        if (useFog && RenderSettings.fog)
            currentFog = RenderSettings.fogDensity;

        if (normalSkybox != null)
        {
            RenderSettings.skybox = normalSkybox;
            DynamicGI.UpdateEnvironment();
        }
    }

    void LateUpdate()
    {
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

    void PrepareAudio(AudioSource audio)
    {
        if (audio == null) return;

        audio.playOnAwake = false;
        audio.loop = true;
        audio.volume = 0f;
    }

    void SetRainIntensity(
        ParticleSystem rain,
        float intensity)
    {
        if (rain == null) return;

        var emission = rain.emission;
        emission.rateOverTime = intensity;
    }

    void SetAudioVolume(
        AudioSource audio,
        float volume)
    {
        if (audio == null) return;

        if (volume > 0f && !audio.isPlaying)
            audio.Play();

        audio.volume = volume;

        if (volume <= 0f && audio.isPlaying)
            audio.Stop();
    }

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

    public void SetWeather(WeatherType weather)
    {
        if (transitionRoutine != null)
            StopCoroutine(transitionRoutine);

        SetSkybox(weather);

        transitionRoutine =
            StartCoroutine(ChangeWeather(weather));
    }

    IEnumerator ChangeWeather(WeatherType weather)
    {
        float targetDrizzle = 0f;
        float targetStorm = 0f;
        float targetSun = normalSunIntensity;
        float targetFog = 0f;

        float targetDrizzleRainAudio = 0f;
        float targetDrizzleWindAudio = 0f;
        float targetStormRainAudio = 0f;
        float targetStormWindAudio = 0f;

        switch (weather)
        {
            case WeatherType.Normal:
                break;

            case WeatherType.Drizzle:

                targetDrizzle = drizzleIntensity;

                targetSun = normalSunIntensity *
                            drizzleSunIntensity;

                targetFog = drizzleFogDensity;

                targetDrizzleRainAudio =
                    drizzleRainVolume;

                targetDrizzleWindAudio =
                    drizzleWindVolume;

                break;

            case WeatherType.Storm:

                targetStorm = stormIntensity;

                targetSun = normalSunIntensity *
                            stormSunIntensity;

                targetFog = stormFogDensity;

                targetStormRainAudio =
                    stormRainVolume;

                targetStormWindAudio =
                    stormWindVolume;

                break;
        }

        if (useFog && weather != WeatherType.Normal)
            RenderSettings.fog = true;

        float startDrizzle = currentDrizzle;
        float startStorm = currentStorm;

        float startSun = sun != null
            ? sun.intensity
            : 0f;

        float startFog = currentFog;

        float startDrizzleRainAudio =
            currentDrizzleRainAudio;

        float startDrizzleWindAudio =
            currentDrizzleWindAudio;

        float startStormRainAudio =
            currentStormRainAudio;

        float startStormWindAudio =
            currentStormWindAudio;

        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;

            float t = transitionDuration > 0f
                ? Mathf.Clamp01(
                    elapsed / transitionDuration)
                : 1f;

            currentDrizzle = Mathf.Lerp(
                startDrizzle, targetDrizzle, t);

            currentStorm = Mathf.Lerp(
                startStorm, targetStorm, t);

            currentFog = Mathf.Lerp(
                startFog, targetFog, t);

            currentDrizzleRainAudio = Mathf.Lerp(
                startDrizzleRainAudio,
                targetDrizzleRainAudio, t);

            currentDrizzleWindAudio = Mathf.Lerp(
                startDrizzleWindAudio,
                targetDrizzleWindAudio, t);

            currentStormRainAudio = Mathf.Lerp(
                startStormRainAudio,
                targetStormRainAudio, t);

            currentStormWindAudio = Mathf.Lerp(
                startStormWindAudio,
                targetStormWindAudio, t);

            SetRainIntensity(
                drizzleRain, currentDrizzle);

            SetRainIntensity(
                stormRain, currentStorm);

            SetAudioVolume(
                drizzleRainAudio,
                currentDrizzleRainAudio);

            SetAudioVolume(
                drizzleWindAudio,
                currentDrizzleWindAudio);

            SetAudioVolume(
                stormRainAudio,
                currentStormRainAudio);

            SetAudioVolume(
                stormWindAudio,
                currentStormWindAudio);

            if (sun != null)
            {
                sun.intensity = Mathf.Lerp(
                    startSun, targetSun, t);
            }

            if (useFog)
                RenderSettings.fogDensity = currentFog;

            yield return null;
        }

        currentDrizzle = targetDrizzle;
        currentStorm = targetStorm;
        currentFog = targetFog;

        currentDrizzleRainAudio =
            targetDrizzleRainAudio;

        currentDrizzleWindAudio =
            targetDrizzleWindAudio;

        currentStormRainAudio =
            targetStormRainAudio;

        currentStormWindAudio =
            targetStormWindAudio;

        SetRainIntensity(drizzleRain, currentDrizzle);
        SetRainIntensity(stormRain, currentStorm);

        SetAudioVolume(
            drizzleRainAudio,
            currentDrizzleRainAudio);

        SetAudioVolume(
            drizzleWindAudio,
            currentDrizzleWindAudio);

        SetAudioVolume(
            stormRainAudio,
            currentStormRainAudio);

        SetAudioVolume(
            stormWindAudio,
            currentStormWindAudio);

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
