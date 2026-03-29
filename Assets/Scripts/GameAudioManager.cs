using UnityEngine;
using System.Collections;

public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager instance;

    [Header("Music Volume (1 - 10)")]
    [Range(1, 10)]
    public int musicVolumeLevel = 10;

    [Header("Fade Settings")]
    public float fadeOutDuration = 1f;

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;

    private const string MUSIC_VOLUME_KEY = "MusicVolumeLevel";
    private int lastAppliedVolumeLevel = -1;

    private bool musicLocked = false;
    private bool isStopping = false;

    void Awake()
    {
        // Singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("[GameAudioManager] No AudioSource found on this GameObject.");
            return;
        }

        // Force proper music settings
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound

        // Load saved volume
        musicVolumeLevel = PlayerPrefs.GetInt(MUSIC_VOLUME_KEY, 10);
        musicVolumeLevel = Mathf.Clamp(musicVolumeLevel, 1, 10);

        ApplyVolume(true);
    }

    void Start()
    {
        ApplyVolume(true);
    }

    void Update()
    {
        // If volume is changed in Inspector while game is running,
        // immediately apply it
        if (musicVolumeLevel != lastAppliedVolumeLevel)
        {
            ApplyVolume(true);
        }
    }

    private void ApplyVolume(bool savePreference = false)
    {
        if (audioSource == null) return;

        musicVolumeLevel = Mathf.Clamp(musicVolumeLevel, 1, 10);

        // Convert 1–10 into 0.1–1.0
        float convertedVolume = musicVolumeLevel / 10f;

        audioSource.volume = convertedVolume;
        lastAppliedVolumeLevel = musicVolumeLevel;

        if (savePreference)
        {
            PlayerPrefs.SetInt(MUSIC_VOLUME_KEY, musicVolumeLevel);
            PlayerPrefs.Save();
        }

        Debug.Log("[GameAudioManager] Music Volume Level: " + musicVolumeLevel +
                  " | AudioSource Volume: " + convertedVolume);
    }

    public void PlayMusic()
    {
        if (audioSource == null) return;

        // IMPORTANT: do not allow music to play after game over / finish
        if (musicLocked)
        {
            Debug.Log("[GameAudioManager] PlayMusic blocked because music is locked.");
            return;
        }

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        isStopping = false;

        ApplyVolume(false);

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void StopMusic()
    {
        if (audioSource == null) return;

        if (!audioSource.isPlaying) return;
        if (isStopping) return;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        isStopping = true;
        fadeCoroutine = StartCoroutine(FadeOut());
    }

    public void StopMusicImmediately()
    {
        if (audioSource == null) return;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        audioSource.Stop();
        isStopping = false;
        ApplyVolume(false);

        Debug.Log("[GameAudioManager] Music stopped immediately.");
    }

    // Call this on Game Over
    public void StopForGameOver()
    {
        if (audioSource == null) return;

        musicLocked = true;   // prevents PlayMusic() from starting again
        StopMusicImmediately();

        Debug.Log("[GameAudioManager] Music locked and stopped for Game Over.");
    }

    // Call this on Finish Level
    public void StopForLevelFinish()
    {
        if (audioSource == null) return;

        musicLocked = true;   // prevents PlayMusic() from starting again
        StopMusicImmediately();

        Debug.Log("[GameAudioManager] Music locked and stopped for Level Finish.");
    }

    // Call this only when starting a new level / menu and you want music allowed again
    public void UnlockMusic()
    {
        musicLocked = false;
        isStopping = false;
        ApplyVolume(false);

        Debug.Log("[GameAudioManager] Music unlocked.");
    }

    public void SetMusicVolume(int level)
    {
        musicVolumeLevel = Mathf.Clamp(level, 1, 10);
        ApplyVolume(true);
    }

    public int GetMusicVolume()
    {
        return musicVolumeLevel;
    }

    IEnumerator FadeOut()
    {
        if (audioSource == null)
        {
            fadeCoroutine = null;
            isStopping = false;
            yield break;
        }

        float duration = Mathf.Max(0.01f, fadeOutDuration);
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // still works if Time.timeScale = 0
            float t = elapsed / duration;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();

        ApplyVolume(false);
        fadeCoroutine = null;
        isStopping = false;
    }

    private void OnValidate()
    {
        musicVolumeLevel = Mathf.Clamp(musicVolumeLevel, 1, 10);
        fadeOutDuration = Mathf.Max(0.01f, fadeOutDuration);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource != null && Application.isPlaying)
        {
            float convertedVolume = musicVolumeLevel / 10f;
            audioSource.volume = convertedVolume;
            lastAppliedVolumeLevel = musicVolumeLevel;
        }
    }
}