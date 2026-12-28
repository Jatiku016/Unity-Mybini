using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoclipTrap : MonoBehaviour
{
    [Header("Player")]
    public GameObject playerObject;          // Drag objek player
    public MonoBehaviour playerMovement;     // Drag komponen Player Movement
    public CharacterController controller;   // Drag komponen Character Controller
    public PlayerDeath playerDeath;          // Opsional: drag objek player (auto-cari jika kosong)

    [Header("Fall & Backroom")]
    public float startFallSpeed = 2f;
    public float fallAcceleration = 19.82f;
    public float fallDuration = 1f;          // Batasi dengan dt clamp agar jatuh tetap mulus
    public float exploreDuration = 5f;       // Lama eksplorasi sebelum Game Over

    [Header("Audio")]
    public AudioSource mainMusicSource;      // Cukup drag AudioManager (semua source aktif di objek ini akan di-pause)
    public AudioSource backroomMusicSource;  // Audio Source di objek Backroom Audio
    public bool stopBackroomOnGameOver = true;

    [Header("Opsional: Matikan Cahaya Luar")]
    public Light mainDirectionalLight;
    public GameObject backroomLights;        // Drag objek BackroomLights

    private bool triggered = false;
    private bool savedDirLightState = true;
    private bool dirLightChanged = false;
    private readonly List<AudioSource> pausedMainSources = new List<AudioSource>();
    private Coroutine trapRoutine;

    private void Awake()
    {
        if (backroomLights != null)
            backroomLights.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || playerObject == null || PlayerDeath.IsPlayerDead) return;
        if (other.gameObject != playerObject && !other.transform.IsChildOf(playerObject.transform))
            return;

        triggered = true;
        trapRoutine = StartCoroutine(BackroomSequence());
    }

    private IEnumerator BackroomSequence()
    {
        // 0. Ganti BGM ke audio Backroom
        SwitchToBackroomAudio();

        // 1. Matikan kontrol & collider sementara agar menembus aspal
        if (playerMovement != null) playerMovement.enabled = false;
        if (controller != null) controller.enabled = false;

        float elapsed = 0f;
        float currentSpeed = startFallSpeed;
        while (elapsed < fallDuration)
        {
            // Clamp dt supaya frame hitch tidak langsung menghabiskan durasi jatuh (anti-teleport)
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            currentSpeed += fallAcceleration * dt;
            playerObject.transform.position += Vector3.down * currentSpeed * dt;
            elapsed += dt;
            yield return null;
        }

        // 2. Nyalakan lampu Backroom & opsional matikan Directional Light saat sudah masuk
        if (backroomLights != null)
            backroomLights.SetActive(true);

        if (mainDirectionalLight != null && !dirLightChanged)
        {
            savedDirLightState = mainDirectionalLight.enabled;
            mainDirectionalLight.enabled = false;
            dirLightChanged = true;
        }

        // 3. Aktifkan kembali controller & gerak agar tertahan collider Backroom
        if (controller != null) controller.enabled = true;
        if (playerMovement != null) playerMovement.enabled = true;

        // 4. Pemain bebas jalan selama exploreDuration (5 detik)
        yield return new WaitForSeconds(exploreDuration);

        // 5. Hentikan audio Backroom agar tidak menabrak suara Narrator, lalu Die()
        if (stopBackroomOnGameOver && backroomMusicSource != null)
        {
            backroomMusicSource.Stop();
        }

        trapRoutine = null;

        PlayerDeath death = playerDeath != null
            ? playerDeath
            : playerObject.GetComponentInParent<PlayerDeath>();

        if (death != null)
        {
            death.Die();
        }
        else
        {
            Debug.LogError("[NoclipTrap] Komponen PlayerDeath tidak ditemukan!");
        }
    }

    private void SwitchToBackroomAudio()
    {
        pausedMainSources.Clear();

        if (mainMusicSource != null)
        {
            AudioSource[] sources = mainMusicSource.gameObject.GetComponents<AudioSource>();
            foreach (AudioSource src in sources)
            {
                if (src != null && src != backroomMusicSource && src.isPlaying)
                {
                    src.Pause();
                    pausedMainSources.Add(src);
                    string clipName = src.clip != null ? src.clip.name : "(non-AudioClip/null)";
                    Debug.Log($"[NoclipTrap] Pause audio: {clipName} pada {src.gameObject.name}");
                }
            }

            if (pausedMainSources.Count == 0)
            {
                Debug.LogWarning($"[NoclipTrap] Tidak ada AudioSource yang sedang diputar di {mainMusicSource.gameObject.name}");
            }
        }
        else
        {
            Debug.LogWarning("[NoclipTrap] Main Music Source belum diisi!");
        }

        if (backroomMusicSource != null)
        {
            if (!backroomMusicSource.isPlaying)
                backroomMusicSource.Play();

            string bgmName = backroomMusicSource.clip != null ? backroomMusicSource.clip.name : "(non-AudioClip/null)";
            Debug.Log($"[NoclipTrap] Backroom Audio -> clip:{bgmName}, active:{backroomMusicSource.gameObject.activeInHierarchy}, enabled:{backroomMusicSource.enabled}, mute:{backroomMusicSource.mute}, vol:{backroomMusicSource.volume}, spatialBlend:{backroomMusicSource.spatialBlend}, isPlaying:{backroomMusicSource.isPlaying}");
        }
        else
        {
            Debug.LogWarning("[NoclipTrap] Backroom Music Source belum diisi!");
        }
    }

    // Dipanggil oleh PlayerDeath.Respawn() saat respawn di Checkpoint
    public void ResetTrap()
    {
        if (trapRoutine != null)
        {
            StopCoroutine(trapRoutine);
            trapRoutine = null;
        }

        if (backroomMusicSource != null)
        {
            backroomMusicSource.Stop();
        }

        foreach (AudioSource src in pausedMainSources)
        {
            if (src != null)
                src.UnPause();
        }
        pausedMainSources.Clear();

        if (backroomLights != null)
            backroomLights.SetActive(false);

        if (mainDirectionalLight != null && dirLightChanged)
        {
            mainDirectionalLight.enabled = savedDirLightState;
            dirLightChanged = false;
        }

        triggered = false;
    }
}