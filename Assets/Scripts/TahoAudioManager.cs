using UnityEngine;

public class TahoAudioManager : MonoBehaviour
{
    public static TahoAudioManager instance;

    [Header("Taho Volume (1 - 10)")]
    [Range(1, 10)]
    public int volumeLevel = 10;

    [Header("Taho Sound")]
    public AudioClip tahoClip;

    private const string TAHO_VOLUME_KEY = "TahoVolume";

    void Awake()
    {
        // Singleton (per scene only)
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Load saved volume
        volumeLevel = PlayerPrefs.GetInt(TAHO_VOLUME_KEY, 10);
    }

    // 🔥 PLAY TAHO SOUND
    public void PlayTaho()
    {
        if (tahoClip == null) return;

        // Convert 1–10 to 0–1
        float volume = (volumeLevel - 1) / 9f;

        // Play sound at camera (2D)
        AudioSource.PlayClipAtPoint(tahoClip, Camera.main.transform.position, volume);
    }

    // 🔥 SET VOLUME
    public void SetVolume(int level)
    {
        volumeLevel = Mathf.Clamp(level, 1, 10);

        PlayerPrefs.SetInt(TAHO_VOLUME_KEY, volumeLevel);
        PlayerPrefs.Save();
    }

    public int GetVolume()
    {
        return volumeLevel;
    }
}