
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    [Header("Video")]
    public VideoPlayer videoPlayer;

    [Header("Scene")]
    public string gameplayScene = "Gameplay";

    [Header("Loading Duration")]
    public float loadingDuration = 2.6f;

    private AsyncOperation loadingOperation;

    void Start()
    {
        StartCoroutine(PlayLoadingSequence());
    }

    IEnumerator PlayLoadingSequence()
    {
        // Aktifkan looping
        videoPlayer.isLooping = true;

        // Persiapkan video
        videoPlayer.Prepare();

        // Mulai loading Gameplay
        loadingOperation =
            SceneManager.LoadSceneAsync(gameplayScene);

        loadingOperation.allowSceneActivation = false;

        // Tunggu video siap
        while (!videoPlayer.isPrepared)
        {
            yield return null;
        }

        // Putar video
        videoPlayer.Play();

        // Mulai menghitung durasi loading
        float startTime = Time.realtimeSinceStartup;

        // Tunggu durasi loading dan kesiapan scene
        while (
            Time.realtimeSinceStartup - startTime < loadingDuration ||
            loadingOperation.progress < 0.9f
        )
        {
            yield return null;
        }

        // Hentikan video
        videoPlayer.Stop();

        // Masuk Gameplay
        loadingOperation.allowSceneActivation = true;
    }
}
