using UnityEngine;

public class UIButtonSoundManager : MonoBehaviour
{
    public static UIButtonSoundManager instance;

    [Header("Button Sound")]
    public AudioClip clickSound;

    private AudioSource audioSource;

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
        audioSource.loop = false;
        audioSource.spatialBlend = 0f; // 2D sound
    }

    public void PlayClickSound()
    {
        if (clickSound == null)
        {
            Debug.LogWarning("UIButtonSoundManager: No click sound assigned.");
            return;
        }

        if (audioSource == null)
        {
            Debug.LogWarning("UIButtonSoundManager: No AudioSource found.");
            return;
        }

        audioSource.PlayOneShot(clickSound);
    }
}