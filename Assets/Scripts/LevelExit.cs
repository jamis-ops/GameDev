using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class LevelExit : MonoBehaviour
{
    private AudioSource exitSound; // Finish level sound
    private bool hasPlayed = false;

    void Start()
    {
        exitSound = GetComponent<AudioSource>();

        if (exitSound != null)
        {
            exitSound.loop = false;          // make sure it does not loop
            exitSound.playOnAwake = false;   // do not auto play
            exitSound.Stop();                // reset just in case
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || hasPlayed)
            return;

        hasPlayed = true;

        // Stop background music
        if (GameAudioManager.instance != null)
        {
            GameAudioManager.instance.StopMusic();
        }

        // Play finish sound only on this level
        if (exitSound != null && exitSound.clip != null)
        {
            exitSound.Stop(); // reset first in case
            exitSound.Play();

            // Wait for the finish sound to finish
            Invoke(nameof(LoadNextLevel), exitSound.clip.length);
        }
        else
        {
            LoadNextLevel();
        }
    }

    void LoadNextLevel()
    {
        // IMPORTANT: stop finish sound before scene changes
        if (exitSound != null)
        {
            exitSound.Stop();
        }

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    private void OnDisable()
    {
        if (exitSound != null)
        {
            exitSound.Stop();
        }

        CancelInvoke();
    }

    private void OnDestroy()
    {
        if (exitSound != null)
        {
            exitSound.Stop();
        }

        CancelInvoke();
    }
}