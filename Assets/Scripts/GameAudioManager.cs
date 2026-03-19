using UnityEngine;
using System.Collections;

public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager instance;

    private AudioSource audioSource;

    void Awake()
    {
        // Singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 🔥 keeps music across scenes (SAFE)
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();

        // 🔥 AUTO FIX SETTINGS (VERY IMPORTANT)
        if (audioSource != null)
        {
            audioSource.loop = true;      // loop music
            audioSource.playOnAwake = false; // don't play immediately
        }
    }

    public void PlayMusic()
    {
        if (audioSource == null) return;

        // 🔥 FORCE PLAY (even if already played before)
        if (!audioSource.isPlaying)
        {
            audioSource.volume = 1f;
            audioSource.Play();
        }
    }

    public void StopMusic()
    {
        if (audioSource == null) return;

        // 🔥 Always fade out if playing
        if (audioSource.isPlaying)
        {
            StopAllCoroutines(); // prevent overlap
            StartCoroutine(FadeOut());
        }
    }

    IEnumerator FadeOut()
    {
        float duration = 1f;
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.unscaledDeltaTime / duration;
            yield return null;
        }

        audioSource.Stop();

        // 🔥 RESET volume so next play is normal
        audioSource.volume = 1f;
    }
}