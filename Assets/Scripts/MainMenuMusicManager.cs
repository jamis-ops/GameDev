using UnityEngine;

public class MainMenuMusicManager : MonoBehaviour
{
    public static MainMenuMusicManager instance;

    [Header("Music Settings")]
    public AudioClip backgroundMusic;
    [Range(0f, 1f)] public float defaultVolume = 0.7f;
    public bool playOnStart = true;
    public bool loopMusic = true;

    private AudioSource audioSource;
    private const string MusicVolumeKey = "MainMenuMusicVolume";

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = loopMusic;
        audioSource.spatialBlend = 0f; // 2D music
        audioSource.clip = backgroundMusic;

        float savedVolume = PlayerPrefs.GetFloat(MusicVolumeKey, defaultVolume);
        audioSource.volume = savedVolume;
    }

    private void Start()
    {
        if (playOnStart)
        {
            PlayMusic();
        }
    }

    public void PlayMusic()
    {
        if (backgroundMusic == null)
        {
            Debug.LogWarning("[MainMenuMusicManager] No background music assigned.");
            return;
        }

        if (audioSource == null)
        {
            Debug.LogWarning("[MainMenuMusicManager] No AudioSource found.");
            return;
        }

        if (audioSource.clip != backgroundMusic)
        {
            audioSource.clip = backgroundMusic;
        }

        audioSource.loop = loopMusic;

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void StopMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    public void SetVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        if (audioSource != null)
        {
            audioSource.volume = volume;
        }

        PlayerPrefs.SetFloat(MusicVolumeKey, volume);
        PlayerPrefs.Save();
    }

    public float GetVolume()
    {
        if (audioSource != null)
        {
            return audioSource.volume;
        }

        return PlayerPrefs.GetFloat(MusicVolumeKey, defaultVolume);
    }
}